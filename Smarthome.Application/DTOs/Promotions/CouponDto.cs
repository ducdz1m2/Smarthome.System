namespace Smarthome.Application.DTOs.Promotions
{
    public class CouponDto
    {
        public int Id { get; set; }
        public string Code { get; set; } = string.Empty;
        public string DiscountType { get; set; } = string.Empty; // "FixedAmount" | "Percentage"
        public decimal DiscountValue { get; set; }
        public decimal MinOrderAmount { get; set; }
        public decimal? MaxDiscountAmount { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public int MaxUsage { get; set; }
        public int UsedCount { get; set; }
        public bool IsActive { get; set; }
        public string? Description { get; set; }
        public DateTime CreatedDate { get; set; }
        public bool IsExpired => ExpiryDate.HasValue && ExpiryDate.Value < DateTime.Now;
        public bool IsExhausted => UsedCount >= MaxUsage;
    }

    public class CreateCouponDto
    {
        public string Code { get; set; } = string.Empty;
        public string DiscountType { get; set; } = "FixedAmount";
        public decimal DiscountValue { get; set; }
        public decimal MinOrderAmount { get; set; } = 0;
        public decimal? MaxDiscountAmount { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public int MaxUsage { get; set; } = 100;
        public bool IsActive { get; set; } = true;
        public string? Description { get; set; }
    }

    public class UpdateCouponDto
    {
        public string Code { get; set; } = string.Empty;
        public string DiscountType { get; set; } = "FixedAmount";
        public decimal DiscountValue { get; set; }
        public decimal MinOrderAmount { get; set; } = 0;
        public decimal? MaxDiscountAmount { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public int MaxUsage { get; set; }
        public bool IsActive { get; set; }
        public string? Description { get; set; }
    }

    public class ApplyCouponDto
    {
        public string Code { get; set; } = string.Empty;
        public decimal OrderTotal { get; set; }
    }

    public class CouponValidationResultDto
    {
        public bool IsValid { get; set; }
        public string? ErrorMessage { get; set; }
        public decimal DiscountAmount { get; set; }
        public string? Code { get; set; }
    }
}
