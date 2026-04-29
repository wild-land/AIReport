using AIStatement.Api.Models.Entities;

namespace AIStatement.Api.Services
{
    public interface IChatHistoryService
    {
        Task CreateSessionAsync(string sessionId, string title, long userId);
        Task<List<ChatSession>> GetSessionsAsync(long userId);
        Task<long> AddMessageAsync(ChatMessage message);
        Task<List<ChatMessage>> GetMessagesAsync(string sessionId);
        Task<ChatMessage?> GetMessageAsync(long id);
        Task UpdateSessionTitleAsync(string sessionId, string title);
        Task<bool> SessionExistsAsync(string sessionId);
    }
}
