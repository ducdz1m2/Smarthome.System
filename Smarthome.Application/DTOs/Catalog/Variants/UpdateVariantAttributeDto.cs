namespace Smarthome.Application.DTOs.Catalog.Variants;

public class UpdateVariantAttributeDto
{
    public string Name { get; set; } = string.Empty;
    public string? DisplayName { get; set; }
    public int SortOrder { get; set; }
}
