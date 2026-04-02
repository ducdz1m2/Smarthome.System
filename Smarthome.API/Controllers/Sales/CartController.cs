using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Smarthome.Application.DTOs.Sales;
using Smarthome.Application.Services.Sales;
using System.Security.Claims;

namespace Smarthome.API.Controllers.Sales
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CartController : ControllerBase
    {
        private readonly ICartService _cartService;

        public CartController(ICartService cartService)
        {
            _cartService = cartService;
        }

        private int GetUserId() =>
            int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        // GET /api/cart
        [HttpGet]
        public async Task<IActionResult> GetCart()
        {
            var items = await _cartService.GetCartAsync(GetUserId());
            return Ok(items);
        }

        // POST /api/cart
        [HttpPost]
        public async Task<IActionResult> AddToCart([FromBody] AddToCartDto dto)
        {
            try
            {
                var item = await _cartService.AddToCartAsync(GetUserId(), dto);
                return Ok(item);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }

        // PUT /api/cart/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCartItem(int id, [FromBody] UpdateCartItemDto dto)
        {
            try
            {
                var item = await _cartService.UpdateCartItemAsync(GetUserId(), id, dto);
                return Ok(item);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }

        // DELETE /api/cart/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> RemoveCartItem(int id)
        {
            try
            {
                await _cartService.RemoveCartItemAsync(GetUserId(), id);
                return Ok(new { Message = "Đã xóa sản phẩm khỏi giỏ hàng." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }

        // DELETE /api/cart
        [HttpDelete]
        public async Task<IActionResult> ClearCart()
        {
            await _cartService.ClearCartAsync(GetUserId());
            return Ok(new { Message = "Đã xóa toàn bộ giỏ hàng." });
        }
    }
}
