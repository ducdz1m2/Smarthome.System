namespace Smarthome.Application.DTOs.Inventory
{
    public class InventoryLogDto
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string ProductSku { get; set; } = string.Empty;
        public int ChangeQuantity { get; set; }
        public string Reason { get; set; } = string.Empty;
        public string? Note { get; set; }
        public DateTime CreatedDate { get; set; }
    }

    public class StockEntryDto
    {
        public int Id { get; set; }
        public DateTime EntryDate { get; set; }
        public string Note { get; set; } = string.Empty;
        public int SupplierId { get; set; }
        public string SupplierName { get; set; } = string.Empty;
        public List<StockEntryDetailDto> Details { get; set; } = new();
    }

    public class StockEntryDetailDto
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal UnitCost { get; set; }
    }

    public class CreateStockEntryDto
    {
        public int SupplierId { get; set; }
        public string Note { get; set; } = string.Empty;
        public List<CreateStockEntryDetailDto> Details { get; set; } = new();
    }

    public class CreateStockEntryDetailDto
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitCost { get; set; }
    }

    public class InventoryAdjustDto
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; } // + for increase, - for decrease
        public string? Note { get; set; }
    }

    public class LowStockProductDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string SKU { get; set; } = string.Empty;
        public int StockQuantity { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
    }

    public class SupplierDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? Address { get; set; }
    }

    public class CreateSupplierDto
    {
        public string Name { get; set; } = string.Empty;
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? Address { get; set; }
    }

    public class DamagedInventoryDto
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public string? Note { get; set; }
        public string? ReportedBy { get; set; }
    }

    public class InventoryDashboardDto
    {
        public int TotalProducts { get; set; }
        public int TotalStockQuantity { get; set; }
        public int LowStockCount { get; set; }
        public int OutOfStockCount { get; set; }
        public decimal TotalInventoryValue { get; set; }
        public List<InventoryMovementDto> RecentMovements { get; set; } = new();
        public List<LowStockProductDto> LowStockProducts { get; set; } = new();
    }

    public class InventoryMovementDto
    {
        public DateTime Date { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string Reason { get; set; } = string.Empty;
        public int ChangeQuantity { get; set; }
        public string Note { get; set; } = string.Empty;
    }
}
