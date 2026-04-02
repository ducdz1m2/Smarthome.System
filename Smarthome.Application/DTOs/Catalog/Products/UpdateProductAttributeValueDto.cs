namespace Smarthome.Application.DTOs.Catalog;

public class UpdateProductAttributeValueDto
{
    public int? Id { get; set; }
    public int AttributeId { get; set; }
    public string Value { get; set; } = string.Empty;
}
