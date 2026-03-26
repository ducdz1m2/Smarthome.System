using Microsoft.AspNetCore.Mvc;
using Smarthome.Application.Services.Catalog;
using Smarthome.Domain.Specifications;

namespace Smarthome.API.Controllers.Catalog
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _productService;

        public ProductsController(IProductService productService)
        {
            _productService = productService;
        }

        // GET /api/products?search=&categoryId=&brandId=&sort=&pageIndex=1&pageSize=10
        [HttpGet]
        public async Task<IActionResult> GetProducts([FromQuery] ProductSpecParams @params)
        {
            var result = await _productService.GetProductsAsync(@params);
            return Ok(result);
        }

        // GET /api/products/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetProductById(int id)
        {
            var product = await _productService.GetProductByIdAsync(id);
            if (product == null) return NotFound(new { Message = $"Không tìm thấy sản phẩm #{id}" });
            return Ok(product);
        }

        // POST /api/products/{id}/images
        [HttpPost("{id}/images")]
        public async Task<IActionResult> UploadImage(int id, IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("Không có file nào được chọn.");

            var storagePath = Path.Combine("C:", "Smarthome_Media", "Products");
            if (!Directory.Exists(storagePath))
                Directory.CreateDirectory(storagePath);

            var fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
            var filePath = Path.Combine(storagePath, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
                await file.CopyToAsync(stream);

            await _productService.AddProductImageAsync(id, fileName);

            return Ok(new { Message = "Upload ảnh thành công!", FileName = fileName });
        }
    }
}
