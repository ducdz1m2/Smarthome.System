using Smarthome.Domain.Entities.Common;
using Smarthome.Domain.Enums;

namespace Smarthome.Domain.Entities.Promotions
{
    public class Coupon : BaseEntity
    {
        public string Code { get; set; } = string.Empty;
        public DiscountType DiscountType { get; set; } = DiscountType.FixedAmount; // Giảm cố định hoặc %
        public decimal DiscountValue { get; set; }   // Số tiền hoặc % tùy DiscountType
        public decimal MinOrderAmount { get; set; } = 0; // Đơn tối thiểu để áp dụng
        public decimal? MaxDiscountAmount { get; set; } // Giới hạn giảm tối đa (dùng khi giảm %)
        public DateTime? ExpiryDate { get; set; }    // Ngày hết hạn (null = không hết hạn)
        public int MaxUsage { get; set; }
        public int UsedCount { get; set; }
        public bool IsActive { get; set; } = true;
        public string? Description { get; set; }
    }
}
