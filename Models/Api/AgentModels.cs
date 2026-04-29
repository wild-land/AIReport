namespace AIStatement.Api.Models.Api
{
    /// <summary>
    /// Agent 响应模型，用于 Function Calling 模式
    /// </summary>
    public class AgentResponse
    {
        /// <summary>
        /// AI 生成的回复消息
        /// </summary>
        public string Message { get; set; } = "";

        /// <summary>
        /// 是否需要追问用户
        /// </summary>
        public bool NeedAsk { get; set; } = false;

        /// <summary>
        /// 查询结果数据
        /// </summary>
        public List<Dictionary<string, object>>? Data { get; set; }

        /// <summary>
        /// 错误信息（如果有）
        /// </summary>
        public string? Error { get; set; }

        /// <summary>
        /// 关联的用户消息 ID
        /// </summary>
        public long UserMessageId { get; set; }

        /// <summary>
        /// AI 推荐的图表类型: table, bar, bar-horizontal, line, pie
        /// </summary>
        public string? RecommendedChart { get; set; }
    }
}
