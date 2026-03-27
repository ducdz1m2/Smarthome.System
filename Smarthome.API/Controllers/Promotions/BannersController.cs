using Microsoft.AspNetCore.Mvc;
using Smarthome.Application.DTOs.Promotions;
using Smarthome.Application.Services.Promotions;

namespace Smarthome.API.Controllers.Promotions
{
    [Route("api/[controller]")]
    [ApiController]
    public class BannersController : ControllerBase
    {
        private readonly IBannerService _bannerService;

        public BannersController(IBannerService bannerService)
        {
            _bannerService = bannerService;
        }

        // GET /api/banners
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var banners = await _bannerService.GetAllAsync();
            return Ok(banners);
        }

        // GET /api/banners/active
        [HttpGet("active")]
        public async Task<IActionResult> GetActive()
        {
            var banners = await _bannerService.GetActiveAsync();
            return Ok(banners);
        }

        // GET /api/banners/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var banner = await _bannerService.GetByIdAsync(id);
            if (banner == null) return NotFound(new { Message = $"Không tìm thấy banner #{id}" });
            return Ok(banner);
        }

        // POST /api/banners
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateBannerDto dto)
        {
            try
            {
                var banner = await _bannerService.CreateAsync(dto);
                return CreatedAtAction(nameof(GetById), new { id = banner.Id }, banner);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }

        // PUT /api/banners/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateBannerDto dto)
        {
            try
            {
                var result = await _bannerService.UpdateAsync(id, dto);
                if (!result) return NotFound(new { Message = $"Không tìm thấy banner #{id}" });
                return Ok(new { Message = "Cập nhật banner thành công" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }

        // DELETE /api/banners/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _bannerService.DeleteAsync(id);
            if (!result) return NotFound(new { Message = $"Không tìm thấy banner #{id}" });
            return Ok(new { Message = "Xóa banner thành công" });
        }

        // POST /api/banners/upload - Upload banner image
        [HttpPost("upload")]
        public async Task<IActionResult> UploadImage(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest(new { Message = "Không có file nào được chọn." });

            var storagePath = Path.Combine("C:", "Smarthome_Media", "Banners");
            if (!Directory.Exists(storagePath))
                Directory.CreateDirectory(storagePath);

            var fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
            var filePath = Path.Combine(storagePath, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
                await file.CopyToAsync(stream);

            // Return the URL that will be used to access the image
            var imageUrl = $"/media/banners/{fileName}";
            return Ok(new { Message = "Upload ảnh thành công!", FileName = fileName, ImageUrl = imageUrl });
        }
    }
}
