using SqlSugar;

namespace AIStatement.Api.Models.Entities
{
    /// <summary>
    /// 数据源配置实体
    /// </summary>
    [SugarTable("t_datasource")]
    public class DataSource
    {
        [SugarColumn(IsPrimaryKey = true, IsIdentity = true, ColumnName = "id")]
        public long Id { get; set; }

        /// <summary>
        /// 数据源名称
        /// </summary>
        [SugarColumn(ColumnName = "name", Length = 100)]
        public string Name { get; set; } = null!;

        /// <summary>
        /// 数据库类型：1=SqlServer, 2=MySQL
        /// </summary>
        [SugarColumn(ColumnName = "db_type")]
        public int DbType { get; set; }

        /// <summary>
        /// 服务器地址
        /// </summary>
        [SugarColumn(ColumnName = "host", Length = 200)]
        public string Host { get; set; } = null!;

        /// <summary>
        /// 端口号
        /// </summary>
        [SugarColumn(ColumnName = "port")]
        public int Port { get; set; }

        /// <summary>
        /// 数据库名
        /// </summary>
        [SugarColumn(ColumnName = "database_name", Length = 100)]
        public string DatabaseName { get; set; } = null!;

        /// <summary>
        /// 用户名
        /// </summary>
        [SugarColumn(ColumnName = "username", Length = 100)]
        public string Username { get; set; } = null!;

        /// <summary>
        /// 密码
        /// </summary>
        [SugarColumn(ColumnName = "password", Length = 200)]
        public string Password { get; set; } = null!;

        /// <summary>
        /// 是否启用
        /// </summary>
        [SugarColumn(ColumnName = "is_active")]
        public bool IsActive { get; set; } = true;

        /// <summary>
        /// 创建时间
        /// </summary>
        [SugarColumn(ColumnName = "created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        /// <summary>
        /// 更新时间
        /// </summary>
        [SugarColumn(ColumnName = "updated_at", IsNullable = true)]
        public DateTime? UpdatedAt { get; set; }
    }
}
