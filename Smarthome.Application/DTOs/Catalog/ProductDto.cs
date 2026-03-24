namespace Smarthome.Application.DTOs.Catalog
{
    public class ProductDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string SKU { get; set; } = string.Empty;
        public decimal BasePrice { get; set; }
        public int StockQuantity { get; set; }

        // Thay vì trả nguyên cái Object Category phức tạp, ta chỉ cần trả về Tên Danh Mục cho Frontend hiện lên web là đủ
        public string CategoryName { get; set; } = string.Empty;
        public string BrandName { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
    }
}