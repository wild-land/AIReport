using AIStatement.Api.Models.Entities;
using SqlSugar;

namespace AIStatement.Api.Services
{
    public class ChatHistoryService : IChatHistoryService
    {
        private readonly ISqlSugarClient _db;

        public ChatHistoryService(ISqlSugarClient db)
        {
            _db = db;
        }

        public async Task CreateSessionAsync(string sessionId, string title, long userId)
        {
            var session = new ChatSession
            {
                Id = sessionId,
                Title = title,
                UserId = userId,
                CreatedAt = DateTime.Now
            };
            await _db.Insertable(session).ExecuteCommandAsync();
        }

        public async Task<List<ChatSession>> GetSessionsAsync(long userId)
        {
            return await _db.Queryable<ChatSession>()
                .Where(s => s.UserId == userId)
                .OrderBy(s => s.CreatedAt, OrderByType.Desc)
                .ToListAsync();
        }

        public async Task<long> AddMessageAsync(ChatMessage message)
        {
            if (message.CreatedAt == default)
            {
                message.CreatedAt = DateTime.Now;
            }
            return await _db.Insertable(message).ExecuteReturnIdentityAsync();
        }

        public async Task<List<ChatMessage>> GetMessagesAsync(string sessionId)
        {
            return await _db.Queryable<ChatMessage>()
                .Where(m => m.SessionId == sessionId)
                .OrderBy(m => m.CreatedAt) // 按时间正序
                .ToListAsync();
        }

        public async Task<ChatMessage?> GetMessageAsync(long id)
        {
            return await _db.Queryable<ChatMessage>().InSingleAsync(id);
        }

        public async Task UpdateSessionTitleAsync(string sessionId, string title)
        {
            await _db.Updateable<ChatSession>()
                .SetColumns(s => s.Title == title)
                .Where(s => s.Id == sessionId)
                .ExecuteCommandAsync();
        }

        public async Task<bool> SessionExistsAsync(string sessionId)
        {
            return await _db.Queryable<ChatSession>()
                .Where(s => s.Id == sessionId)
                .AnyAsync();
        }
    }
}
