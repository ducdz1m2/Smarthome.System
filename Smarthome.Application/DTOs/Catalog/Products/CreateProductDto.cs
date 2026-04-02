namespace Smarthome.Application.DTOs.Catalog;

public class CreateProductDto
{
    public string Name { get; set; } = string.Empty;
    public string SKU { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal BasePrice { get; set; }
    public int StockQuantity { get; set; }
    public int CategoryId { get; set; }
    public int BrandId { get; set; }
    public int WarrantyMonths { get; set; } = 12;
    public bool RequiresInstallation { get; set; } = false;
    public List<CreateProductAttributeValueDto> AttributeValues { get; set; } = new();
}
