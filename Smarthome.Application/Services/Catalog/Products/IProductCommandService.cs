using Smarthome.Application.DTOs.Catalog;

namespace Smarthome.Application.Services.Catalog;

public interface IProductCommandService
{
    Task<ProductDto> CreateProductAsync(CreateProductDto dto);
    Task<bool> UpdateProductAsync(int id, UpdateProductDto dto);
    Task<bool> DeleteProductAsync(int id);
    Task<bool> ActivateProductAsync(int id);
    Task CreateSampleDataAsync();
}
