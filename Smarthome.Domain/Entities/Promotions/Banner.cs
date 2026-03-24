using Smarthome.Domain.Entities.Common;

namespace Smarthome.Domain.Entities.Promotions
{
    public class Banner : BaseEntity
    {
        public string Title { get; set; } = string.Empty; // Tiêu đề banner (VD: Siêu sale Zigbee)

        public string? Description { get; set; } // Mô tả ngắn gọn

        public string ImageUrl { get; set; } = string.Empty; // Đường dẫn ảnh banner

        public string? LinkUrl { get; set; } // Click vào banner thì nhảy đi đâu (Link đến Product hoặc Category)

        public int SortOrder { get; set; } // Thứ tự hiển thị (0, 1, 2...)

        public bool IsActive { get; set; } = true; // Ẩn/Hiện banner
    }
}
