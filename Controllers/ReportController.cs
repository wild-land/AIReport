using System;
using System.Collections.Generic;
using AIStatement.Api.Models.Api;
using AIStatement.Api.Models.Entities;
using AIStatement.Api.Services;
using AIStatement.Api.Services.DSL;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using System.Linq;
using System.Threading.Tasks;

namespace AIStatement.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReportController : ControllerBase
    {
        private readonly IAIService _aiService;
        private readonly IChatHistoryService _chatHistoryService;
        private readonly IUserService _userService;
        private readonly IVectorMemoryService _vectorMemoryService;

        public ReportController(
            IAIService aiService,
            IChatHistoryService chatHistoryService,
            IUserService userService,
            IVectorMemoryService vectorMemoryService)
        {
            _aiService = aiService;
            _chatHistoryService = chatHistoryService;
            _userService = userService;
            _vectorMemoryService = vectorMemoryService;
        }

        /// <summary>
        /// 从请求头获取当前用户ID，未登录返回 null
        /// </summary>
        private async Task<long?> GetCurrentUserIdAsync()
        {
            var token = Request.Headers["Authorization"].FirstOrDefault()?.Replace("Bearer ", "");
            if (string.IsNullOrEmpty(token)) return null;
            var user = await _userService.GetUserByTokenAsync(token);
            return user?.Id;
        }

        [HttpGet("sessions")]
        public async Task<ActionResult<List<ChatSession>>> GetSessions()
        {
            var userId = await GetCurrentUserIdAsync();
            if (userId == null) return Unauthorized(new { error = "未登录" });

            var sessions = await _chatHistoryService.GetSessionsAsync(userId.Value);
            return Ok(sessions);
        }

        [HttpGet("session/{sessionId}")]
        public async Task<ActionResult<List<ChatMessage>>> GetSessionMessages(string sessionId)
        {
            var messages = await _chatHistoryService.GetMessagesAsync(sessionId);
            return Ok(messages);
        }

        [HttpGet("message/{id}")]
        public async Task<ActionResult<ChatMessage>> GetMessage(long id)
        {
            var message = await _chatHistoryService.GetMessageAsync(id);
            if (message == null) return NotFound();
            return Ok(message);
        }

        /// <summary>
        /// 智能对话端点 - 预加载 Schema + DSL 生成模式
        /// </summary>
        [HttpPost("chat")]
        public async Task<ActionResult<ChatResponse>> Chat([FromBody] ChatRequest request)
        {
            if (string.IsNullOrEmpty(request.Prompt)) return BadRequest();

            // 获取当前用户
            var userId = await GetCurrentUserIdAsync();
            if (userId == null) return Unauthorized(new { error = "未登录" });

            // 1. 获取 Session
            string sessionId = Request.Headers["X-Session-ID"].FirstOrDefault() ?? Guid.NewGuid().ToString();

            // 确保 Session 在数据库存在
            if (!await _chatHistoryService.SessionExistsAsync(sessionId))
            {
                string title = request.Prompt.Length > 20 ? request.Prompt.Substring(0, 20) + "..." : request.Prompt;
                await _chatHistoryService.CreateSessionAsync(sessionId, title, userId.Value);
            }

            Console.WriteLine($"[Chat API] Session: {sessionId}");
            // 2. 并行预查询 Schema 和 Alias
            var schemaTask = _vectorMemoryService.SearchSchemasAsync(request.Prompt);
            var aliasTask = _vectorMemoryService.SearchAliasAsync(request.Prompt);
            await Task.WhenAll(schemaTask, aliasTask);

            var schemaContext = await schemaTask;
            var aliasContext = await aliasTask;
            Console.WriteLine($"[Chat API] 获取 Schema 和 Alias 结束");
            Console.WriteLine($"[Chat API] Schema： {schemaContext}");
            Console.WriteLine($"[Chat API] Alias {aliasContext}");

            // 获取历史记录
            var history = await _chatHistoryService.GetMessagesAsync(sessionId);
            var recentHistory = history.TakeLast(20).ToList();

            // 记录用户消息
            var userMsgId = await _chatHistoryService.AddMessageAsync(new ChatMessage
            {
                SessionId = sessionId,
                Role = "user",
                Content = request.Prompt
            });

            try
            {
                // 3. 调用 AI 服务（预加载模式）
                var agentResult = await _aiService.ChatAsync(
                    request.Prompt,
                    schemaContext,
                    aliasContext,
                    recentHistory);

                // 4. 构建响应
                string? dataJson = null;
                if (agentResult.Data != null)
                {
                    dataJson = JsonSerializer.Serialize(agentResult.Data, new JsonSerializerOptions
                    {
                        Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
                        WriteIndented = false
                    });
                }

                var response = new ChatResponse
                {
                    Message = agentResult.Message,
                    Data = agentResult.Data,
                    UserMessageId = userMsgId,
                    RecommendedChart = agentResult.RecommendedChart,
                    SessionId = sessionId
                };

                // 5. 记录 AI 消息
                await _chatHistoryService.AddMessageAsync(new ChatMessage
                {
                    SessionId = sessionId,
                    Role = "ai",
                    Content = agentResult.Message,
                    DataJson = dataJson,
                    ParentId = userMsgId
                });

                return Ok(response);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Chat API] Error: {ex.Message}");
                return StatusCode(500, new { error = $"处理失败: {ex.Message}" });
            }
        }
    }
}
