namespace Smarthome.Application.DTOs.Catalog.Variants;

public class VariantValueDto
{
    public int Id { get; set; }
    public string Value { get; set; } = string.Empty;
    public string? DisplayValue { get; set; }
    public int SortOrder { get; set; }
    public int VariantAttributeId { get; set; }
    public string? AttributeName { get; set; }
}
