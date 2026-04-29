using SqlSugar;

namespace AIStatement.Api.Models.Entities
{
    [SugarTable("chat_sessions")]
    public class ChatSession
    {
        [SugarColumn(IsPrimaryKey = true, ColumnName = "id")]
        public string Id { get; set; } = null!;

        [SugarColumn(ColumnName = "user_id")]
        public long UserId { get; set; } = 10001;

        [SugarColumn(ColumnName = "title")]
        public string? Title { get; set; }

        [SugarColumn(ColumnName = "created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}