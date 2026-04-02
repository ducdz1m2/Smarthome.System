using Smarthome.Application.DTOs.Catalog;
using Smarthome.Domain.Specifications;

namespace Smarthome.Application.Services.Catalog;

public interface IProductQueryService
{
    Task<PagedResult<ProductDto>> GetProductsAsync(ProductSpecParams @params);
    Task<PagedResult<ProductDto>> GetAllProductsAdminAsync(ProductSpecParams @params);
    Task<ProductDetailDto?> GetProductByIdAsync(int id);
    Task<IEnumerable<CategoryDto>> GetCategoriesAsync();
    Task<IEnumerable<BrandDto>> GetBrandsAsync();
    Task<IEnumerable<ProductDto>> GetProductsBySupplierAsync(int supplierId);
    Task<IEnumerable<RecentReviewDto>> GetRecentReviewsAsync(int count = 6);
    Task<IEnumerable<ProductDto>> GetRelatedProductsAsync(int productId, int categoryId, int count = 4);
    Task<IEnumerable<ProductAttributeDto>> GetProductAttributesAsync();
}
