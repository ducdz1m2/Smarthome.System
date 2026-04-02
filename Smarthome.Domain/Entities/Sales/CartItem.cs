using Smarthome.Domain.Entities.Catalog;
using Smarthome.Domain.Entities.Catalog.Variants;
using Smarthome.Domain.Entities.Common;

namespace Smarthome.Domain.Entities.Sales
{
    public class CartItem : BaseEntity
    {
        public int Quantity { get; set; }
        public int UserId { get; set; }
        public int ProductId { get; set; }
        public virtual Product Product { get; set; } = null!;

        // Variant support
        public int? ProductVariantId { get; set; }
        public virtual ProductVariant? ProductVariant { get; set; }
    }
}
