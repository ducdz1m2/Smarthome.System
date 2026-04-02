using Microsoft.AspNetCore.SignalR;
using Smarthome.API.Hubs;
using Smarthome.Application.Services.Notification;
using Smarthome.Domain.Entities.Content;
using Smarthome.Domain.Interfaces;
using System.Text.Json;

namespace Smarthome.API.Services
{
    public class NotificationService : INotificationService
    {
        private readonly IHubContext<NotificationHub> _hub;
        private readonly IServiceProvider _serviceProvider;

        public NotificationService(IHubContext<NotificationHub> hub, IServiceProvider serviceProvider)
        {
            _hub = hub;
            _serviceProvider = serviceProvider;
        }

        private async Task SaveAndSendNotificationAsync(Notification notif, object payload, string targetGroup)
        {
            using (var scope = _serviceProvider.CreateScope())
            {
                var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
                await unitOfWork.Repository<Notification>().AddAsync(notif);
                await unitOfWork.CompleteAsync();
            }

            // Gán lại ID sau khi lưu để payload có ID thực
            var finalPayload = JsonSerializer.Deserialize<Dictionary<string, object>>(JsonSerializer.Serialize(payload))!;
            finalPayload["id"] = notif.Id;

            await _hub.Clients.Group(targetGroup).SendAsync("ReceiveNotification", finalPayload);
        }

        public async Task NotifyOrderStatusChangedAsync(int userId, string orderNumber, string newStatus)
        {
            var title = "Cập nhật đơn hàng";
            var message = $"Đơn hàng #{orderNumber} đã chuyển sang trạng thái: {TranslateStatus(newStatus)}";
            var type = "order";
            var link = "/orders";

            var notif = new Notification
            {
                UserId = userId,
                Type = type,
                Title = title,
                Message = message,
                Link = link,
                CreatedDate = DateTime.Now,
                Metadata = JsonSerializer.Serialize(new { orderNumber, status = newStatus })
            };

            var payload = new
            {
                type,
                title,
                message,
                status = newStatus,
                orderNumber,
                link,
                createdAt = notif.CreatedDate
            };

            await SaveAndSendNotificationAsync(notif, payload, $"user_{userId}");
        }

        public async Task NotifyNewPromotionAsync(string promotionName, decimal discountPercent)
        {
            var title = "Khuyến mãi mới";
            var message = $"🎉 {promotionName} - Giảm {discountPercent}%! Mua ngay hôm nay.";
            var type = "promotion";
            var link = "/products";

            var notif = new Notification
            {
                UserId = null,
                Type = type,
                Title = title,
                Message = message,
                Link = link,
                CreatedDate = DateTime.Now
            };

            var payload = new
            {
                type,
                title,
                message,
                link,
                createdAt = notif.CreatedDate
            };

            await SaveAndSendNotificationAsync(notif, payload, "all");
        }

        public async Task NotifyNewChatMessageAsync(int userId)
        {
            var title = "Tin nhắn mới";
            var message = "Bạn có tin nhắn mới từ hỗ trợ SmartHome.";
            var type = "chat";

            var notif = new Notification
            {
                UserId = userId,
                Type = type,
                Title = title,
                Message = message,
                CreatedDate = DateTime.Now
            };

            var payload = new
            {
                type,
                title,
                message,
                link = (string?)null,
                createdAt = notif.CreatedDate
            };

            await SaveAndSendNotificationAsync(notif, payload, $"user_{userId}");
        }

        public async Task NotifyAdminNewChatAsync(string senderName, string sessionId)
        {
            var title = "Tin nhắn mới từ khách";
            var message = $"{senderName} vừa gửi tin nhắn.";
            var type = "admin_chat";
            var link = "/admin/chat";

            var notif = new Notification
            {
                IsAdmin = true,
                Type = type,
                Title = title,
                Message = message,
                Link = link,
                CreatedDate = DateTime.Now,
                Metadata = JsonSerializer.Serialize(new { sessionId })
            };

            var payload = new
            {
                type,
                title,
                message,
                sessionId,
                link,
                createdAt = notif.CreatedDate
            };

            await SaveAndSendNotificationAsync(notif, payload, "admin_notif");
        }

        public async Task NotifyAdminNewOrderAsync(string orderNumber, string customerName, decimal totalAmount)
        {
            var title = "Đơn hàng mới";
            var message = $"#{orderNumber} từ {customerName} - {totalAmount:N0}₫";
            var type = "admin_order";
            var link = "/admin/orders";

            var notif = new Notification
            {
                IsAdmin = true,
                Type = type,
                Title = title,
                Message = message,
                Link = link,
                CreatedDate = DateTime.Now,
                Metadata = JsonSerializer.Serialize(new { orderNumber })
            };

            var payload = new
            {
                type,
                title,
                message,
                link,
                createdAt = notif.CreatedDate
            };

            await SaveAndSendNotificationAsync(notif, payload, "admin_notif");
        }

