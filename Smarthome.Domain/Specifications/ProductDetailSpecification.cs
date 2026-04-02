using Smarthome.Domain.Entities.Catalog;

namespace Smarthome.Domain.Specifications
{
    public class ProductDetailSpecification : BaseSpecification<Product>
    {
        public ProductDetailSpecification(int id)
            : base(p => p.Id == id)
        {
            AddInclude(p => p.Category);
            AddInclude(p => p.Brand);
            AddInclude(p => p.Images);
            AddInclude(p => p.AttributeValues);
            AddInclude("AttributeValues.Attribute");
            AddInclude(p => p.Comments);
        }
    }
}
