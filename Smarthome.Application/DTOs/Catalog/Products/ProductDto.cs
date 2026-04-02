namespace Smarthome.Application.DTOs.Catalog;

public class ProductDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string SKU { get; set; } = string.Empty;
    public decimal BasePrice { get; set; }
    public int StockQuantity { get; set; }
    public int FrozenStockQuantity { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public string BrandName { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;
    public int? SupplierId { get; set; }
    public string SupplierName { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;

    public decimal? DiscountPercent { get; set; }
    public decimal? DiscountedPrice { get; set; }
    public string? PromotionName { get; set; }
    public List<ActivePromotionInfo> ActivePromotions { get; set; } = new();
}
