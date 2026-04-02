namespace Smarthome.Application.DTOs.Catalog.Variants;

public class UpdateVariantValueDto
{
    public string Value { get; set; } = string.Empty;
    public string? DisplayValue { get; set; }
    public int SortOrder { get; set; }
}
