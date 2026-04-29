using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using AIStatement.Api.Models.Api;
using AIStatement.Api.Models.Entities;
using SqlSugar;
using MySqlConnector;
using Microsoft.Data.SqlClient;

namespace AIStatement.Api.Services
{
    /// <summary>
    /// 数据源服务实现
    /// </summary>
    public class DataSourceService : IDataSourceService
    {
        private readonly ISqlSugarClient _db;

        public DataSourceService(ISqlSugarClient db)
        {
            _db = db;
        }

        #region CRUD 操作

        public async Task<List<DataSourceDto>> GetAllAsync()
        {
            var list = await _db.Queryable<DataSource>()
                .OrderByDescending(x => x.CreatedAt)
                .ToListAsync();

            return list.Select(MapToDto).ToList();
        }

        public async Task<DataSourceDto?> GetByIdAsync(long id)
        {
            var entity = await _db.Queryable<DataSource>()
                .Where(x => x.Id == id)
                .FirstAsync();

            return entity == null ? null : MapToDto(entity);
        }

        public async Task<DataSourceDto> CreateAsync(DataSourceCreateRequest request)
        {
            var entity = new DataSource
            {
                Name = request.Name,
                DbType = request.DbType,
                Host = request.Host,
                Port = request.Port,
                DatabaseName = request.DatabaseName,
                Username = request.Username,
                Password = request.Password,
                IsActive = true,
                CreatedAt = DateTime.Now
            };

            entity.Id = await _db.Insertable(entity).ExecuteReturnIdentityAsync();
            return MapToDto(entity);
        }

        public async Task<DataSourceDto?> UpdateAsync(long id, DataSourceUpdateRequest request)
        {
            var entity = await _db.Queryable<DataSource>()
                .Where(x => x.Id == id)
                .FirstAsync();

            if (entity == null) return null;

            // 更新字段
            if (request.Name != null) entity.Name = request.Name;
            if (request.DbType.HasValue) entity.DbType = request.DbType.Value;
            if (request.Host != null) entity.Host = request.Host;
            if (request.Port.HasValue) entity.Port = request.Port.Value;
            if (request.DatabaseName != null) entity.DatabaseName = request.DatabaseName;
            if (request.Username != null) entity.Username = request.Username;
            if (request.Password != null) entity.Password = request.Password;
            if (request.IsActive.HasValue) entity.IsActive = request.IsActive.Value;
            entity.UpdatedAt = DateTime.Now;

            await _db.Updateable(entity).ExecuteCommandAsync();
            return MapToDto(entity);
        }

        public async Task<bool> DeleteAsync(long id)
        {
            // 先删除关联的字段和表
            var tables = await _db.Queryable<Models.Entities.DataTable>()
                .Where(t => t.DataSourceId == id)
                .ToListAsync();

            foreach (var table in tables)
            {
                await _db.Deleteable<Models.Entities.DataColumn>()
                    .Where(c => c.DataTableId == table.Id)
                    .ExecuteCommandAsync();
            }

            await _db.Deleteable<Models.Entities.DataTable>()
                .Where(t => t.DataSourceId == id)
                .ExecuteCommandAsync();

            var count = await _db.Deleteable<DataSource>()
                .Where(x => x.Id == id)
                .ExecuteCommandAsync();

            return count > 0;
        }

        #endregion

        #region 连接测试

        public async Task<(bool Success, string Message)> TestConnectionAsync(TestConnectionRequest request)
        {
            try
            {
                var connectionString = BuildConnectionString(request.DbType, request.Host, request.Port,
                    request.DatabaseName, request.Username, request.Password);

                if (request.DbType == 1) // SqlServer
                {
                    using var connection = new SqlConnection(connectionString);
                    await connection.OpenAsync();
                    return (true, "连接成功");
                }
                else // MySQL
                {
                    using var connection = new MySqlConnection(connectionString);
                    await connection.OpenAsync();
                    return (true, "连接成功");
                }
            }
            catch (Exception ex)
            {
                return (false, $"连接失败: {ex.Message}");
            }
        }

        #endregion

        #region 表结构操作

