namespace Smarthome.Application.DTOs.Catalog;

public class ActivePromotionInfo
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal DiscountPercent { get; set; }
    public DateTime EndDate { get; set; }
}
