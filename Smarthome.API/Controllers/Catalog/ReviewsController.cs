using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Smarthome.Application.DTOs.Catalog;
using Smarthome.Application.Services.Catalog;
using System.Security.Claims;

namespace Smarthome.API.Controllers.Catalog
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ReviewsController : ControllerBase
    {
        private readonly IReviewService _reviewService;
        public ReviewsController(IReviewService reviewService) => _reviewService = reviewService;

        private int GetUserId() => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        private bool IsAdmin() => User.IsInRole("Admin");

        // POST /api/reviews
        [HttpPost]
        public async Task<IActionResult> CreateReview([FromBody] CreateReviewDto dto)
        {
            try
            {
                var comment = await _reviewService.CreateReviewAsync(GetUserId(), dto);
                return Ok(new { message = "Đánh giá thành công!", id = comment.Id });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Forbid(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // GET /api/reviews/my-reviews
        [HttpGet("my-reviews")]
        public async Task<IActionResult> GetMyReviews()
        {
            var reviews = await _reviewService.GetMyReviewsAsync(GetUserId());
            return Ok(reviews);
        }

        // POST /api/reviews/reply
        [HttpPost("reply")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ReplyToReview([FromBody] ReviewReplyDto dto)
        {
            try
            {
                var comment = await _reviewService.ReplyToReviewAsync(GetUserId(), dto);
                return Ok(new { message = "Phản hồi thành công!", id = comment.Id });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // GET /api/reviews
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAllReviews([FromQuery] int pageIndex = 1, [FromQuery] int pageSize = 10, [FromQuery] int? productId = null, [FromQuery] int? userId = null)
        {
            var result = await _reviewService.GetAllReviewsAsync(pageIndex, pageSize, productId, userId);
            return Ok(result);
        }

        // DELETE /api/reviews/{id}
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteReview(int id)
        {
            var success = await _reviewService.DeleteReviewAsync(id);
            if (!success) return NotFound(new { message = "Không tìm thấy đánh giá." });
            return Ok(new { message = "Đã xóa đánh giá." });
        }

        // POST /api/reviews/{id}/toggle
        [HttpPost("{id}/toggle")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ToggleReview(int id)
        {
            var success = await _reviewService.ToggleReviewVisibilityAsync(id);
            if (!success) return NotFound(new { message = "Không tìm thấy đánh giá." });
            return Ok(new { message = "Đã thay đổi trạng thái hiển thị." });
        }
    }
}
