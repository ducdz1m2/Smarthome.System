namespace Smarthome.Application.DTOs.Catalog;

public class CreateProductAttributeValueDto
{
    public int AttributeId { get; set; }
    public string Value { get; set; } = string.Empty;
}
