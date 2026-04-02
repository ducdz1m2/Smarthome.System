using Microsoft.AspNetCore.SignalR;
using Smarthome.Application.Services.Chat;
using Smarthome.Application.Services.Notification;

namespace Smarthome.API.Hubs
{
    public class ChatHub : Hub
    {
        private readonly IChatService _chatService;
        private readonly INotificationService _notificationService;

        public ChatHub(IChatService chatService, INotificationService notificationService)
        {
            _chatService = chatService;
            _notificationService = notificationService;
        }

        // Khách hàng gửi tin nhắn
        public async Task SendMessage(string sessionId, string senderName, string content, int? userId)
        {
            var msg = await _chatService.SaveMessageAsync(sessionId, userId, senderName, content, isFromAdmin: false);

            await Clients.Caller.SendAsync("ReceiveMessage", msg);
            await Clients.OthersInGroup(sessionId).SendAsync("ReceiveMessage", msg);
            await Clients.Group("admins").SendAsync("ReceiveMessage", msg);

            // Push notification cho admin qua notification hub
            await _notificationService.NotifyAdminNewChatAsync(senderName, sessionId);
        }

        // Admin gửi tin nhắn trả lời
        public async Task AdminReply(string sessionId, string content)
        {
            var msg = await _chatService.SaveMessageAsync(sessionId, null, "Admin", content, isFromAdmin: true);

            await Clients.Caller.SendAsync("ReceiveMessage", msg);
            await Clients.Group(sessionId).SendAsync("ReceiveMessage", msg);
            await Clients.OthersInGroup("admins").SendAsync("ReceiveMessage", msg);

            // Push notification cho user nếu có userId
            var userId = await _chatService.GetSessionUserIdAsync(sessionId);
            if (userId.HasValue)
                await _notificationService.NotifyNewChatMessageAsync(userId.Value);
        }

        // Khách hàng gửi tin nhắn có file đính kèm
        public async Task SendMessageWithFile(string sessionId, string senderName, string content, int? userId, string fileUrl, string fileName, string fileType, long fileSize, int messageType)
        {
            var msg = await _chatService.SaveMessageWithFileAsync(sessionId, userId, senderName, content, isFromAdmin: false, fileUrl, fileName, fileType, fileSize, messageType);

            await Clients.Caller.SendAsync("ReceiveMessage", msg);
            await Clients.OthersInGroup(sessionId).SendAsync("ReceiveMessage", msg);
            await Clients.Group("admins").SendAsync("ReceiveMessage", msg);

            // Push notification cho admin qua notification hub
            await _notificationService.NotifyAdminNewChatAsync(senderName, sessionId);
        }

        // Admin gửi tin nhắn trả lời có file đính kèm
        public async Task AdminReplyWithFile(string sessionId, string content, string fileUrl, string fileName, string fileType, long fileSize, int messageType)
        {
            var msg = await _chatService.SaveMessageWithFileAsync(sessionId, null, "Admin", content, isFromAdmin: true, fileUrl, fileName, fileType, fileSize, messageType);

            await Clients.Caller.SendAsync("ReceiveMessage", msg);
            await Clients.Group(sessionId).SendAsync("ReceiveMessage", msg);
            await Clients.OthersInGroup("admins").SendAsync("ReceiveMessage", msg);

            // Push notification cho user nếu có userId
            var userId = await _chatService.GetSessionUserIdAsync(sessionId);
            if (userId.HasValue)
                await _notificationService.NotifyNewChatMessageAsync(userId.Value);
        }

        public async Task JoinSession(string sessionId)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, sessionId);
        }

        public async Task JoinAdminGroup()
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, "admins");
        }

        public async Task JoinSessionAsAdmin(string sessionId)
        {
            await _chatService.MarkSessionAsReadAsync(sessionId);
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            await base.OnDisconnectedAsync(exception);
        }
    }
}
