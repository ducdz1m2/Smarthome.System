using Smarthome.Domain.Entities.Common;
using System.ComponentModel.DataAnnotations.Schema;

namespace Smarthome.Domain.Entities.Catalog.Variants;

public class VariantAttribute : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string? DisplayName { get; set; }
    public int SortOrder { get; set; } = 0;
    
    public virtual ICollection<VariantValue> Values { get; set; } = new List<VariantValue>();
}