        public async Task<List<TableInfoDto>> FetchTablesAsync(long dataSourceId)
        {
            var ds = await _db.Queryable<DataSource>()
                .Where(x => x.Id == dataSourceId)
                .FirstAsync();

            if (ds == null)
                throw new Exception("数据源不存在");

            var connectionString = BuildConnectionString(ds.DbType, ds.Host, ds.Port,
                ds.DatabaseName, ds.Username, ds.Password);

            // 获取已选中的表
            var selectedTables = await _db.Queryable<Models.Entities.DataTable>()
                .Where(t => t.DataSourceId == dataSourceId)
                .Select(t => t.TableName)
                .ToListAsync();

            var selectedSet = new HashSet<string>(selectedTables, StringComparer.OrdinalIgnoreCase);

            var tables = new List<TableInfoDto>();

            if (ds.DbType == 1) // SqlServer
            {
                tables = await FetchSqlServerTablesAsync(connectionString);
            }
            else // MySQL
            {
                tables = await FetchMySqlTablesAsync(connectionString, ds.DatabaseName);
            }

            // 标记已选中的表
            foreach (var table in tables)
            {
                table.IsSelected = selectedSet.Contains(table.TableName);
            }

            return tables;
        }

        public async Task SaveSelectedTablesAsync(long dataSourceId, List<string> tableNames)
        {
            var ds = await _db.Queryable<DataSource>()
                .Where(x => x.Id == dataSourceId)
                .FirstAsync();

            if (ds == null)
                throw new Exception("数据源不存在");

            var connectionString = BuildConnectionString(ds.DbType, ds.Host, ds.Port,
                ds.DatabaseName, ds.Username, ds.Password);

            // 获取现有表
            var existingTables = await _db.Queryable<Models.Entities.DataTable>()
                .Where(t => t.DataSourceId == dataSourceId)
                .ToListAsync();

            var existingTableNames = existingTables.Select(t => t.TableName).ToHashSet(StringComparer.OrdinalIgnoreCase);
            var newTableNames = tableNames.ToHashSet(StringComparer.OrdinalIgnoreCase);

            // 删除不再选中的表
            var tablesToDelete = existingTables.Where(t => !newTableNames.Contains(t.TableName)).ToList();
            foreach (var table in tablesToDelete)
            {
                await _db.Deleteable<Models.Entities.DataColumn>()
                    .Where(c => c.DataTableId == table.Id)
                    .ExecuteCommandAsync();

                await _db.Deleteable<Models.Entities.DataTable>()
                    .Where(t => t.Id == table.Id)
                    .ExecuteCommandAsync();
            }

            // 添加新选中的表
            var tablesToAdd = tableNames.Where(t => !existingTableNames.Contains(t)).ToList();

            foreach (var tableName in tablesToAdd)
            {
                // 获取表备注
                string? tableComment = null;
                if (ds.DbType == 1)
                {
                    tableComment = await GetSqlServerTableCommentAsync(connectionString, tableName);
                }
                else
                {
                    tableComment = await GetMySqlTableCommentAsync(connectionString, ds.DatabaseName, tableName);
                }

                var tableEntity = new Models.Entities.DataTable
                {
                    DataSourceId = dataSourceId,
                    TableName = tableName,
                    TableComment = tableComment,
                    IsSelected = true,
                    SyncedAt = DateTime.Now
                };

                tableEntity.Id = await _db.Insertable(tableEntity).ExecuteReturnIdentityAsync();

                // 同步字段
                await SyncTableColumnsAsync(ds, connectionString, tableEntity);
            }
        }

        public async Task<List<SelectedTableDto>> GetSelectedTablesAsync(long dataSourceId)
        {
            var tables = await _db.Queryable<Models.Entities.DataTable>()
                .Where(t => t.DataSourceId == dataSourceId)
                .OrderBy(t => t.TableName)
                .ToListAsync();

            var result = new List<SelectedTableDto>();
            foreach (var table in tables)
            {
                var columnCount = await _db.Queryable<Models.Entities.DataColumn>()
                    .Where(c => c.DataTableId == table.Id)
                    .CountAsync();

                result.Add(new SelectedTableDto
                {
                    Id = table.Id,
                    TableName = table.TableName,
                    TableComment = table.TableComment,
                    SyncedAt = table.SyncedAt,
                    ColumnCount = columnCount
                });
            }

            return result;
        }

        public async Task<List<ColumnInfoDto>> GetTableColumnsAsync(long tableId)
        {
            var columns = await _db.Queryable<Models.Entities.DataColumn>()
                .Where(c => c.DataTableId == tableId)
                .OrderBy(c => c.Id)
                .ToListAsync();

            return columns.Select(c => new ColumnInfoDto
            {
                Id = c.Id,
                ColumnName = c.ColumnName,
                DataType = c.DataType,
                IsPrimaryKey = c.IsPrimaryKey,
                IsNullable = c.IsNullable,
                ColumnComment = c.ColumnComment,
                UserDescription = c.UserDescription
            }).ToList();
        }

