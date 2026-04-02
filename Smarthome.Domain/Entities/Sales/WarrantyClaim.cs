using Smarthome.Domain.Entities.Common;
using System.ComponentModel.DataAnnotations.Schema;

namespace Smarthome.Domain.Entities.Sales;

public enum ClaimStatus
{
    Pending = 1,      // Chờ xử lý
    Approved = 2,     // Đã duyệt
    Rejected = 3,     // Từ chối
    InRepair = 4,     // Đang sửa chữa
    Completed = 5,    // Hoàn thành
    Cancelled = 6     // Đã hủy
}

public class WarrantyClaim : BaseEntity
{
    public string ClaimCode { get; set; } = string.Empty;
    
    public int WarrantyId { get; set; }
    public virtual Warranty Warranty { get; set; } = null!;
    
    public string IssueDescription { get; set; } = string.Empty;
    public string? IssueImages { get; set; } // JSON array URLs
    
    public ClaimStatus Status { get; set; } = ClaimStatus.Pending;
    
    public string? Resolution { get; set; }
    public string? RejectReason { get; set; }
    
    [Column(TypeName = "decimal(18,2)")]
    public decimal? RepairCost { get; set; }
    
    public DateTime? ResolvedDate { get; set; }
    
    // Người xử lý (Admin/Staff)
    public int? HandledById { get; set; }
}
