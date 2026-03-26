using Smarthome.Application.DTOs.Promotions;
using Smarthome.Domain.Entities.Promotions;
using Smarthome.Domain.Interfaces;

namespace Smarthome.Application.Services.Promotions
{
    public class CouponService : ICouponService
    {
        private readonly IUnitOfWork _unitOfWork;

        public CouponService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<CouponDto>> GetAllAsync()
        {
            var coupons = await _unitOfWork.Repository<Coupon>().GetAllAsync();
            return coupons.Select(c => new CouponDto
            {
                Id = c.Id,
                Code = c.Code,
                DiscountValue = c.DiscountValue,
                MaxUsage = c.MaxUsage,
                UsedCount = c.UsedCount,
                IsActive = c.IsActive,
                CreatedDate = c.CreatedDate
            }).OrderByDescending(c => c.CreatedDate);
        }

        public async Task<IEnumerable<CouponDto>> GetActiveAsync()
        {
            var coupons = await _unitOfWork.Repository<Coupon>().FindAsync(c => c.IsActive && c.UsedCount < c.MaxUsage);
            return coupons.Select(c => new CouponDto
            {
                Id = c.Id,
                Code = c.Code,
                DiscountValue = c.DiscountValue,
                MaxUsage = c.MaxUsage,
                UsedCount = c.UsedCount,
                IsActive = c.IsActive,
                CreatedDate = c.CreatedDate
            }).OrderByDescending(c => c.CreatedDate);
        }

        public async Task<CouponDto?> GetByIdAsync(int id)
        {
            var coupon = await _unitOfWork.Repository<Coupon>().GetByIdAsync(id);
            if (coupon == null) return null;

            return new CouponDto
            {
                Id = coupon.Id,
                Code = coupon.Code,
                DiscountValue = coupon.DiscountValue,
                MaxUsage = coupon.MaxUsage,
                UsedCount = coupon.UsedCount,
                IsActive = coupon.IsActive,
                CreatedDate = coupon.CreatedDate
            };
        }

        public async Task<CouponDto?> GetByCodeAsync(string code)
        {
            var coupons = await _unitOfWork.Repository<Coupon>().FindAsync(c => c.Code.ToLower() == code.ToLower());
            var coupon = coupons.FirstOrDefault();
            if (coupon == null) return null;

            return new CouponDto
            {
                Id = coupon.Id,
                Code = coupon.Code,
                DiscountValue = coupon.DiscountValue,
                MaxUsage = coupon.MaxUsage,
                UsedCount = coupon.UsedCount,
                IsActive = coupon.IsActive,
                CreatedDate = coupon.CreatedDate
            };
        }

        public async Task<CouponDto> CreateAsync(CreateCouponDto dto)
        {
            // Check if code already exists
            var existing = await GetByCodeAsync(dto.Code);
            if (existing != null)
                throw new InvalidOperationException($"Coupon code '{dto.Code}' already exists");

            var coupon = new Coupon
            {
                Code = dto.Code.ToUpper(),
                DiscountValue = dto.DiscountValue,
                MaxUsage = dto.MaxUsage,
                UsedCount = 0,
                IsActive = dto.IsActive,
                CreatedDate = DateTime.Now
            };

            await _unitOfWork.Repository<Coupon>().AddAsync(coupon);
            await _unitOfWork.CompleteAsync();

            return new CouponDto
            {
                Id = coupon.Id,
                Code = coupon.Code,
                DiscountValue = coupon.DiscountValue,
                MaxUsage = coupon.MaxUsage,
                UsedCount = coupon.UsedCount,
                IsActive = coupon.IsActive,
                CreatedDate = coupon.CreatedDate
            };
        }

        public async Task<bool> UpdateAsync(int id, UpdateCouponDto dto)
        {
            var coupon = await _unitOfWork.Repository<Coupon>().GetByIdAsync(id);
            if (coupon == null) return false;

            // Check if new code conflicts with another coupon
            var existing = await _unitOfWork.Repository<Coupon>().FindAsync(c => c.Code.ToLower() == dto.Code.ToLower() && c.Id != id);
            if (existing.Any())
                throw new InvalidOperationException($"Coupon code '{dto.Code}' already exists");

            coupon.Code = dto.Code.ToUpper();
            coupon.DiscountValue = dto.DiscountValue;
            coupon.MaxUsage = dto.MaxUsage;
            coupon.IsActive = dto.IsActive;
            coupon.UpdatedDate = DateTime.Now;

            _unitOfWork.Repository<Coupon>().Update(coupon);
            await _unitOfWork.CompleteAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var coupon = await _unitOfWork.Repository<Coupon>().GetByIdAsync(id);
            if (coupon == null) return false;

            _unitOfWork.Repository<Coupon>().Delete(coupon);
            await _unitOfWork.CompleteAsync();
            return true;
        }

        public async Task<CouponValidationResultDto> ValidateCouponAsync(string code, decimal orderTotal)
        {
            var coupons = await _unitOfWork.Repository<Coupon>().FindAsync(c => c.Code.ToLower() == code.ToLower());
            var coupon = coupons.FirstOrDefault();

            if (coupon == null)
            {
                return new CouponValidationResultDto
                {
                    IsValid = false,
                    ErrorMessage = "Mã giảm giá không tồn tại"
                };
            }

            if (!coupon.IsActive)
            {
                return new CouponValidationResultDto
                {
                    IsValid = false,
                    ErrorMessage = "Mã giảm giá đã bị vô hiệu hóa"
                };
            }

            if (coupon.UsedCount >= coupon.MaxUsage)
            {
                return new CouponValidationResultDto
                {
                    IsValid = false,
                    ErrorMessage = "Mã giảm giá đã hết lượt sử dụng"
                };
            }

            if (orderTotal <= 0)
            {
                return new CouponValidationResultDto
                {
                    IsValid = false,
                    ErrorMessage = "Đơn hàng không hợp lệ"
                };
            }

            return new CouponValidationResultDto
            {
                IsValid = true,
                DiscountValue = coupon.DiscountValue,
                Code = coupon.Code
            };
        }

        public async Task<bool> ApplyCouponAsync(string code)
        {
            var coupons = await _unitOfWork.Repository<Coupon>().FindAsync(c => c.Code.ToLower() == code.ToLower());
            var coupon = coupons.FirstOrDefault();
            if (coupon == null) return false;

            if (!coupon.IsActive || coupon.UsedCount >= coupon.MaxUsage)
                return false;

            coupon.UsedCount++;
            coupon.UpdatedDate = DateTime.Now;

            _unitOfWork.Repository<Coupon>().Update(coupon);
            await _unitOfWork.CompleteAsync();
            return true;
        }
    }
}