        public async Task UpdateColumnDescriptionAsync(long columnId, string? description)
        {
            await _db.Updateable<Models.Entities.DataColumn>()
                .SetColumns(c => c.UserDescription == description)
                .Where(c => c.Id == columnId)
                .ExecuteCommandAsync();
        }

        #endregion

        #region 私有方法

        private static DataSourceDto MapToDto(DataSource entity)
        {
            return new DataSourceDto
            {
                Id = entity.Id,
                Name = entity.Name,
                DbType = entity.DbType,
                Host = entity.Host,
                Port = entity.Port,
                DatabaseName = entity.DatabaseName,
                Username = entity.Username,
                IsActive = entity.IsActive,
                CreatedAt = entity.CreatedAt,
                UpdatedAt = entity.UpdatedAt
            };
        }

        private static string BuildConnectionString(int dbType, string host, int port, string databaseName, string username, string password)
        {
            if (dbType == 1) // SqlServer
            {
                return $"Server={host},{port};Database={databaseName};User Id={username};Password={password};TrustServerCertificate=True;";
            }
            else // MySQL
            {
                return $"Server={host};Port={port};Database={databaseName};Uid={username};Pwd={password};";
            }
        }

        private async Task<List<TableInfoDto>> FetchSqlServerTablesAsync(string connectionString)
        {
            var tables = new List<TableInfoDto>();

            using var connection = new SqlConnection(connectionString);
            await connection.OpenAsync();

            var sql = @"
                SELECT t.TABLE_NAME, 
                       ep.value AS TABLE_COMMENT
                FROM INFORMATION_SCHEMA.TABLES t
                LEFT JOIN sys.extended_properties ep 
                    ON ep.major_id = OBJECT_ID(t.TABLE_SCHEMA + '.' + t.TABLE_NAME) 
                    AND ep.minor_id = 0 
                    AND ep.name = 'MS_Description'
                WHERE t.TABLE_TYPE = 'BASE TABLE'
                ORDER BY t.TABLE_NAME";

            using var command = new SqlCommand(sql, connection);
            using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                tables.Add(new TableInfoDto
                {
                    TableName = reader.GetString(0),
                    TableComment = reader.IsDBNull(1) ? null : reader.GetValue(1)?.ToString()
                });
            }

            return tables;
        }

        private async Task<List<TableInfoDto>> FetchMySqlTablesAsync(string connectionString, string databaseName)
        {
            var tables = new List<TableInfoDto>();

            using var connection = new MySqlConnection(connectionString);
            await connection.OpenAsync();

            var sql = @"
                SELECT TABLE_NAME, TABLE_COMMENT 
                FROM information_schema.TABLES 
                WHERE TABLE_SCHEMA = @db AND TABLE_TYPE = 'BASE TABLE'
                ORDER BY TABLE_NAME";

            using var command = new MySqlCommand(sql, connection);
            command.Parameters.AddWithValue("@db", databaseName);

            using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                tables.Add(new TableInfoDto
                {
                    TableName = reader.GetString(0),
                    TableComment = reader.IsDBNull(1) ? null : reader.GetString(1)
                });
            }

