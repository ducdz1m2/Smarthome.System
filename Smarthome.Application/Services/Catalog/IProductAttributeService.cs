using Smarthome.Application.DTOs.Catalog;

namespace Smarthome.Application.Services.Catalog
{
    public interface IProductAttributeService
    {
        Task<IEnumerable<ProductAttributeDto>> GetAllAsync();
        Task<ProductAttributeDto?> GetByIdAsync(int id);
        Task<ProductAttributeDto> CreateAsync(CreateProductAttributeDto dto);
        Task<bool> UpdateAsync(int id, UpdateProductAttributeDto dto);
        Task<bool> DeleteAsync(int id);
    }
}
