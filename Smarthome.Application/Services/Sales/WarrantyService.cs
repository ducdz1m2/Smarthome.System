using Microsoft.EntityFrameworkCore;
using Smarthome.Application.DTOs.Sales;
using Smarthome.Domain.Entities.Sales;
using Smarthome.Domain.Interfaces;
using Smarthome.Domain.Specifications;

namespace Smarthome.Application.Services.Sales;

public class WarrantyService : IWarrantyService
{
    private readonly IUnitOfWork _unitOfWork;

    public WarrantyService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IEnumerable<WarrantyListItemDto>> GetMyWarrantiesAsync(int userId)
    {
        var spec = new WarrantyByUserSpecification(userId);
        var warranties = await _unitOfWork.Repository<Warranty>().ListAsync(spec);
        return warranties.Select(MapToListItemDto);
    }

    public async Task<WarrantyDetailDto?> GetWarrantyDetailAsync(int warrantyId, int userId)
    {
        var spec = new WarrantyByIdSpecification(warrantyId, userId);
        var warranty = await _unitOfWork.Repository<Warranty>().GetEntityWithSpecAsync(spec);
        return warranty == null ? null : MapToDetailDto(warranty);
    }

    public async Task<WarrantyClaimDto> CreateClaimAsync(int userId, CreateWarrantyClaimRequest request)
    {
        // Verify warranty belongs to user and is active
        var warranty = (await _unitOfWork.Repository<Warranty>()
            .FindAsync(w => w.Id == request.WarrantyId && w.UserId == userId)).FirstOrDefault();

        if (warranty == null)
            throw new Exception("Không tìm thấy thông tin bảo hành.");

        if (warranty.Status == WarrantyStatus.Expired)
            throw new Exception("Bảo hành đã hết hạn.");

        if (warranty.Status == WarrantyStatus.Cancelled)
            throw new Exception("Bảo hành đã bị hủy.");

        if (DateTime.Now > warranty.EndDate)
        {
            warranty.Status = WarrantyStatus.Expired;
            await _unitOfWork.CompleteAsync();
            throw new Exception("Bảo hành đã hết hạn.");
        }

        // Check if there's any pending claim
        var existingPendingClaim = (await _unitOfWork.Repository<WarrantyClaim>()
            .FindAsync(c => c.WarrantyId == request.WarrantyId && c.Status == ClaimStatus.Pending)).FirstOrDefault();

        if (existingPendingClaim != null)
            throw new Exception("Bạn đã có yêu cầu bảo hành đang chờ xử lý cho sản phẩm này.");

        var claim = new WarrantyClaim
        {
            WarrantyId = request.WarrantyId,
            ClaimCode = $"YC{DateTime.Now:yyyyMMddHHmmss}{userId}",
            IssueDescription = request.IssueDescription,
            IssueImages = request.IssueImages != null ? string.Join(",", request.IssueImages) : null,
            Status = ClaimStatus.Pending,
            CreatedDate = DateTime.Now
        };

        await _unitOfWork.Repository<WarrantyClaim>().AddAsync(claim);

        // Update warranty status
        warranty.Status = WarrantyStatus.Claimed;
        _unitOfWork.Repository<Warranty>().Update(warranty);

        await _unitOfWork.CompleteAsync();

        return MapToClaimDto(claim);
    }

    public async Task<IEnumerable<WarrantyClaimDto>> GetMyClaimsAsync(int userId)
    {
        var spec = new WarrantyClaimByUserSpecification(userId);
        var claims = await _unitOfWork.Repository<WarrantyClaim>().ListAsync(spec);
        return claims.Select(MapToClaimDto);
    }

    public async Task<IEnumerable<WarrantyListItemDto>> GetAllWarrantiesAsync()
    {
        var warranties = await _unitOfWork.Repository<Warranty>().GetAllAsync(w => w.OrderItem.Product.Images);
        return warranties.Select(MapToListItemDto);
    }

    public async Task<WarrantyDetailDto?> GetWarrantyByIdAsync(int warrantyId)
    {
        var spec = new WarrantyByIdAdminSpecification(warrantyId);
        var warranty = await _unitOfWork.Repository<Warranty>().GetEntityWithSpecAsync(spec);
        return warranty == null ? null : MapToDetailDto(warranty);
    }

    public async Task<bool> UpdateClaimStatusAsync(int claimId, UpdateWarrantyClaimStatusRequest request, int handledById)
    {
        var claim = await _unitOfWork.Repository<WarrantyClaim>().GetByIdAsync(claimId);
        if (claim == null) return false;

        if (!Enum.TryParse<ClaimStatus>(request.Status, out var newStatus))
            throw new Exception("Trạng thái không hợp lệ.");

        claim.Status = newStatus;
        claim.Resolution = request.Resolution;
        claim.RejectReason = request.RejectReason;
        claim.RepairCost = request.RepairCost;
        claim.HandledById = handledById;

        if (newStatus == ClaimStatus.Completed || newStatus == ClaimStatus.Rejected || newStatus == ClaimStatus.Cancelled)
        {
            claim.ResolvedDate = DateTime.Now;
            
            // Reset warranty status back to Active if claim is completed/rejected
            var warranty = await _unitOfWork.Repository<Warranty>().GetByIdAsync(claim.WarrantyId);
            if (warranty != null && DateTime.Now <= warranty.EndDate)
            {
                warranty.Status = WarrantyStatus.Active;
                _unitOfWork.Repository<Warranty>().Update(warranty);
            }
        }

        _unitOfWork.Repository<WarrantyClaim>().Update(claim);
        await _unitOfWork.CompleteAsync();

        return true;
    }

