namespace Smarthome.Application.DTOs.Catalog
{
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
        public List<ProductImageDto> Images { get; set; } = new();
        public List<ProductAttributeValueDto> AttributeValues { get; set; } = new();
        public List<ProductCommentDto> Comments { get; set; } = new();

        // Promotion
        public decimal? DiscountPercent { get; set; }
        public decimal? DiscountedPrice { get; set; }
        public string? PromotionName { get; set; }
    }

    public class ProductImageDto
    {
        public int Id { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        public bool IsDefault { get; set; }
        public int SortOrder { get; set; }
    }

    public class ProductAttributeValueDto
    {
        public int Id { get; set; }
        public string AttributeName { get; set; } = string.Empty;
        public string Value { get; set; } = string.Empty;
    }

    public class ProductCommentDto
    {
        public int Id { get; set; }
        public string Content { get; set; } = string.Empty;
        public int Rating { get; set; }
        public int UserId { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
