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
        private readonly IFileUploadService _fileUploadService;

        public ChatController(IChatService chatService, IFileUploadService fileUploadService)
        {
            _chatService = chatService;
            _fileUploadService = fileUploadService;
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

        // POST /api/chat/upload - Upload file đính kèm
        [HttpPost("upload")]
        public async Task<IActionResult> UploadFile(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("No file uploaded");

            try
            {
                var result = await _fileUploadService.UploadFileAsync(file, "chat");
                return Ok(new
                {
                    fileUrl = result.FileUrl,
                    fileName = result.FileName,
                    fileType = result.FileType,
                    fileSize = result.FileSize,
                    isImage = result.IsImage
                });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Upload failed: {ex.Message}");
            }
        }
    }
}
