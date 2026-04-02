using Smarthome.Domain.Entities.Common;

namespace Smarthome.Domain.Entities.Content
{
    public class Notification : BaseEntity
    {
        public int? UserId { get; set; } // Null if for all users (promotions)
        public string Type { get; set; } = string.Empty; // order, promotion, chat, admin_chat, etc.
        public string Title { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public string? Link { get; set; }
        public bool IsRead { get; set; } = false;
        public bool IsAdmin { get; set; } = false; // True if for admin panel
        public string? Metadata { get; set; } // Store extra info as JSON if needed (orderNumber, sessionId)
    }
}
