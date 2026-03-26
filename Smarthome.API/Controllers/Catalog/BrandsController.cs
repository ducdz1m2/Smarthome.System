using Microsoft.AspNetCore.Mvc;
using Smarthome.Application.Services.Catalog;

namespace Smarthome.API.Controllers.Catalog
{
    [Route("api/[controller]")]
    [ApiController]
    public class BrandsController : ControllerBase
    {
        private readonly IProductService _productService;

        public BrandsController(IProductService productService)
        {
            _productService = productService;
        }

        // GET /api/brands
        [HttpGet]
        public async Task<IActionResult> GetBrands()
        {
            var brands = await _productService.GetBrandsAsync();
            return Ok(brands);
        }
    }
}
