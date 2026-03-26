using Smarthome.Application.DTOs.Promotions;

namespace Smarthome.Application.Services.Promotions
{
    public interface ICouponService
    {
        Task<IEnumerable<CouponDto>> GetAllAsync();
        Task<IEnumerable<CouponDto>> GetActiveAsync();
        Task<CouponDto?> GetByIdAsync(int id);
        Task<CouponDto?> GetByCodeAsync(string code);
        Task<CouponDto> CreateAsync(CreateCouponDto dto);
        Task<bool> UpdateAsync(int id, UpdateCouponDto dto);
        Task<bool> DeleteAsync(int id);
        Task<CouponValidationResultDto> ValidateCouponAsync(string code, decimal orderTotal);
        Task<bool> ApplyCouponAsync(string code);
    }
}
