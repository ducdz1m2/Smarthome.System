using Smarthome.Domain.Entities.Sales;

namespace Smarthome.Domain.Specifications
{
    public class CartByUserSpecification : BaseSpecification<CartItem>
    {
        public CartByUserSpecification(int userId)
            : base(c => c.UserId == userId)
        {
            AddInclude(c => c.Product);
            AddInclude(c => c.ProductVariant);
        }
    }

    public class CartItemByUserAndProductSpecification : BaseSpecification<CartItem>
    {
        public CartItemByUserAndProductSpecification(int userId, int productId)
            : base(c => c.UserId == userId && c.ProductId == productId)
        {
        }
    }
}
