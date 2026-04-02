using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Smarthome.Application.DTOs.Catalog;
using Smarthome.Application.Services.Catalog;

namespace Smarthome.API.Controllers.Catalog
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class ProductAttributesController : ControllerBase
    {
        private readonly IProductAttributeService _productAttributeService;

        public ProductAttributesController(IProductAttributeService productAttributeService)
        {
            _productAttributeService = productAttributeService;
        }

        // GET /api/productattributes
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var attributes = await _productAttributeService.GetAllAsync();
            return Ok(attributes);
        }

        // GET /api/productattributes/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var attribute = await _productAttributeService.GetByIdAsync(id);
            if (attribute == null) return NotFound(new { Message = $"Không tìm thấy thuộc tính #{id}" });
            return Ok(attribute);
        }

        // POST /api/productattributes
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateProductAttributeDto dto)
        {
            try
            {
                var attribute = await _productAttributeService.CreateAsync(dto);
                return CreatedAtAction(nameof(GetById), new { id = attribute.Id }, attribute);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }

        // PUT /api/productattributes/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateProductAttributeDto dto)
        {
            try
            {
                var result = await _productAttributeService.UpdateAsync(id, dto);
                if (!result) return NotFound(new { Message = $"Không tìm thấy thuộc tính #{id}" });
                return Ok(new { Message = "Cập nhật thuộc tính thành công" });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }

        // DELETE /api/productattributes/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _productAttributeService.DeleteAsync(id);
            if (!result) return NotFound(new { Message = $"Không tìm thấy thuộc tính #{id}" });
            return Ok(new { Message = "Xóa thuộc tính thành công" });
        }
    }
}
