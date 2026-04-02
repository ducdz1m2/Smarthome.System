using Microsoft.AspNetCore.Mvc;
using Smarthome.Application.Services.Catalog;

namespace Smarthome.API.Controllers.Catalog
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController(IProductService productService) : ControllerBase
    {
        private readonly IProductService _productService = productService;

        // GET /api/categories
        [HttpGet]
        public async Task<IActionResult> GetCategories()
        {
            var categories = await _productService.GetCategoriesAsync();
            return Ok(categories);
        }
    }
}
