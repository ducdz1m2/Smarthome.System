using Smarthome.Application.DTOs.Promotions;

namespace Smarthome.Application.Services.Promotions
{
    public interface IPromotionService
    {
        Task<IEnumerable<PromotionDto>> GetAllAsync();
        Task<IEnumerable<PromotionDto>> GetActiveAsync();
        Task<PromotionDto?> GetByIdAsync(int id);
        Task<PromotionDto> CreateAsync(CreatePromotionDto dto);
        Task<bool> UpdateAsync(int id, UpdatePromotionDto dto);
        Task<bool> DeleteAsync(int id);
    }
}
