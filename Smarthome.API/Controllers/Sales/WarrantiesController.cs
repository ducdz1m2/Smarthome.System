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
    public class WarrantiesController : ControllerBase
    {
        private readonly IWarrantyService _warrantyService;

        public WarrantiesController(IWarrantyService warrantyService)
        {
            _warrantyService = warrantyService;
        }

        private int GetUserId() => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        private bool IsAdmin() => User.IsInRole("Admin");

        // ========== USER ENDPOINTS ==========

        // GET /api/warranties/my - Lấy danh sách bảo hành của tôi
        [HttpGet("my")]
        public async Task<IActionResult> GetMyWarranties()
        {
            var warranties = await _warrantyService.GetMyWarrantiesAsync(GetUserId());
            return Ok(warranties);
        }

        // GET /api/warranties/my/{id} - Chi tiết bảo hành của tôi
        [HttpGet("my/{id}")]
        public async Task<IActionResult> GetMyWarrantyDetail(int id)
        {
            var warranty = await _warrantyService.GetWarrantyDetailAsync(id, GetUserId());
            if (warranty == null) return NotFound(new { Message = "Không tìm thấy thông tin bảo hành" });
            return Ok(warranty);
        }

        // POST /api/warranties/claims - Tạo yêu cầu bảo hành mới
        [HttpPost("claims")]
        public async Task<IActionResult> CreateClaim([FromBody] CreateWarrantyClaimRequest request)
        {
            try
            {
                var claim = await _warrantyService.CreateClaimAsync(GetUserId(), request);
                return Ok(new { Message = "Yêu cầu bảo hành đã được gửi thành công", Claim = claim });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }

        // GET /api/warranties/my/claims - Lấy danh sách yêu cầu bảo hành của tôi
        [HttpGet("my/claims")]
        public async Task<IActionResult> GetMyClaims()
        {
            var claims = await _warrantyService.GetMyClaimsAsync(GetUserId());
            return Ok(claims);
        }

        // ========== ADMIN ENDPOINTS ==========

        // GET /api/warranties - Lấy tất cả bảo hành (Admin)
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAllWarranties()
        {
            var warranties = await _warrantyService.GetAllWarrantiesAsync();
            return Ok(warranties);
        }

        // GET /api/warranties/{id} - Chi tiết bảo hành (Admin)
        [HttpGet("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetWarrantyDetail(int id)
        {
            var warranty = await _warrantyService.GetWarrantyByIdAsync(id);
            if (warranty == null) return NotFound(new { Message = "Không tìm thấy thông tin bảo hành" });
            return Ok(warranty);
        }

        // GET /api/warranties/claims/pending - Yêu cầu bảo hành chờ xử lý
        [HttpGet("claims/pending")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetPendingClaims()
        {
            var claims = await _warrantyService.GetPendingClaimsAsync();
            return Ok(claims);
        }

        // GET /api/warranties/claims/all - Tất cả yêu cầu bảo hành
        [HttpGet("claims/all")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAllClaims()
        {
            var claims = await _warrantyService.GetAllClaimsAsync();
            return Ok(claims);
        }

        // PUT /api/warranties/claims/{id}/status - Cập nhật trạng thái yêu cầu
        [HttpPut("claims/{id}/status")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateClaimStatus(int id, [FromBody] UpdateWarrantyClaimStatusRequest request)
        {
            try
            {
                var handledById = GetUserId();
                var result = await _warrantyService.UpdateClaimStatusAsync(id, request, handledById);
                if (!result) return NotFound(new { Message = "Không tìm thấy yêu cầu bảo hành" });
                return Ok(new { Message = "Cập nhật trạng thái thành công" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }
    }
}
