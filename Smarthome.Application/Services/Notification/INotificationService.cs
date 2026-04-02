namespace Smarthome.Application.Services.Notification
{
    public interface INotificationService
    {
        // User notifications
        Task NotifyOrderStatusChangedAsync(int userId, string orderNumber, string newStatus);
        Task NotifyNewPromotionAsync(string promotionName, decimal discountPercent);
        Task NotifyNewChatMessageAsync(int userId);
        Task NotifyUserReturnApprovedAsync(int userId, string orderNumber);
        Task NotifyUserReturnRejectedAsync(int userId, string orderNumber, string? reason);

        // Admin notifications
        Task NotifyAdminNewChatAsync(string senderName, string sessionId);
        Task NotifyAdminNewOrderAsync(string orderNumber, string customerName, decimal totalAmount);
        Task NotifyAdminLowStockAsync(string productName, int stockQuantity);
        Task NotifyAdminOutOfStockAsync(string productName);
        Task NotifyAdminPromotionExpiredAsync(string promotionName);
        Task NotifyAdminOrderCancelledAsync(string orderNumber, string cancelReason);
        Task NotifyAdminReturnRequestAsync(string orderNumber, string returnReason);
    }
}
