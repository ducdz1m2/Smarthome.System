namespace Smarthome.Application.DTOs.Catalog.Variants;

public class UpdateProductVariantDto
{
    public string? VariantName { get; set; }
    public decimal Price { get; set; }
    public decimal? CompareAtPrice { get; set; }
    public int StockQuantity { get; set; }
    public bool IsActive { get; set; }
    public string? ImageUrl { get; set; }
    public int SortOrder { get; set; }
    public List<int> VariantValueIds { get; set; } = new();
}
