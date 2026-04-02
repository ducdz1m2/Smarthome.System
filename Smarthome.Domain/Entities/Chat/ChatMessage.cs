using Smarthome.Domain.Entities.Common;

namespace Smarthome.Domain.Entities.Chat
{
    public class ChatMessage : BaseEntity
    {
        public string SessionId { get; set; } = string.Empty;
        public int? UserId { get; set; }
        public string SenderName { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public bool IsFromAdmin { get; set; } = false;
        public bool IsRead { get; set; } = false;

        // File attachment fields
        public string? FileUrl { get; set; }
        public string? FileName { get; set; }
        public string? FileType { get; set; }
        public long? FileSize { get; set; }
        public MessageType MessageType { get; set; } = MessageType.Text;
    }

    public enum MessageType
    {
        Text = 0,
        Image = 1,
        File = 2
    }
}
