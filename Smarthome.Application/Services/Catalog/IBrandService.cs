using Smarthome.Application.DTOs.Catalog;

namespace Smarthome.Application.Services.Catalog
{
    public interface IBrandService
    {
        Task<IEnumerable<BrandDto>> GetBrandsAsync();
        Task<BrandDto?> GetBrandByIdAsync(int id);
        Task<BrandDto> CreateBrandAsync(CreateBrandDto dto);
        Task<bool> UpdateBrandAsync(int id, UpdateBrandDto dto);
        Task<bool> DeleteBrandAsync(int id);
        Task<bool> ActivateBrandAsync(int id);
    }
}