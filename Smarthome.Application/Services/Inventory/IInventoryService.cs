using Smarthome.Application.DTOs.Inventory;

namespace Smarthome.Application.Services.Inventory
{
    public interface IInventoryService
    {
        // Inventory Logs
        Task<IEnumerable<InventoryLogDto>> GetInventoryLogsAsync(int? productId = null);
        
        // Stock Entries
        Task<IEnumerable<StockEntryDto>> GetStockEntriesAsync();
        Task<StockEntryDto> CreateStockEntryAsync(CreateStockEntryDto dto);
        
        // Inventory Adjustment
        Task<bool> AdjustInventoryAsync(InventoryAdjustDto dto);
        
        // Low Stock
        Task<IEnumerable<LowStockProductDto>> GetLowStockProductsAsync(int threshold = 10);
        
        // Suppliers
        Task<IEnumerable<SupplierDto>> GetSuppliersAsync();
        Task<SupplierDto> CreateSupplierAsync(CreateSupplierDto dto);

        // Damaged Inventory
        Task<bool> ReportDamagedInventoryAsync(DamagedInventoryDto dto);

        // Dashboard Statistics
        Task<InventoryDashboardDto> GetDashboardStatisticsAsync(int lowStockThreshold = 10);
    }
}
