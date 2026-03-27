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
    }

    public class PagedMessagesDto
    {
        public List<ChatMessageDto> Messages { get; set; } = new();
        public bool HasMore { get; set; }
        public int TotalCount { get; set; }
    }
}
