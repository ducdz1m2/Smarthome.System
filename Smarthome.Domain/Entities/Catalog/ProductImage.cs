using Smarthome.Domain.Entities.Common;

namespace Smarthome.Domain.Entities.Catalog
{
    public class ProductImage : BaseEntity
    {
        public string ImageUrl { get; set; } = string.Empty;

        // 2. Hình này có phải là hình đại diện chính (thumbnail) không?
        public bool IsDefault { get; set; } = false;

        // 3. Thứ tự hiển thị của hình ảnh (Hình 1, Hình 2...)
        public int SortOrder { get; set; }

        // 4. Mối quan hệ quay ngược lại bảng Product (Khóa ngoại)
        public int ProductId { get; set; }
        public virtual Product Product { get; set; } = null!;
    }
}
