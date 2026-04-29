namespace AIStatement.Api.Models.Api
{
    public class ChatRequest
    {
        public required string Prompt { get; set; }
    }

    public class ChatResponse
    {
        public required string Message { get; set; }
        public object? Data { get; set; }
        public long? UserMessageId { get; set; }

        /// <summary>
        /// 会话 ID，用于前端同步
        /// </summary>
        public string? SessionId { get; set; }

        /// <summary>
        /// AI 推荐的图表类型: table, bar, bar-horizontal, line, pie
        /// </summary>
        public string? RecommendedChart { get; set; }
    }
}
