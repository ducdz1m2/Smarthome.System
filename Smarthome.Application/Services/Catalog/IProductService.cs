using Smarthome.Application.DTOs.Catalog;
using Smarthome.Domain.Specifications;

namespace Smarthome.Application.Services.Catalog
{
    public interface IProductService
    {
        Task<IEnumerable<ProductDto>> GetProductsAsync(ProductSpecParams @params);
        Task<bool> AddProductImageAsync(int productId, string imageUrl);
    }
}
