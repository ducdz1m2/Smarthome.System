using Smarthome.Application.DTOs.Promotions;

namespace Smarthome.Application.Services.Promotions
{
    public interface IBannerService
    {
        Task<IEnumerable<BannerDto>> GetAllAsync();
        Task<IEnumerable<BannerDto>> GetActiveAsync();
        Task<BannerDto?> GetByIdAsync(int id);
        Task<BannerDto> CreateAsync(CreateBannerDto dto);
        Task<bool> UpdateAsync(int id, UpdateBannerDto dto);
        Task<bool> DeleteAsync(int id);
    }
}
