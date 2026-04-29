namespace AIStatement.Api.Models.Api
{
    /// <summary>
    /// 数据源展示/编辑 DTO
    /// </summary>
    public class DataSourceDto
    {
        public long Id { get; set; }
        public string Name { get; set; } = null!;
        public int DbType { get; set; }
        public string DbTypeName => DbType == 1 ? "SqlServer" : "MySQL";
        public string Host { get; set; } = null!;
        public int Port { get; set; }
        public string DatabaseName { get; set; } = null!;
        public string Username { get; set; } = null!;
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }

    /// <summary>
    /// 创建数据源请求
    /// </summary>
    public class DataSourceCreateRequest
    {
        public string Name { get; set; } = null!;
        public int DbType { get; set; }
        public string Host { get; set; } = null!;
        public int Port { get; set; }
        public string DatabaseName { get; set; } = null!;
        public string Username { get; set; } = null!;
        public string Password { get; set; } = null!;
    }

    /// <summary>
    /// 更新数据源请求
    /// </summary>
    public class DataSourceUpdateRequest
    {
        public string? Name { get; set; }
        public int? DbType { get; set; }
        public string? Host { get; set; }
        public int? Port { get; set; }
        public string? DatabaseName { get; set; }
        public string? Username { get; set; }
        public string? Password { get; set; }
        public bool? IsActive { get; set; }
    }

    /// <summary>
    /// 测试连接请求
    /// </summary>
    public class TestConnectionRequest
    {
        public int DbType { get; set; }
        public string Host { get; set; } = null!;
        public int Port { get; set; }
        public string DatabaseName { get; set; } = null!;
        public string Username { get; set; } = null!;
        public string Password { get; set; } = null!;
    }

    /// <summary>
    /// 保存选中表请求
    /// </summary>
    public class SaveTablesRequest
    {
        public List<string> TableNames { get; set; } = new();
    }

    /// <summary>
    /// 表信息 DTO
    /// </summary>
    public class TableInfoDto
    {
        public string TableName { get; set; } = null!;
        public string? TableComment { get; set; }
        public bool IsSelected { get; set; }
    }

    /// <summary>
    /// 字段信息 DTO
    /// </summary>
    public class ColumnInfoDto
    {
        public long Id { get; set; }
        public string ColumnName { get; set; } = null!;
        public string DataType { get; set; } = null!;
        public bool IsPrimaryKey { get; set; }
        public bool IsNullable { get; set; }
        public string? ColumnComment { get; set; }
        public string? UserDescription { get; set; }
    }

    /// <summary>
    /// 更新字段描述请求
    /// </summary>
    public class UpdateColumnDescriptionRequest
    {
        public string? UserDescription { get; set; }
    }

    /// <summary>
    /// 已选表 DTO
    /// </summary>
    public class SelectedTableDto
    {
        public long Id { get; set; }
        public string TableName { get; set; } = null!;
        public string? TableComment { get; set; }
        public DateTime SyncedAt { get; set; }
        public int ColumnCount { get; set; }
    }
}
