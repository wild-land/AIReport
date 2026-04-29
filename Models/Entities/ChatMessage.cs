using SqlSugar;

namespace AIStatement.Api.Models.Entities
{
    [SugarTable("chat_messages")]
    public class ChatMessage
    {
        [SugarColumn(IsPrimaryKey = true, IsIdentity = true, ColumnName = "id")]
        public long Id { get; set; }

        [SugarColumn(ColumnName = "session_id")]
        public string SessionId { get; set; } = null!;

        [SugarColumn(ColumnName = "role")]
        public string Role { get; set; } = null!; // user / ai

        /// <summary>
        /// 引用/回复的消息ID (例如 AI 回复关联的 User 消息 ID)
        /// </summary>
        [SugarColumn(ColumnName = "parent_id", IsNullable = true)]
        public long? ParentId { get; set; }

        [SugarColumn(ColumnName = "content", ColumnDataType = "text")]
        public string? Content { get; set; }

        [SugarColumn(ColumnName = "dsl", ColumnDataType = "text", IsNullable = true)]
        public string? DSL { get; set; }

        [SugarColumn(ColumnName = "data_json", ColumnDataType = "longtext", IsNullable = true)]
        public string? DataJson { get; set; }

        [SugarColumn(ColumnName = "created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}