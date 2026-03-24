using Microsoft.AspNetCore.Mvc;
using Smarthome.Application.Services.Catalog;
using Smarthome.Domain.Specifications; // Để dùng ProductSpecParams

namespace Smarthome.API.Controllers.Catalog
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _productService;
        private readonly IWebHostEnvironment _env;

        public ProductsController(IProductService productService, IWebHostEnvironment env)
        {
            _productService = productService;
            _env = env;
        }

        [HttpGet]
        public async Task<IActionResult> GetProducts([FromQuery] ProductSpecParams @params)
        {
            var products = await _productService.GetProductsAsync(@params);
            return Ok(products);
        }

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
            {
                await file.CopyToAsync(stream);
            }

        
            await _productService.AddProductImageAsync(id, fileName);

            return Ok(new
            {
                Message = "Đã lưu vào kho ảnh thành công!",
                FileName = fileName,
                Path = filePath 
            });
        }
    }
}