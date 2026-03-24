using Smarthome.Domain.Entities.Common;

namespace Smarthome.Domain.Entities.Catalog
{
    public class ProductAttributeValue : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public int ProductId { get; set; }
        public virtual Product Product { get; set; } = null!;
        public int AttributeId { get; set; }
        public virtual ProductAttribute Attribute { get; set; } = null!;
    }
}
