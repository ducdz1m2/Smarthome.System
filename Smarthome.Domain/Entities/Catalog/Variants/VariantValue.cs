using Smarthome.Domain.Entities.Common;

namespace Smarthome.Domain.Entities.Catalog.Variants;

public class VariantValue : BaseEntity
{
    public string Value { get; set; } = string.Empty;
    public string? DisplayValue { get; set; }
    public int SortOrder { get; set; } = 0;
    
    public int VariantAttributeId { get; set; }
    public virtual VariantAttribute Attribute { get; set; } = null!;
}
