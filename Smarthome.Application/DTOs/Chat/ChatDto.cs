using Microsoft.AspNetCore.Http;

namespace Smarthome.Application.DTOs.Chat
{
    public class ChatMessageDto
    {
        public int Id { get; set; }
        public string SessionId { get; set; } = string.Empty;
        public int? UserId { get; set; }
        public string SenderName { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public bool IsFromAdmin { get; set; }
        public bool IsRead { get; set; }
        public DateTime CreatedDate { get; set; }

        // File attachment fields
        public string? FileUrl { get; set; }
        public string? FileName { get; set; }
        public string? FileType { get; set; }
        public long? FileSize { get; set; }
        public int MessageType { get; set; }
    }

    public class ChatSessionDto
    {
        public string SessionId { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public int? UserId { get; set; }
        public string LastMessage { get; set; } = string.Empty;
        public DateTime LastMessageTime { get; set; }
        public int UnreadCount { get; set; }
    }

    public class SendMessageDto
    {
        public string SessionId { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public int MessageType { get; set; } = 0;
        public string? FileUrl { get; set; }
        public string? FileName { get; set; }
        public string? FileType { get; set; }
        public long? FileSize { get; set; }
    }

    public class SendFileMessageDto
    {
        public string SessionId { get; set; } = string.Empty;
        public string SenderName { get; set; } = string.Empty;
        public int? UserId { get; set; }
        public string Content { get; set; } = string.Empty;
        public int MessageType { get; set; } = 0;
        public IFormFile? File { get; set; }
    }

    public class PagedMessagesDto
    {
        public List<ChatMessageDto> Messages { get; set; } = new();
        public bool HasMore { get; set; }
        public int TotalCount { get; set; }
    }
}
