using Smarthome.Domain.Entities.Common;
using Smarthome.Domain.Enums;

namespace Smarthome.Domain.Entities.Sales
{
    public class OrderStatusHistory : BaseEntity
    {
        public OrderStatus Status { get; set; }
        public string? Note { get; set; }
        public int OrderId { get; set; }
        public virtual Order Order { get; set; } = null!;
    }
}
