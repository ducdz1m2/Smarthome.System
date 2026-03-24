using Smarthome.Domain.Entities.Common;

namespace Smarthome.Domain.Entities.Catalog;

public class Category : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}