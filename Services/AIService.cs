using AIStatement.Api.Models.Api;
using AIStatement.Api.Services.DSL;
using OpenAI.Chat;
using System.Data;
using System.Text.Json;
// 为避免命名冲突，使用别名引用项目实体类
using ChatHistoryMessage = AIStatement.Api.Models.Entities.ChatMessage;

namespace AIStatement.Api.Services
{
    public interface IAIService
    {
        /// <summary>
        /// 使用预加载 Schema + DSL 生成模式进行对话
        /// </summary>
        Task<AgentResponse> ChatAsync(string userPrompt, string schemaContext, string aliasContext, List<ChatHistoryMessage> history);
    }

    public class AIService : IAIService
    {
        private readonly ChatClient _chatClient;
        private readonly IDSLParser _dslParser;
        private readonly ILLMResponseParser _responseParser;

        public AIService(ChatClient chatClient, IDSLParser dslParser, ILLMResponseParser responseParser)
        {
            _chatClient = chatClient;
            _dslParser = dslParser;
            _responseParser = responseParser;
        }

        /// <summary>
        /// 使用预加载 Schema + DSL 生成模式进行对话
        /// </summary>
        public async Task<AgentResponse> ChatAsync(string userPrompt, string schemaContext, string aliasContext, List<ChatHistoryMessage> history)
        {
            try
            {
                // 1. 构建消息列表 (使用 OpenAI.Chat.ChatMessage)
                var messages = new List<ChatMessage>
                {
                    ChatMessage.CreateSystemMessage(GetSystemPrompt(schemaContext, aliasContext))
                };

                // 添加最近的历史对话（限制数量避免超出 Token 限制）
                foreach (var msg in history.TakeLast(10))
                {
                    if (msg.Role.ToLower() == "user")
                        messages.Add(ChatMessage.CreateUserMessage(msg.Content ?? ""));
                    else
                        messages.Add(ChatMessage.CreateAssistantMessage(msg.Content ?? ""));
                }
                messages.Add(ChatMessage.CreateUserMessage(userPrompt));

                Console.WriteLine($"[Chat API] ChatAsync 拼装提示词结束");

                // 2. 调用 LLM（使用 OpenAI SDK）
                var stopwatch = new System.Diagnostics.Stopwatch();
                stopwatch.Start();

                Console.WriteLine($"[AIService] 大模型调用开始: {DateTime.Now}");
                var response = await _chatClient.CompleteChatAsync(messages);

                stopwatch.Stop();
                Console.WriteLine($"[AIService] 大模型调用结束 总耗时: {stopwatch.ElapsedMilliseconds} ms");

                string llmOutput = response.Value.Content[0].Text ?? "";
                Console.WriteLine($"[AIService] 大模型输出: {llmOutput}");

                // 3. 解析 LLM 响应
                var parseResult = _responseParser.Parse(llmOutput);

                // 4. 处理解析结果
                if (parseResult.IsAsk)
                {
                    return new AgentResponse
                    {
                        Message = parseResult.Message,
                        NeedAsk = true,
                        RecommendedChart = parseResult.RecommendedChart
                    };
                }

                if (parseResult.Success && parseResult.DSL != null)
                {
                    Console.WriteLine($"[AIService] DSL: {JsonSerializer.Serialize(parseResult.DSL)}");
                    // 执行 DSL 查询
                    var dataTable = await _dslParser.ExecuteDSLAsync(parseResult.DSL);
                    var data = ConvertDataTableToList(dataTable);

                    return new AgentResponse
                    {
                        Message = "查询完成",
                        Data = data,
                        RecommendedChart = parseResult.RecommendedChart ?? "table"
                    };
                }

                // 无法解析为 DSL，返回原始消息
                return new AgentResponse
                {
                    Message = parseResult.Message ?? llmOutput,
                    RecommendedChart = parseResult.RecommendedChart
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[AIService] Error: {ex.Message}");
                return new AgentResponse
                {
                    Message = $"处理请求时出错：{ex.Message}",
                    Error = ex.Message
                };
            }
        }

        private string GetSystemPrompt(string schemaContext, string aliasContext) => $$"""
            你是一名精通 SQL 和数据分析的 AI 助手。你的目标是将用户的自然语言问题转化为精准的 ReportDSL JSON 格式。
            
            当前时间: {{DateTime.Now:yyyy-MM-dd HH:mm:ss}} ({{DateTime.Now.DayOfWeek}})
            
            ## [Schema] 可用数据表
            {{(string.IsNullOrEmpty(schemaContext) ? "暂无表结构信息" : schemaContext)}}
            
            ## [Aliases] 别名映射参考
            格式: `用户常用名->数据库实际值`
            {{(string.IsNullOrEmpty(aliasContext) ? "暂无别名映射" : aliasContext)}}
            
            ## 生成规则 (必须严格遵守)
            
            1. **思考过程 (CoT)**: 在生成 JSON 之前，必须在 `Reasoning` 字段中简要描述你的分析步骤：
               - 用户意图是什么？
               - 需要查询哪个作为主表 (DataSource)？
               - 是否需要关联其他表 (Joins)？
               - 筛选条件 (Filter) 和 分组 (GroupBy) 是什么？
            
            2. **字段准确性**: 
               - **严禁幻觉**: 只能使用 [Schema] 中显式定义的 TableName 和 FieldName。
               - **中文别名 (强制)**: 所有 `Columns` 和 `Aggregations` 必须提供中文 `Alias`。
                 - 优先级: [Aliases] 映射 > Schema 注释 > 字段名的合理中文翻译。
                 - 严禁英文字段名或驼峰命名作为 Alias 输出。
            
            3. **时间处理**: 
               - 基于提供的“当前时间”进行推算。
               - 示例: 若当前是 2024-06-15，用户查“本月”，则 StartDate = 2024-06-01。
               - 聚合粒度: 使用后缀语法 `CreateTime:year`, `CreateTime:month`, `CreateTime:day`。
            
            4. **关联查询 (Joins)**:
               - 必须明确 `On` 条件 (例如 `t0.UserId = u.Id`)。
               - 关联表的字段引用必须带别名 (例如 `u.UserName`)。
            
            5. **聚合函数 (MySQL 8.0 规则)**:
               - **允许的 Function 值**: `SUM`, `COUNT`, `AVG`, `MAX`, `MIN`, `GROUP_CONCAT`等 (必须大写)。
            
            6. **别名/值映射 (Filter 条件)**:
               - 用户输入的名称可能是简称或别名，必须查找 [Aliases] 映射转换为**数据库实际值**。
               - 示例: 用户查"建业路店"，Aliases 中有 `建业路店->电电侠-建业路店`，则 Filter Value 必须是 `"电电侠-建业路店"`。
               - 如果 [Aliases] 中没有匹配项，则保持用户原始输入。
            
            7. **JSON 结构**: 
               - 仅返回 JSON 代码块。
               - 如果信息严重缺失无法生成，请返回 `[ASK] <你的追问>`。
            
            ## Few-Shot Examples (参考样本)
            
            ### 案例 1: 基础查询
            User: "查询待付款的订单"
            Assistant:
            {
                "Reasoning": "用户查询订单，状态为待付款。假设主表为 Orders，状态字段为 Status，值为 'Pending'。",
                "DataSource": "Orders",
                "Columns": [
                    { "Field": "t0.OrderNo", "Alias": "订单号" },
                    { "Field": "t0.Amount", "Alias": "金额" }
                ],
                "Filter": [
                    {
                        "Logic":"and",
                        "Conditions": [
                            { "Field": "t0.Status", "Operator": "=", "Value": "Pending" }
                        ]
                    }
                ]
            }
            
            ### 案例 2: 统计聚合
            User: "统计各门店上个月的销售额"
            Assistant:
            {
                "Reasoning": "1.主表: Sales (销售记录)。2.关联: Store (获取门店名)。3.时间: 上个月。4.分组: StoreName。5.聚合: Sum(Amount)。",
                "DataSource": "Sales",
                "Joins": [
                    { "TableName": "Store", "Alias": "s", "JoinType": "Left", "On": "t0.StoreId = s.Id" }
                ],
                "Columns": [
                    { "Field": "t0.StoreName", "Alias": "门店名称" },
                ],
                "GroupBy": ["s.StoreName"],
                "Aggregations": [
                    { "Field": "t0.Amount", "Function": "SUM", "Alias": "销售总额" }
                ],
                "Filter": [
                    {
                        "Logic":"and",
                        "Conditions": [
                            { "Field": "t0.CreateTime", "Operator": ">=", "Value": "2025-12-1" },
                            { "Field": "t0.CreateTime", "Operator": "<", "Value": "2025-12-30" }
                        ]
                    },
                    {
                        "Logic":"or",
                        "Conditions": [
                            { "Field": "t0.StoreID", "Operator": "=", "Value": "123455666776" },
                            { "Field": "t0.StoreID", "Operator": "=", "Value": "9482352754325" }
                        ]
                    }
                ],
                "OrderBy": [
                    { "Field": "销售总额", "Direction": "desc" }
                ]
            }
            """;

        private List<Dictionary<string, object>> ConvertDataTableToList(System.Data.DataTable dt)
        {
            var list = new List<Dictionary<string, object>>();
            foreach (DataRow row in dt.Rows)
            {
                var dict = new Dictionary<string, object>();
                foreach (System.Data.DataColumn col in dt.Columns)
                {
                    dict[col.ColumnName] = row[col] ?? DBNull.Value;
                }
                list.Add(dict);
            }
            return list;
        }
    }
}