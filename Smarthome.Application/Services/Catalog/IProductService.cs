using Smarthome.Application.DTOs.Catalog;
using Smarthome.Domain.Specifications;

namespace Smarthome.Application.Services.Catalog
{
    public interface IProductService
    {
        Task<PagedResult<ProductDto>> GetProductsAsync(ProductSpecParams @params);
        Task<ProductDetailDto?> GetProductByIdAsync(int id);
        Task<IEnumerable<CategoryDto>> GetCategoriesAsync();
        Task<IEnumerable<BrandDto>> GetBrandsAsync();
        Task<bool> AddProductImageAsync(int productId, string imageUrl);
        Task<IEnumerable<ProductDto>> GetProductsBySupplierAsync(int supplierId);

        // Admin CRUD
        Task<ProductDto> CreateProductAsync(CreateProductDto dto);
        Task<bool> UpdateProductAsync(int id, UpdateProductDto dto);
        Task<bool> DeleteProductAsync(int id);
        Task CreateSampleDataAsync();
    }
}
