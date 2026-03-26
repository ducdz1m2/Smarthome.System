using Smarthome.Domain.Entities.Sales;

namespace Smarthome.Domain.Specifications
{
    public class OrdersByUserSpecification : BaseSpecification<Order>
    {
        public OrdersByUserSpecification(int userId)
            : base(o => o.UserId == userId)
        {
            AddInclude(o => o.OrderItems);
            ApplyOrderByDescending(o => o.CreatedDate);
        }
    }

    public class OrderDetailSpecification : BaseSpecification<Order>
    {
        public OrderDetailSpecification(int orderId, int userId)
            : base(o => o.Id == orderId && o.UserId == userId)
        {
            AddInclude(o => o.OrderItems);
        }
    }
}
