using Smarthome.Domain.Entities.Common;

namespace Smarthome.Domain.Entities.Catalog
{
    public class ProductAttribute : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public virtual ICollection<ProductAttributeValue> AttributeValues { get; set; } = new List<ProductAttributeValue>();
    }
}
