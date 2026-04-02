namespace Smarthome.Application.DTOs.Catalog.Variants;

public class VariantAttributeDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? DisplayName { get; set; }
    public int SortOrder { get; set; }
    public List<VariantValueDto> Values { get; set; } = new();
}
