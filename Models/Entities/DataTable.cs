using SqlSugar;

namespace AIStatement.Api.Models.Entities
{
    /// <summary>
    /// 已选择的数据表实体
    /// </summary>
    [SugarTable("t_datatable")]
    public class DataTable
    {
        [SugarColumn(IsPrimaryKey = true, IsIdentity = true, ColumnName = "id")]
        public long Id { get; set; }

        /// <summary>
        /// 关联的数据源ID
        /// </summary>
        [SugarColumn(ColumnName = "datasource_id")]
        public long DataSourceId { get; set; }

        /// <summary>
        /// 表名
        /// </summary>
        [SugarColumn(ColumnName = "table_name", Length = 200)]
        public string TableName { get; set; } = null!;

        /// <summary>
        /// 表备注（从源数据库同步）
        /// </summary>
        [SugarColumn(ColumnName = "table_comment", Length = 500, IsNullable = true)]
        public string? TableComment { get; set; }

        /// <summary>
        /// 是否被选中用于报表
        /// </summary>
        [SugarColumn(ColumnName = "is_selected")]
        public bool IsSelected { get; set; } = true;

        /// <summary>
        /// 最后同步时间
        /// </summary>
        [SugarColumn(ColumnName = "synced_at")]
        public DateTime SyncedAt { get; set; } = DateTime.Now;
    }
}
