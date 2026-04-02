using Smarthome.Domain.Entities.Common;
using System.ComponentModel.DataAnnotations.Schema;

namespace Smarthome.Domain.Entities.Sales;

public enum WarrantyType
{
    Manufacturer = 1,  // Bảo hành nhà sản xuất (mặc định)
    Extended = 2       // Bảo hành mở rộng (mua thêm)
}

public enum WarrantyStatus
{
    Active = 1,        // Đang hiệu lực
    Expired = 2,       // Hết hạn
    Claimed = 3,       // Đang có yêu cầu bảo hành
    Cancelled = 4      // Đã hủy
}

public class Warranty : BaseEntity
{
    public string WarrantyCode { get; set; } = string.Empty;
    
    public int OrderItemId { get; set; }
    public virtual OrderItem OrderItem { get; set; } = null!;
    
    public int UserId { get; set; }
    
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    
    public WarrantyType Type { get; set; } = WarrantyType.Manufacturer;
    public WarrantyStatus Status { get; set; } = WarrantyStatus.Active;
    
    public string? Notes { get; set; }
    
    public virtual ICollection<WarrantyClaim> Claims { get; set; } = new List<WarrantyClaim>();
    
    [NotMapped]
    public bool IsExpired => DateTime.Now > EndDate;
    
    [NotMapped]
    public int RemainingDays => IsExpired ? 0 : (EndDate - DateTime.Now).Days;
}
