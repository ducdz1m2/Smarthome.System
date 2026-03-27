using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Smarthome.Application.Services.Chat;

namespace Smarthome.API.Controllers.Chat
{
    [Route("api/[controller]")]
    [ApiController]
    public class ChatController : ControllerBase
    {
        private readonly IChatService _chatService;

        public ChatController(IChatService chatService)
        {
            _chatService = chatService;
        }

        // GET /api/chat/sessions - Admin xem tất cả sessions
        [HttpGet("sessions")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetSessions()
        {
            var sessions = await _chatService.GetAllSessionsAsync();
            return Ok(sessions);
        }

        // GET /api/chat/sessions/{sessionId} - Lấy lịch sử tin nhắn (paged)
        [HttpGet("sessions/{sessionId}")]
        public async Task<IActionResult> GetMessages(string sessionId, [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
        {
            var result = await _chatService.GetSessionMessagesPagedAsync(sessionId, page, pageSize);
            return Ok(result);
        }

        // POST /api/chat/sessions/{sessionId}/read - Đánh dấu đã đọc
        [HttpPost("sessions/{sessionId}/read")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> MarkRead(string sessionId)
        {
            await _chatService.MarkSessionAsReadAsync(sessionId);
            return Ok();
        }
    }
}
