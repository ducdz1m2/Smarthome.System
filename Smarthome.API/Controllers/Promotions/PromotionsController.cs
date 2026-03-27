using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Smarthome.Application.DTOs.Promotions;
using Smarthome.Application.Services.Promotions;

namespace Smarthome.API.Controllers.Promotions
{
    [Route("api/[controller]")]
    [ApiController]
    public class PromotionsController : ControllerBase
    {
        private readonly IPromotionService _promotionService;

        public PromotionsController(IPromotionService promotionService)
        {
            _promotionService = promotionService;
        }

        // GET /api/promotions
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var promotions = await _promotionService.GetAllAsync();
            return Ok(promotions);
        }

        // GET /api/promotions/active
        [HttpGet("active")]
        public async Task<IActionResult> GetActive()
        {
            var promotions = await _promotionService.GetActiveAsync();
            return Ok(promotions);
        }

        // GET /api/promotions/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var promotion = await _promotionService.GetByIdAsync(id);
            if (promotion == null) return NotFound(new { Message = $"Không tìm thấy khuyến mãi #{id}" });
            return Ok(promotion);
        }

        // POST /api/promotions
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([FromBody] CreatePromotionDto dto)
        {
            try
            {
                var promotion = await _promotionService.CreateAsync(dto);
                return CreatedAtAction(nameof(GetById), new { id = promotion.Id }, promotion);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }

        // PUT /api/promotions/{id}
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdatePromotionDto dto)
        {
            try
            {
                var result = await _promotionService.UpdateAsync(id, dto);
                if (!result) return NotFound(new { Message = $"Không tìm thấy khuyến mãi #{id}" });
                return Ok(new { Message = "Cập nhật khuyến mãi thành công" });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }

        // DELETE /api/promotions/{id}
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _promotionService.DeleteAsync(id);
            if (!result) return NotFound(new { Message = $"Không tìm thấy khuyến mãi #{id}" });
            return Ok(new { Message = "Xóa khuyến mãi thành công" });
        }
    }
}
