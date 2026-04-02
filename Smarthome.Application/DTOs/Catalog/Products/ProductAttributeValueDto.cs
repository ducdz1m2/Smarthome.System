namespace Smarthome.Application.DTOs.Catalog;

public class ProductAttributeValueDto
{
    public int Id { get; set; }
    public string AttributeName { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
}
