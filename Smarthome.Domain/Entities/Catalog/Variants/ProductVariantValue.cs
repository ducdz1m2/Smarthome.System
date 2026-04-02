using Smarthome.Domain.Entities.Common;

namespace Smarthome.Domain.Entities.Catalog.Variants;

public class ProductVariantValue : BaseEntity
{
    public int ProductVariantId { get; set; }
    public virtual ProductVariant ProductVariant { get; set; } = null!;
    
    public int VariantValueId { get; set; }
    public virtual VariantValue VariantValue { get; set; } = null!;
}
