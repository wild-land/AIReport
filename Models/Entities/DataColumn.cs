using SqlSugar;

namespace AIStatement.Api.Models.Entities
{
    /// <summary>
    /// 数据表字段实体
    /// </summary>
    [SugarTable("t_datacolumn")]
    public class DataColumn
    {
        [SugarColumn(IsPrimaryKey = true, IsIdentity = true, ColumnName = "id")]
        public long Id { get; set; }

        /// <summary>
        /// 关联的数据表ID
        /// </summary>
        [SugarColumn(ColumnName = "datatable_id")]
        public long DataTableId { get; set; }

        /// <summary>
        /// 字段名
        /// </summary>
        [SugarColumn(ColumnName = "column_name", Length = 200)]
        public string ColumnName { get; set; } = null!;

        /// <summary>
        /// 数据类型
        /// </summary>
        [SugarColumn(ColumnName = "data_type", Length = 100)]
        public string DataType { get; set; } = null!;

        /// <summary>
        /// 是否主键
        /// </summary>
        [SugarColumn(ColumnName = "is_primary_key")]
        public bool IsPrimaryKey { get; set; }

        /// <summary>
        /// 是否可空
        /// </summary>
        [SugarColumn(ColumnName = "is_nullable")]
        public bool IsNullable { get; set; }

        /// <summary>
        /// 字段备注（从源数据库同步）
        /// </summary>
        [SugarColumn(ColumnName = "column_comment", Length = 500, IsNullable = true)]
        public string? ColumnComment { get; set; }

        /// <summary>
        /// 用户自定义说明
        /// </summary>
        [SugarColumn(ColumnName = "user_description", Length = 1000, IsNullable = true)]
        public string? UserDescription { get; set; }
    }
}
