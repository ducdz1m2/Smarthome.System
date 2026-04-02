using Smarthome.Application.DTOs.Sales;

namespace Smarthome.Application.Services.Sales;

public interface IWarrantyService
{
    // User methods
    Task<IEnumerable<WarrantyListItemDto>> GetMyWarrantiesAsync(int userId);
    Task<WarrantyDetailDto?> GetWarrantyDetailAsync(int warrantyId, int userId);
    Task<WarrantyClaimDto> CreateClaimAsync(int userId, CreateWarrantyClaimRequest request);
    Task<IEnumerable<WarrantyClaimDto>> GetMyClaimsAsync(int userId);
    
    // Admin methods
    Task<IEnumerable<WarrantyListItemDto>> GetAllWarrantiesAsync();
    Task<WarrantyDetailDto?> GetWarrantyByIdAsync(int warrantyId);
    Task<bool> UpdateClaimStatusAsync(int claimId, UpdateWarrantyClaimStatusRequest request, int handledById);
    Task<IEnumerable<WarrantyClaimDto>> GetPendingClaimsAsync();
    Task<IEnumerable<WarrantyClaimDto>> GetAllClaimsAsync();
    
    // Internal: Auto-create warranty when order delivered
    Task CreateWarrantyForOrderItemAsync(int orderItemId, int userId, int productId, DateTime orderDeliveredDate);
}
