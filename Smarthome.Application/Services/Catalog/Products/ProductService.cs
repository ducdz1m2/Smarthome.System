using Smarthome.Application.DTOs.Catalog;
using Smarthome.Domain.Specifications;

namespace Smarthome.Application.Services.Catalog;

public class ProductService : IProductService
{
    private readonly IProductQueryService _queryService;
    private readonly IProductCommandService _commandService;
    private readonly IProductImageService _imageService;

    public ProductService(
        IProductQueryService queryService,
        IProductCommandService commandService,
        IProductImageService imageService)
    {
        _queryService = queryService;
        _commandService = commandService;
        _imageService = imageService;
    }

    // Query methods - delegate to ProductQueryService
    public Task<PagedResult<ProductDto>> GetProductsAsync(ProductSpecParams @params)
        => _queryService.GetProductsAsync(@params);

    public Task<PagedResult<ProductDto>> GetAllProductsAdminAsync(ProductSpecParams @params)
        => _queryService.GetAllProductsAdminAsync(@params);

    public Task<ProductDetailDto?> GetProductByIdAsync(int id)
        => _queryService.GetProductByIdAsync(id);

    public Task<IEnumerable<CategoryDto>> GetCategoriesAsync()
        => _queryService.GetCategoriesAsync();

    public Task<IEnumerable<BrandDto>> GetBrandsAsync()
        => _queryService.GetBrandsAsync();

    public Task<IEnumerable<ProductDto>> GetProductsBySupplierAsync(int supplierId)
        => _queryService.GetProductsBySupplierAsync(supplierId);

    public Task<IEnumerable<RecentReviewDto>> GetRecentReviewsAsync(int count = 6)
        => _queryService.GetRecentReviewsAsync(count);

    public Task<IEnumerable<ProductDto>> GetRelatedProductsAsync(int productId, int categoryId, int count = 4)
        => _queryService.GetRelatedProductsAsync(productId, categoryId, count);

    public Task<IEnumerable<ProductAttributeDto>> GetProductAttributesAsync()
        => _queryService.GetProductAttributesAsync();

    // Command methods - delegate to ProductCommandService
    public Task<ProductDto> CreateProductAsync(CreateProductDto dto)
        => _commandService.CreateProductAsync(dto);

    public Task<bool> UpdateProductAsync(int id, UpdateProductDto dto)
        => _commandService.UpdateProductAsync(id, dto);

    public Task<bool> DeleteProductAsync(int id)
        => _commandService.DeleteProductAsync(id);

    public Task<bool> ActivateProductAsync(int id)
        => _commandService.ActivateProductAsync(id);

    public Task CreateSampleDataAsync()
        => _commandService.CreateSampleDataAsync();

    // Image methods - delegate to ProductImageService
    public Task<bool> AddProductImageAsync(int productId, string imageUrl)
        => _imageService.AddProductImageAsync(productId, imageUrl);
}
