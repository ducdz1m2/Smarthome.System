using Smarthome.Domain.Entities.Sales;

namespace Smarthome.Domain.Specifications
{
    public class OrderWithItemsSpecification : BaseSpecification<Order>
    {
        public OrderWithItemsSpecification()
        {
            AddInclude(o => o.OrderItems);
        }

        public OrderWithItemsSpecification(int? orderId)
            : base(o => !orderId.HasValue || o.Id == orderId)
        {
            AddInclude(o => o.OrderItems);
            ApplyOrderByDescending(o => o.CreatedDate);
        }
    }
}