            return tables;
        }

        private async Task<string?> GetSqlServerTableCommentAsync(string connectionString, string tableName)
        {
            using var connection = new SqlConnection(connectionString);
            await connection.OpenAsync();

            var sql = @"
                SELECT ep.value 
                FROM sys.extended_properties ep
                INNER JOIN sys.tables t ON ep.major_id = t.object_id
                WHERE t.name = @tableName AND ep.minor_id = 0 AND ep.name = 'MS_Description'";

            using var command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@tableName", tableName);

            var result = await command.ExecuteScalarAsync();
            return result?.ToString();
        }

        private async Task<string?> GetMySqlTableCommentAsync(string connectionString, string databaseName, string tableName)
        {
            using var connection = new MySqlConnection(connectionString);
            await connection.OpenAsync();

            var sql = @"
                SELECT TABLE_COMMENT 
                FROM information_schema.TABLES 
                WHERE TABLE_SCHEMA = @db AND TABLE_NAME = @tableName";

            using var command = new MySqlCommand(sql, connection);
            command.Parameters.AddWithValue("@db", databaseName);
            command.Parameters.AddWithValue("@tableName", tableName);

            var result = await command.ExecuteScalarAsync();
            return result?.ToString();
        }

        private async Task SyncTableColumnsAsync(DataSource ds, string connectionString, Models.Entities.DataTable tableEntity)
        {
            List<Models.Entities.DataColumn> columns;

            if (ds.DbType == 1)
            {
                columns = await FetchSqlServerColumnsAsync(connectionString, tableEntity.TableName, tableEntity.Id);
            }
            else
            {
                columns = await FetchMySqlColumnsAsync(connectionString, ds.DatabaseName, tableEntity.TableName, tableEntity.Id);
            }

            if (columns.Any())
            {
                await _db.Insertable(columns).ExecuteCommandAsync();
            }
        }

        private async Task<List<Models.Entities.DataColumn>> FetchSqlServerColumnsAsync(string connectionString, string tableName, long tableId)
        {
            var columns = new List<Models.Entities.DataColumn>();

            using var connection = new SqlConnection(connectionString);
            await connection.OpenAsync();

            var sql = @"
                SELECT 
                    c.COLUMN_NAME,
                    c.DATA_TYPE,
                    CASE WHEN pk.COLUMN_NAME IS NOT NULL THEN 1 ELSE 0 END AS IS_PRIMARY_KEY,
                    CASE WHEN c.IS_NULLABLE = 'YES' THEN 1 ELSE 0 END AS IS_NULLABLE,
                    ep.value AS COLUMN_COMMENT
                FROM INFORMATION_SCHEMA.COLUMNS c
                LEFT JOIN (
                    SELECT ku.TABLE_NAME, ku.COLUMN_NAME
                    FROM INFORMATION_SCHEMA.TABLE_CONSTRAINTS tc
                    INNER JOIN INFORMATION_SCHEMA.KEY_COLUMN_USAGE ku
                        ON tc.CONSTRAINT_NAME = ku.CONSTRAINT_NAME
                    WHERE tc.CONSTRAINT_TYPE = 'PRIMARY KEY'
                ) pk ON c.TABLE_NAME = pk.TABLE_NAME AND c.COLUMN_NAME = pk.COLUMN_NAME
                LEFT JOIN sys.extended_properties ep 
                    ON ep.major_id = OBJECT_ID(c.TABLE_SCHEMA + '.' + c.TABLE_NAME) 
                    AND ep.minor_id = COLUMNPROPERTY(OBJECT_ID(c.TABLE_SCHEMA + '.' + c.TABLE_NAME), c.COLUMN_NAME, 'ColumnId')
                    AND ep.name = 'MS_Description'
                WHERE c.TABLE_NAME = @tableName
                ORDER BY c.ORDINAL_POSITION";

            using var command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@tableName", tableName);

            using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                columns.Add(new Models.Entities.DataColumn
                {
                    DataTableId = tableId,
                    ColumnName = reader.GetString(0),
                    DataType = reader.GetString(1),
                    IsPrimaryKey = reader.GetInt32(2) == 1,
                    IsNullable = reader.GetInt32(3) == 1,
                    ColumnComment = reader.IsDBNull(4) ? null : reader.GetValue(4)?.ToString()
                });
            }

            return columns;
        }

        private async Task<List<Models.Entities.DataColumn>> FetchMySqlColumnsAsync(string connectionString, string databaseName, string tableName, long tableId)
        {
            var columns = new List<Models.Entities.DataColumn>();

            using var connection = new MySqlConnection(connectionString);
            await connection.OpenAsync();

            var sql = @"
                SELECT 
                    COLUMN_NAME,
                    DATA_TYPE,
                    COLUMN_KEY = 'PRI' AS IS_PRIMARY_KEY,
                    IS_NULLABLE = 'YES' AS IS_NULLABLE,
                    COLUMN_COMMENT
                FROM information_schema.COLUMNS
                WHERE TABLE_SCHEMA = @db AND TABLE_NAME = @tableName
                ORDER BY ORDINAL_POSITION";

            using var command = new MySqlCommand(sql, connection);
            command.Parameters.AddWithValue("@db", databaseName);
            command.Parameters.AddWithValue("@tableName", tableName);

            using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                columns.Add(new Models.Entities.DataColumn
                {
                    DataTableId = tableId,
                    ColumnName = reader.GetString(0),
                    DataType = reader.GetString(1),
                    IsPrimaryKey = reader.GetBoolean(2),
                    IsNullable = reader.GetBoolean(3),
                    ColumnComment = reader.IsDBNull(4) ? null : reader.GetString(4)
                });
            }

            return columns;
        }

        #endregion
    }
}
