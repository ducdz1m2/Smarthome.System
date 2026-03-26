using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Smarthome.Application.Services.Content;
using System.Security.Claims;

namespace Smarthome.API.Controllers.Content
{
    [Route("api/wishlist")]
    [ApiController]
    [Authorize]
    public class WishlistController : ControllerBase
    {
        private readonly IWishlistService _wishlistService;
        public WishlistController(IWishlistService wishlistService) => _wishlistService = wishlistService;

        private int GetUserId() => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        // GET /api/wishlist
        [HttpGet]
        public async Task<IActionResult> GetWishlist()
        {
            var items = await _wishlistService.GetWishlistAsync(GetUserId());
            return Ok(items);
        }

        // POST /api/wishlist/{productId}
        [HttpPost("{productId}")]
        public async Task<IActionResult> Add(int productId)
        {
            await _wishlistService.AddToWishlistAsync(GetUserId(), productId);
            return Ok(new { Message = "Đã thêm vào danh sách yêu thích." });
        }

        // DELETE /api/wishlist/{productId}
        [HttpDelete("{productId}")]
        public async Task<IActionResult> Remove(int productId)
        {
            await _wishlistService.RemoveFromWishlistAsync(GetUserId(), productId);
            return Ok(new { Message = "Đã xóa khỏi danh sách yêu thích." });
        }

        // GET /api/wishlist/{productId}/check
        [HttpGet("{productId}/check")]
        public async Task<IActionResult> Check(int productId)
        {
            var result = await _wishlistService.IsInWishlistAsync(GetUserId(), productId);
            return Ok(new { isInWishlist = result });
        }
    }
}
