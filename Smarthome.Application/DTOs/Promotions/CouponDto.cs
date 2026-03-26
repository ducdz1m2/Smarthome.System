namespace Smarthome.Application.DTOs.Promotions
{
    public class CouponDto
    {
        public int Id { get; set; }
        public string Code { get; set; } = string.Empty;
        public decimal DiscountValue { get; set; }
        public int MaxUsage { get; set; }
        public int UsedCount { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }
    }

    public class CreateCouponDto
    {
        public string Code { get; set; } = string.Empty;
        public decimal DiscountValue { get; set; }
        public int MaxUsage { get; set; }
        public bool IsActive { get; set; } = true;
    }

    public class UpdateCouponDto
    {
        public string Code { get; set; } = string.Empty;
        public decimal DiscountValue { get; set; }
        public int MaxUsage { get; set; }
        public bool IsActive { get; set; }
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
        public decimal DiscountValue { get; set; }
        public string? Code { get; set; }
    }
}
