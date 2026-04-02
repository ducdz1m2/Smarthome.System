namespace Smarthome.Application.DTOs.Catalog.Variants;

public class ProductVariantDto
{
    public int Id { get; set; }
    public string SKU { get; set; } = string.Empty;
    public string? VariantName { get; set; }
    public decimal Price { get; set; }
    public decimal? CompareAtPrice { get; set; }
    public int StockQuantity { get; set; }
    public bool IsActive { get; set; }
    public string? ImageUrl { get; set; }
    public int SortOrder { get; set; }
    public int ProductId { get; set; }
    public List<VariantValueDto> SelectedValues { get; set; } = new();
}