    public async Task<IEnumerable<WarrantyClaimDto>> GetPendingClaimsAsync()
    {
        var spec = new PendingWarrantyClaimsSpecification();
        var claims = await _unitOfWork.Repository<WarrantyClaim>().ListAsync(spec);
        return claims.Select(MapToClaimDto);
    }

    public async Task<IEnumerable<WarrantyClaimDto>> GetAllClaimsAsync()
    {
        var claims = await _unitOfWork.Repository<WarrantyClaim>().GetAllAsync(c => c.Warranty.OrderItem.Product);
        return claims.Select(MapToClaimDto);
    }

    public async Task CreateWarrantyForOrderItemAsync(int orderItemId, int userId, int productId, DateTime orderDeliveredDate)
    {
        // Get product warranty months
        var product = await _unitOfWork.Repository<Domain.Entities.Catalog.Product>().GetByIdAsync(productId);
        if (product == null) return;

        var warrantyMonths = product.WarrantyMonths > 0 ? product.WarrantyMonths : 12;
        var endDate = orderDeliveredDate.AddMonths(warrantyMonths);

        var warranty = new Warranty
        {
            WarrantyCode = $"BH{DateTime.Now:yyyyMMddHHmmss}{orderItemId}",
            OrderItemId = orderItemId,
            UserId = userId,
            StartDate = orderDeliveredDate,
            EndDate = endDate,
            Type = WarrantyType.Manufacturer,
            Status = WarrantyStatus.Active,
            CreatedDate = DateTime.Now
        };

        await _unitOfWork.Repository<Warranty>().AddAsync(warranty);
        await _unitOfWork.CompleteAsync();
    }

    private static WarrantyListItemDto MapToListItemDto(Warranty w)
    {
        var productImage = w.OrderItem?.Product?.Images?.FirstOrDefault(i => i.IsDefault)?.ImageUrl
            ?? w.OrderItem?.Product?.Images?.FirstOrDefault()?.ImageUrl;

        var isExpired = DateTime.Now > w.EndDate;
        var remainingDays = isExpired ? 0 : (w.EndDate - DateTime.Now).Days;
        var status = isExpired ? "Expired" : w.Status.ToString();

        return new WarrantyListItemDto
        {
            Id = w.Id,
            WarrantyCode = w.WarrantyCode,
            ProductName = w.OrderItem?.Product?.Name ?? "Unknown",
            ProductImageUrl = productImage,
            EndDate = w.EndDate,
            Status = status,
            RemainingDays = remainingDays,
            CanClaim = status == "Active" && remainingDays > 0
        };
    }

    private static WarrantyDto MapToDto(Warranty w)
    {
        var productImage = w.OrderItem?.Product?.Images?.FirstOrDefault(i => i.IsDefault)?.ImageUrl
            ?? w.OrderItem?.Product?.Images?.FirstOrDefault()?.ImageUrl;

        var isExpired = DateTime.Now > w.EndDate;
        var remainingDays = isExpired ? 0 : (w.EndDate - DateTime.Now).Days;
        var status = isExpired ? "Expired" : w.Status.ToString();

        return new WarrantyDto
        {
            Id = w.Id,
            WarrantyCode = w.WarrantyCode,
            ProductId = w.OrderItem?.ProductId ?? 0,
            ProductName = w.OrderItem?.Product?.Name ?? "Unknown",
            ProductImageUrl = productImage,
            ProductSku = w.OrderItem?.Product?.SKU ?? "",
            OrderId = w.OrderItem?.OrderId ?? 0,
            OrderNumber = w.OrderItem?.Order?.OrderNumber ?? "",
            StartDate = w.StartDate,
            EndDate = w.EndDate,
            Type = w.Type.ToString(),
            Status = status,
            Notes = w.Notes,
            IsExpired = isExpired,
            RemainingDays = remainingDays
        };
    }

    private static WarrantyDetailDto MapToDetailDto(Warranty w)
    {
        var dto = MapToDto(w);
        return new WarrantyDetailDto
        {
            Id = dto.Id,
            WarrantyCode = dto.WarrantyCode,
            ProductId = dto.ProductId,
            ProductName = dto.ProductName,
            ProductImageUrl = dto.ProductImageUrl,
            ProductSku = dto.ProductSku,
            OrderId = dto.OrderId,
            OrderNumber = dto.OrderNumber,
            StartDate = dto.StartDate,
            EndDate = dto.EndDate,
            Type = dto.Type,
            Status = dto.Status,
            Notes = dto.Notes,
            IsExpired = dto.IsExpired,
            RemainingDays = dto.RemainingDays,
            Claims = w.Claims?.Select(MapToClaimDto).ToList() ?? new List<WarrantyClaimDto>(),
            CanClaim = dto.Status == "Active" && dto.RemainingDays > 0
        };
    }

    private static WarrantyClaimDto MapToClaimDto(WarrantyClaim c)
    {
        return new WarrantyClaimDto
        {
            Id = c.Id,
            ClaimCode = c.ClaimCode,
            IssueDescription = c.IssueDescription,
            IssueImages = c.IssueImages,
            Status = c.Status.ToString(),
            Resolution = c.Resolution,
            RejectReason = c.RejectReason,
            RepairCost = c.RepairCost,
            ResolvedDate = c.ResolvedDate,
            CreatedDate = c.CreatedDate
        };
    }
}
