using Microsoft.AspNetCore.Mvc;
using Smarthome.Application.DTOs.Promotions;
using Smarthome.Application.Services.Promotions;

namespace Smarthome.API.Controllers.Promotions
{
    [Route("api/[controller]")]
    [ApiController]
    public class CouponsController : ControllerBase
    {
        private readonly ICouponService _couponService;

        public CouponsController(ICouponService couponService)
        {
            _couponService = couponService;
        }

        // GET /api/coupons
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var coupons = await _couponService.GetAllAsync();
            return Ok(coupons);
        }

        // GET /api/coupons/active
        [HttpGet("active")]
        public async Task<IActionResult> GetActive()
        {
            var coupons = await _couponService.GetActiveAsync();
            return Ok(coupons);
        }

        // GET /api/coupons/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var coupon = await _couponService.GetByIdAsync(id);
            if (coupon == null) return NotFound(new { Message = $"Không tìm thấy coupon #{id}" });
            return Ok(coupon);
        }

        // GET /api/coupons/code/{code}
        [HttpGet("code/{code}")]
        public async Task<IActionResult> GetByCode(string code)
        {
            var coupon = await _couponService.GetByCodeAsync(code);
            if (coupon == null) return NotFound(new { Message = $"Không tìm thấy coupon '{code}'" });
            return Ok(coupon);
        }

        // POST /api/coupons
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateCouponDto dto)
        {
            try
            {
                var coupon = await _couponService.CreateAsync(dto);
                return CreatedAtAction(nameof(GetById), new { id = coupon.Id }, coupon);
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

        // PUT /api/coupons/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateCouponDto dto)
        {
            try
            {
                var result = await _couponService.UpdateAsync(id, dto);
                if (!result) return NotFound(new { Message = $"Không tìm thấy coupon #{id}" });
                return Ok(new { Message = "Cập nhật coupon thành công" });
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

        // DELETE /api/coupons/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _couponService.DeleteAsync(id);
            if (!result) return NotFound(new { Message = $"Không tìm thấy coupon #{id}" });
            return Ok(new { Message = "Xóa coupon thành công" });
        }

        // POST /api/coupons/validate
        [HttpPost("validate")]
        public async Task<IActionResult> Validate([FromBody] ApplyCouponDto dto)
        {
            var result = await _couponService.ValidateCouponAsync(dto.Code, dto.OrderTotal);
            return Ok(result);
        }

        // POST /api/coupons/apply
        [HttpPost("apply")]
        public async Task<IActionResult> Apply([FromBody] ApplyCouponDto dto)
        {
            var result = await _couponService.ApplyCouponAsync(dto.Code);
            if (!result) return BadRequest(new { Message = "Không thể áp dụng coupon" });
            return Ok(new { Message = "Áp dụng coupon thành công" });
        }
    }
}
