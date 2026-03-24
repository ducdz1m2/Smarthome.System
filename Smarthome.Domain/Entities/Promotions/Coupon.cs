using Smarthome.Domain.Entities.Common;

namespace Smarthome.Domain.Entities.Promotions
{
    public class Coupon : BaseEntity
    {
        public string Code { get; set; } = string.Empty; // VD: GIAM20K, TANTHU
        public decimal DiscountValue { get; set; } // Số tiền giảm thẳng
        public int MaxUsage { get; set; } // Số lần dùng tối đa
        public int UsedCount { get; set; } // Đã dùng bao nhiêu lần
        public bool IsActive { get; set; } = true;
    }
}
