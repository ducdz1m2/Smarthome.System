namespace Smarthome.Application.DTOs.Sales;

public class WarrantyDto
{
    public int Id { get; set; }
    public string WarrantyCode { get; set; } = string.Empty;
    
    // Thông tin sản phẩm
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string? ProductImageUrl { get; set; }
    public string ProductSku { get; set; } = string.Empty;
    
    // Thông tin đơn hàng
    public int OrderId { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    
    // Thông tin bảo hành
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public string Type { get; set; } = string.Empty; // Manufacturer, Extended
    public string Status { get; set; } = string.Empty; // Active, Expired, Claimed, Cancelled
    public string? Notes { get; set; }
    
    // Computed
    public bool IsExpired { get; set; }
    public int RemainingDays { get; set; }
}

public class WarrantyDetailDto : WarrantyDto
{
    public List<WarrantyClaimDto> Claims { get; set; } = new();
    public bool CanClaim { get; set; }
}

public class WarrantyClaimDto
{
    public int Id { get; set; }
    public string ClaimCode { get; set; } = string.Empty;
    public string IssueDescription { get; set; } = string.Empty;
    public string? IssueImages { get; set; }
    public string Status { get; set; } = string.Empty; // Pending, Approved, Rejected, InRepair, Completed
    public string? Resolution { get; set; }
    public string? RejectReason { get; set; }
    public decimal? RepairCost { get; set; }
    public DateTime? ResolvedDate { get; set; }
    public DateTime CreatedDate { get; set; }
}

public class CreateWarrantyClaimRequest
{
    public int WarrantyId { get; set; }
    public string IssueDescription { get; set; } = string.Empty;
    public List<string>? IssueImages { get; set; }
}

public class UpdateWarrantyClaimStatusRequest
{
    public string Status { get; set; } = string.Empty;
    public string? Resolution { get; set; }
    public string? RejectReason { get; set; }
    public decimal? RepairCost { get; set; }
}

public class WarrantyListItemDto
{
    public int Id { get; set; }
    public string WarrantyCode { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public string? ProductImageUrl { get; set; }
    public DateTime EndDate { get; set; }
    public string Status { get; set; } = string.Empty;
    public int RemainingDays { get; set; }
    public bool CanClaim { get; set; }
}
