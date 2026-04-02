using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Smarthome.Application.DTOs.Catalog;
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

        // GET /api/products/admin/all - Admin: lấy tất cả kể cả inactive
        [HttpGet("admin/all")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAllProductsAdmin([FromQuery] ProductSpecParams @params)
        {
            var result = await _productService.GetAllProductsAdminAsync(@params);
            return Ok(result);
        }

        // GET /api/products/{id}/related
        [HttpGet("{id}/related")]
        public async Task<IActionResult> GetRelatedProducts(int id, [FromQuery] int count = 4)
        {
            var product = await _productService.GetProductByIdAsync(id);
            if (product == null) return NotFound(new { Message = $"Không tìm thấy sản phẩm #{id}" });
            
            var related = await _productService.GetRelatedProductsAsync(id, product.CategoryId, count);
            return Ok(related);
        }

        // GET /api/products/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetProductById(int id)
        {
            var product = await _productService.GetProductByIdAsync(id);
            if (product == null) return NotFound(new { Message = $"Không tìm thấy sản phẩm #{id}" });
            return Ok(product);
        }

        // POST /api/products/create-sample-data (Development only)
        [HttpPost("create-sample-data")]
        public async Task<IActionResult> CreateSampleData()
        {
            await _productService.CreateSampleDataAsync();
            return Ok(new { message = "Sample data created successfully" });
        }

        // GET /api/products/supplier/{supplierId}
        [HttpGet("supplier/{supplierId}")]
        public async Task<IActionResult> GetProductsBySupplier(int supplierId)
        {
            var products = await _productService.GetProductsBySupplierAsync(supplierId);
            return Ok(products);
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

        // Admin CRUD endpoints
        // POST /api/products
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CreateProduct([FromBody] CreateProductDto dto)
        {
            try
            {
                var product = await _productService.CreateProductAsync(dto);
                return CreatedAtAction(nameof(GetProductById), new { id = product.Id }, product);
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

        // PUT /api/products/{id}
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateProduct(int id, [FromBody] UpdateProductDto dto)
        {
            try
            {
                var result = await _productService.UpdateProductAsync(id, dto);
                if (!result) return NotFound(new { Message = $"Không tìm thấy sản phẩm #{id}" });
                return Ok(new { Message = "Cập nhật sản phẩm thành công" });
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

        // DELETE /api/products/{id}
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var result = await _productService.DeleteProductAsync(id);
            if (!result) return NotFound(new { Message = $"Không tìm thấy sản phẩm #{id}" });
            return Ok(new { Message = "Đã vô hiệu hóa sản phẩm thành công" });
        }

        // PUT /api/products/{id}/activate
        [HttpPut("{id}/activate")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ActivateProduct(int id)
        {
            var result = await _productService.ActivateProductAsync(id);
            if (!result) return NotFound(new { Message = $"Không tìm thấy sản phẩm #{id}" });
            return Ok(new { Message = "Đã kích hoạt lại sản phẩm thành công" });
        }

        // GET /api/products/categories
        [HttpGet("categories/all")]
        public async Task<IActionResult> GetCategories()
        {
            var categories = await _productService.GetCategoriesAsync();
            return Ok(categories);
        }

        // GET /api/products/brands
        [HttpGet("brands/all")]
        public async Task<IActionResult> GetBrands()
        {
            var brands = await _productService.GetBrandsAsync();
            return Ok(brands);
        }

        // GET /api/products/recent-reviews
        [HttpGet("recent-reviews")]
        public async Task<IActionResult> GetRecentReviews([FromQuery] int count = 6)
        {
            var reviews = await _productService.GetRecentReviewsAsync(count);
            return Ok(reviews);
        }

        // GET /api/products/attributes - Get all product attributes
        [HttpGet("attributes")]
        public async Task<IActionResult> GetProductAttributes()
        {
            var attributes = await _productService.GetProductAttributesAsync();
            return Ok(attributes);
        }
    }
}