        public async Task NotifyAdminLowStockAsync(string productName, int stockQuantity)
        {
            var title = "Sắp hết hàng";
            var message = $"{productName} chỉ còn {stockQuantity} sản phẩm.";
            var type = "admin_stock";
            var link = "/admin/inventory";

            var notif = new Notification
            {
                IsAdmin = true,
                Type = type,
                Title = title,
                Message = message,
                Link = link,
                CreatedDate = DateTime.Now
            };

            var payload = new
            {
                type,
                title,
                message,
                link,
                createdAt = notif.CreatedDate
            };

            await SaveAndSendNotificationAsync(notif, payload, "admin_notif");
        }

        public async Task NotifyAdminOutOfStockAsync(string productName)
        {
            var title = "Hết hàng";
            var message = $"{productName} đã hết hàng!";
            var type = "admin_stock";
            var link = "/admin/inventory";

            var notif = new Notification
            {
                IsAdmin = true,
                Type = type,
                Title = title,
                Message = message,
                Link = link,
                CreatedDate = DateTime.Now
            };

            var payload = new
            {
                type,
                title,
                message,
                link,
                createdAt = notif.CreatedDate
            };

            await SaveAndSendNotificationAsync(notif, payload, "admin_notif");
        }

        public async Task NotifyAdminPromotionExpiredAsync(string promotionName)
        {
            var title = "Khuyến mãi hết hạn";
            var message = $"Chương trình \"{promotionName}\" đã hết hạn.";
            var type = "admin_promotion";
            var link = "/admin/promotions";

            var notif = new Notification
            {
                IsAdmin = true,
                Type = type,
                Title = title,
                Message = message,
                Link = link,
                CreatedDate = DateTime.Now
            };

            var payload = new
            {
                type,
                title,
                message,
                link,
                createdAt = notif.CreatedDate
            };

            await SaveAndSendNotificationAsync(notif, payload, "admin_notif");
        }

        public async Task NotifyAdminOrderCancelledAsync(string orderNumber, string cancelReason)
        {
            var title = "Đơn hàng bị hủy";
            var message = $"Đơn #{orderNumber} đã bị khách hủy. Lý do: {cancelReason}";
            var type = "admin_order_cancelled";
            var link = "/admin/orders";

            var notif = new Notification
            {
                IsAdmin = true,
                Type = type,
                Title = title,
                Message = message,
                Link = link,
                CreatedDate = DateTime.Now,
                Metadata = JsonSerializer.Serialize(new { orderNumber, cancelReason })
            };

            var payload = new
            {
                type,
                title,
                message,
                link,
                createdAt = notif.CreatedDate
            };

            await SaveAndSendNotificationAsync(notif, payload, "admin_notif");
        }

        public async Task NotifyAdminReturnRequestAsync(string orderNumber, string returnReason)
        {
            var title = "Yêu cầu trả hàng mới";
            var message = $"Đơn #{orderNumber} - Lý do: {returnReason}";
            var type = "admin_return_request";
            var link = "/admin/orders";

            var notif = new Notification
            {
                IsAdmin = true,
                Type = type,
                Title = title,
                Message = message,
                Link = link,
                CreatedDate = DateTime.Now,
                Metadata = JsonSerializer.Serialize(new { orderNumber, returnReason })
            };

            var payload = new
            {
                type,
                title,
                message,
                link,
                createdAt = notif.CreatedDate
            };

            await SaveAndSendNotificationAsync(notif, payload, "admin_notif");
        }

        public async Task NotifyUserReturnApprovedAsync(int userId, string orderNumber)
        {
            var title = "Yêu cầu trả hàng được duyệt";
            var message = $"Đơn hàng #{orderNumber} đã được duyệt trả hàng. Bạn sẽ nhận được hoàn tiền trong 3-5 ngày làm việc.";
            var type = "return_approved";
            var link = "/orders";

            var notif = new Notification
            {
                UserId = userId,
                Type = type,
                Title = title,
                Message = message,
                Link = link,
                CreatedDate = DateTime.Now,
                Metadata = JsonSerializer.Serialize(new { orderNumber })
            };

            var payload = new
            {
                type,
                title,
                message,
                link,
                createdAt = notif.CreatedDate
            };

            await SaveAndSendNotificationAsync(notif, payload, $"user_{userId}");
        }

        public async Task NotifyUserReturnRejectedAsync(int userId, string orderNumber, string? reason)
        {
            var title = "Yêu cầu trả hàng bị từ chối";
            var message = $"Đơn hàng #{orderNumber} không đủ điều kiện trả hàng. {(reason != null ? $"Lý do: {reason}" : "")}";
            var type = "return_rejected";
            var link = "/orders";

            var notif = new Notification
            {
                UserId = userId,
                Type = type,
                Title = title,
                Message = message,
                Link = link,
                CreatedDate = DateTime.Now,
                Metadata = JsonSerializer.Serialize(new { orderNumber, reason })
            };

            var payload = new
            {
                type,
                title,
                message,
                link,
                createdAt = notif.CreatedDate
            };

            await SaveAndSendNotificationAsync(notif, payload, $"user_{userId}");
        }

        private static string TranslateStatus(string status) => status switch
        {
            "Pending"    => "Chờ xác nhận",
            "Confirmed"  => "Đã xác nhận",
            "Shipping"   => "Đang giao hàng",
            "Delivered"  => "Đã giao hàng",
            "Cancelled"  => "Đã hủy",
            "Returned"   => "Đã trả hàng",
            _ => status
        };
    }
}
