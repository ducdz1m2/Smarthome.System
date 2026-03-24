using Smarthome.Domain.Entities.Common;

namespace Smarthome.Domain.Entities.Promotions
{
    public class Promotion : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public decimal DiscountPercent { get; set; } // Giảm theo % (VD: 10%)
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        public virtual ICollection<ProductPromotion> ProductPromotions { get; set; } = new List<ProductPromotion>();
    }
}
