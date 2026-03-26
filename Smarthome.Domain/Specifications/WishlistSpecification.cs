using Smarthome.Domain.Entities.Content;

namespace Smarthome.Domain.Specifications
{
    public class WishlistByUserSpecification : BaseSpecification<Wishlist>
    {
        public WishlistByUserSpecification(int userId)
            : base(w => w.UserId == userId)
        {
            AddInclude(w => w.Product);
        }
    }

    public class WishlistItemSpecification : BaseSpecification<Wishlist>
    {
        public WishlistItemSpecification(int userId, int productId)
            : base(w => w.UserId == userId && w.ProductId == productId)
        {
        }
    }
}
