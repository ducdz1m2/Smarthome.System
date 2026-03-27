using Smarthome.Application.DTOs.Chat;

namespace Smarthome.Application.Services.Chat
{
    public interface IChatService
    {
        Task<ChatMessageDto> SaveMessageAsync(string sessionId, int? userId, string senderName, string content, bool isFromAdmin);
        Task<IEnumerable<ChatMessageDto>> GetSessionMessagesAsync(string sessionId);
        Task<PagedMessagesDto> GetSessionMessagesPagedAsync(string sessionId, int page, int pageSize);
        Task<IEnumerable<ChatSessionDto>> GetAllSessionsAsync();
        Task MarkSessionAsReadAsync(string sessionId);
    }
}
