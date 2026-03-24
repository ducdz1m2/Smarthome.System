using Smarthome.Domain.Entities.Common;

namespace Smarthome.Domain.Entities.Catalog
{
    public class Brand : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? LogoUrl { get; set; }

        public virtual ICollection<Product> Products { get; set; } = new List<Product>();

    }
}
