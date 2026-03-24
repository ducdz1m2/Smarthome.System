using Smarthome.Domain.Entities.Catalog;

namespace Smarthome.Domain.Entities.Promotions
{
    public class ProductPromotion
    {
        // Bảng trung gian không nhất thiết cần BaseEntity nếu dùng Composite Key
        public int ProductId { get; set; }
        public virtual Product Product { get; set; } = null!;

        public int PromotionId { get; set; }
        public virtual Promotion Promotion { get; set; } = null!;
    }
}
