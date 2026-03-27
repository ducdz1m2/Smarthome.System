using Microsoft.AspNetCore.SignalR;
using Smarthome.Application.Services.Chat;

namespace Smarthome.API.Hubs
{
    public class ChatHub : Hub
    {
        private readonly IChatService _chatService;

        public ChatHub(IChatService chatService)
        {
            _chatService = chatService;
        }

        // Khách hàng gửi tin nhắn
        public async Task SendMessage(string sessionId, string senderName, string content, int? userId)
        {
            var msg = await _chatService.SaveMessageAsync(sessionId, userId, senderName, content, isFromAdmin: false);

            // Gửi lại cho chính khách đang gửi (echo confirm)
            await Clients.Caller.SendAsync("ReceiveMessage", msg);

            // Gửi cho các khách khác trong cùng session (nếu có)
            await Clients.OthersInGroup(sessionId).SendAsync("ReceiveMessage", msg);

            // Gửi cho tất cả admin
            await Clients.Group("admins").SendAsync("ReceiveMessage", msg);
        }

        // Admin gửi tin nhắn trả lời
        public async Task AdminReply(string sessionId, string content)
        {
            var msg = await _chatService.SaveMessageAsync(sessionId, null, "Admin", content, isFromAdmin: true);

            // Gửi lại cho chính admin đang reply
            await Clients.Caller.SendAsync("ReceiveMessage", msg);

            // Gửi cho khách trong session
            await Clients.Group(sessionId).SendAsync("ReceiveMessage", msg);

            // Gửi cho các admin khác
            await Clients.OthersInGroup("admins").SendAsync("ReceiveMessage", msg);
        }

        // Khách join vào session của mình
        public async Task JoinSession(string sessionId)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, sessionId);
        }

        // Admin join vào group admins để nhận tất cả tin nhắn
        public async Task JoinAdminGroup()
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, "admins");
        }

        // Admin mở một session cụ thể để reply - KHÔNG join group sessionId
        // để tránh nhận duplicate (admin đã nhận qua group "admins")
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
