using Smarthome.Domain.Entities.Common;
using Smarthome.Domain.Entities.Identity;
using Smarthome.Domain.Entities.Sales;

namespace Smarthome.Domain.Entities.Catalog
{
    public class ProductComment : BaseEntity
    {
        public string Content { get; set; } = string.Empty;
        public int Rating { get; set; }

        public int ProductId { get; set; }
        public virtual Product Product { get; set; } = null!;

        public int UserId { get; set; }
        public virtual AppUser User { get; set; } = null!;

        // Liên kết với OrderItem để đảm bảo mỗi sản phẩm trong đơn chỉ review 1 lần
        public int? OrderItemId { get; set; }
        public virtual OrderItem? OrderItem { get; set; }

        // Phản hồi từ admin
        public string? Reply { get; set; }
        public DateTime? ReplyDate { get; set; }
        public int? ReplyByUserId { get; set; }
    }
}
