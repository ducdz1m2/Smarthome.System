namespace Smarthome.Application.DTOs.Catalog.Variants;

public class CreateVariantAttributeDto
{
    public string Name { get; set; } = string.Empty;
    public string? DisplayName { get; set; }
    public int SortOrder { get; set; }
}
