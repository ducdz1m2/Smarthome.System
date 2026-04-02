using Smarthome.Application.DTOs.Inventory;

namespace Smarthome.Application.Services.Inventory
{
    public interface ISupplierService
    {
        Task<IEnumerable<SupplierDto>> GetSuppliersAsync();
        Task<SupplierDto?> GetSupplierByIdAsync(int id);
        Task<SupplierDto> CreateSupplierAsync(CreateSupplierDto dto);
        Task<bool> UpdateSupplierAsync(int id, UpdateSupplierDto dto);
        Task<bool> DeleteSupplierAsync(int id, string? reason = null);
        Task<bool> ActivateSupplierAsync(int id);
    }
}