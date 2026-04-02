using Smarthome.Application.DTOs.Catalog.Variants;

namespace Smarthome.Application.DTOs.Catalog;

public class ProductDetailDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string SKU { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal BasePrice { get; set; }
    public int StockQuantity { get; set; }
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public int BrandId { get; set; }
    public string BrandName { get; set; } = string.Empty;
    public int WarrantyMonths { get; set; } = 12;
    public bool RequiresInstallation { get; set; } = false;
    public bool HasVariants { get; set; } = false;
    public List<ProductImageDto> Images { get; set; } = new();
    public List<ProductAttributeValueDto> AttributeValues { get; set; } = new();
    public List<ProductCommentDto> Comments { get; set; } = new();
    
    // Variants
    public List<ProductVariantSummaryDto> Variants { get; set; } = new();

    public double? AverageRating { get; set; }
    public int TotalReviews { get; set; }
    public Dictionary<int, int> RatingDistribution { get; set; } = new();

    public decimal? DiscountPercent { get; set; }
    public decimal? DiscountedPrice { get; set; }
    public string? PromotionName { get; set; }
}
