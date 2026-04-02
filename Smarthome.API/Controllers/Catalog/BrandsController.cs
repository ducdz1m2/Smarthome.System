using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Smarthome.Application.DTOs.Catalog;
using Smarthome.Application.Services.Catalog;
using System.IO;

namespace Smarthome.API.Controllers.Catalog
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class BrandsController : ControllerBase
    {
        private readonly IBrandService _brandService;

        public BrandsController(IBrandService brandService)
        {
            _brandService = brandService;
        }

        // GET /api/brands
        [HttpGet]
        public async Task<IActionResult> GetBrands()
        {
            var brands = await _brandService.GetBrandsAsync();
            return Ok(brands);
        }

        // GET /api/brands/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetBrand(int id)
        {
            var brand = await _brandService.GetBrandByIdAsync(id);
            if (brand == null) return NotFound();
            return Ok(brand);
        }

        // POST /api/brands
        [HttpPost]
        public async Task<IActionResult> CreateBrand([FromBody] CreateBrandDto dto)
        {
            try
            {
                var brand = await _brandService.CreateBrandAsync(dto);
                return Ok(brand);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }

        // POST /api/brands/upload-logo
        [HttpPost("upload-logo")]
        public async Task<IActionResult> UploadLogo(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest(new { Message = "Không có file nào được chọn" });

            try
            {
                var logosFolder = Path.Combine("C:", "Smarthome_Media", "Logos");
                if (!Directory.Exists(logosFolder))
                    Directory.CreateDirectory(logosFolder);

                var fileName = $"{Guid.NewGuid()}_{file.FileName}";
                var filePath = Path.Combine(logosFolder, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                // Trả về URL tương đối
                var imageUrl = $"/logos/{fileName}";
                return Ok(new { imageUrl });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }

        // PUT /api/brands/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateBrand(int id, [FromBody] UpdateBrandDto dto)
        {
            try
            {
                var result = await _brandService.UpdateBrandAsync(id, dto);
                if (!result) return NotFound();
                return Ok(new { Message = "Cập nhật thương hiệu thành công" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }

        // DELETE /api/brands/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBrand(int id)
        {
            var result = await _brandService.DeleteBrandAsync(id);
            if (!result) return NotFound();
            return Ok(new { Message = "Xóa thương hiệu thành công" });
        }

        // POST /api/brands/{id}/activate
        [HttpPost("{id}/activate")]
        public async Task<IActionResult> ActivateBrand(int id)
        {
            var result = await _brandService.ActivateBrandAsync(id);
            if (!result) return NotFound();
            return Ok(new { Message = "Kích hoạt thương hiệu thành công" });
        }
    }
}