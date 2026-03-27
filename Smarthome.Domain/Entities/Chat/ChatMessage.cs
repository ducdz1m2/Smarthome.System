using Smarthome.Domain.Entities.Common;

namespace Smarthome.Domain.Entities.Chat
{
    public class ChatMessage : BaseEntity
    {
        public string SessionId { get; set; } = string.Empty; // Nhóm tin nhắn theo phiên
        public int? UserId { get; set; }                      // null = khách vãng lai
        public string SenderName { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public bool IsFromAdmin { get; set; } = false;
        public bool IsRead { get; set; } = false;
    }
}
