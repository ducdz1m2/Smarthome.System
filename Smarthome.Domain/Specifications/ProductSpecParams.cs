namespace Smarthome.Domain.Specifications
{
    public class ProductSpecParams
    {
        public string? Search { get; set; }
        public int? CategoryId { get; set; }
        public int? BrandId { get; set; }
        public string? Sort { get; set; } // Ví dụ: "priceAsc", "priceDesc"
    }
}