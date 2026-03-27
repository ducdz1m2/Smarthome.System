using Smarthome.Application.DTOs.Promotions;
using Smarthome.Domain.Entities.Promotions;
using Smarthome.Domain.Enums;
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

        private static CouponDto ToDto(Coupon c) => new()
        {
            Id = c.Id,
            Code = c.Code,
            DiscountType = c.DiscountType.ToString(),
            DiscountValue = c.DiscountValue,
            MinOrderAmount = c.MinOrderAmount,
            MaxDiscountAmount = c.MaxDiscountAmount,
            ExpiryDate = c.ExpiryDate,
            MaxUsage = c.MaxUsage,
            UsedCount = c.UsedCount,
            IsActive = c.IsActive,
            Description = c.Description,
            CreatedDate = c.CreatedDate
        };

        public async Task<IEnumerable<CouponDto>> GetAllAsync()
        {
            var coupons = await _unitOfWork.Repository<Coupon>().GetAllAsync();
            return coupons.Select(ToDto).OrderByDescending(c => c.CreatedDate);
        }

        public async Task<IEnumerable<CouponDto>> GetActiveAsync()
        {
            var now = DateTime.Now;
            var coupons = await _unitOfWork.Repository<Coupon>().FindAsync(c =>
                c.IsActive &&
                c.UsedCount < c.MaxUsage &&
                (!c.ExpiryDate.HasValue || c.ExpiryDate.Value >= now));
            return coupons.Select(ToDto).OrderByDescending(c => c.CreatedDate);
        }

        public async Task<CouponDto?> GetByIdAsync(int id)
        {
            var coupon = await _unitOfWork.Repository<Coupon>().GetByIdAsync(id);
            return coupon == null ? null : ToDto(coupon);
        }

        public async Task<CouponDto?> GetByCodeAsync(string code)
        {
            var coupons = await _unitOfWork.Repository<Coupon>().FindAsync(c => c.Code.ToLower() == code.ToLower());
            var coupon = coupons.FirstOrDefault();
            return coupon == null ? null : ToDto(coupon);
        }

        public async Task<CouponDto> CreateAsync(CreateCouponDto dto)
        {
            var existing = await GetByCodeAsync(dto.Code);
            if (existing != null)
                throw new InvalidOperationException($"Mã coupon '{dto.Code}' đã tồn tại");

            if (!Enum.TryParse<DiscountType>(dto.DiscountType, out var discountType))
                discountType = DiscountType.FixedAmount;

            var coupon = new Coupon
            {
                Code = dto.Code.ToUpper().Trim(),
                DiscountType = discountType,
                DiscountValue = dto.DiscountValue,
                MinOrderAmount = dto.MinOrderAmount,
                MaxDiscountAmount = dto.MaxDiscountAmount,
                ExpiryDate = dto.ExpiryDate,
                MaxUsage = dto.MaxUsage,
                UsedCount = 0,
                IsActive = dto.IsActive,
                Description = dto.Description,
                CreatedDate = DateTime.Now
            };

            await _unitOfWork.Repository<Coupon>().AddAsync(coupon);
            await _unitOfWork.CompleteAsync();
            return ToDto(coupon);
        }

        public async Task<bool> UpdateAsync(int id, UpdateCouponDto dto)
        {
            var coupon = await _unitOfWork.Repository<Coupon>().GetByIdAsync(id);
            if (coupon == null) return false;

            var existing = await _unitOfWork.Repository<Coupon>().FindAsync(c => c.Code.ToLower() == dto.Code.ToLower() && c.Id != id);
            if (existing.Any())
                throw new InvalidOperationException($"Mã coupon '{dto.Code}' đã tồn tại");

            if (!Enum.TryParse<DiscountType>(dto.DiscountType, out var discountType))
                discountType = DiscountType.FixedAmount;

            coupon.Code = dto.Code.ToUpper().Trim();
            coupon.DiscountType = discountType;
            coupon.DiscountValue = dto.DiscountValue;
            coupon.MinOrderAmount = dto.MinOrderAmount;
            coupon.MaxDiscountAmount = dto.MaxDiscountAmount;
            coupon.ExpiryDate = dto.ExpiryDate;
            coupon.MaxUsage = dto.MaxUsage;
            coupon.IsActive = dto.IsActive;
            coupon.Description = dto.Description;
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
                return new CouponValidationResultDto { IsValid = false, ErrorMessage = "Mã giảm giá không tồn tại" };
            if (!coupon.IsActive)
                return new CouponValidationResultDto { IsValid = false, ErrorMessage = "Mã giảm giá đã bị vô hiệu hóa" };
            if (coupon.UsedCount >= coupon.MaxUsage)
                return new CouponValidationResultDto { IsValid = false, ErrorMessage = "Mã giảm giá đã hết lượt sử dụng" };
            if (coupon.ExpiryDate.HasValue && coupon.ExpiryDate.Value < DateTime.Now)
                return new CouponValidationResultDto { IsValid = false, ErrorMessage = "Mã giảm giá đã hết hạn" };
            if (orderTotal < coupon.MinOrderAmount)
                return new CouponValidationResultDto { IsValid = false, ErrorMessage = $"Đơn hàng tối thiểu {coupon.MinOrderAmount:N0}₫ để dùng mã này" };

            decimal discountAmount = coupon.DiscountType == DiscountType.Percentage
                ? orderTotal * coupon.DiscountValue / 100
                : coupon.DiscountValue;

            if (coupon.MaxDiscountAmount.HasValue && discountAmount > coupon.MaxDiscountAmount.Value)
                discountAmount = coupon.MaxDiscountAmount.Value;

            return new CouponValidationResultDto
            {
                IsValid = true,
                DiscountAmount = discountAmount,
                Code = coupon.Code
            };
        }

        public async Task<bool> ApplyCouponAsync(string code)
        {
            var coupons = await _unitOfWork.Repository<Coupon>().FindAsync(c => c.Code.ToLower() == code.ToLower());
            var coupon = coupons.FirstOrDefault();
            if (coupon == null || !coupon.IsActive || coupon.UsedCount >= coupon.MaxUsage) return false;
            if (coupon.ExpiryDate.HasValue && coupon.ExpiryDate.Value < DateTime.Now) return false;

            coupon.UsedCount++;
            coupon.UpdatedDate = DateTime.Now;
            _unitOfWork.Repository<Coupon>().Update(coupon);
            await _unitOfWork.CompleteAsync();
            return true;
        }
    }
}
