using Smarthome.Domain.Entities.Sales;

namespace Smarthome.Domain.Specifications
{
    public class OrderWithItemsSpecification : BaseSpecification<Order>
    {
        public OrderWithItemsSpecification()
        {
            AddInclude(o => o.OrderItems);
            // EF core doesn't support ThenInclude in specification easily without a helper
            // but we can try to include a path string or just ensure the repository handles it
        }

        public OrderWithItemsSpecification(int? orderId)
            : base(o => !orderId.HasValue || o.Id == orderId)
        {
            AddInclude(o => o.OrderItems);
            ApplyOrderByDescending(o => o.CreatedDate);
        }
    }
}