using System.ComponentModel.DataAnnotations.Schema;
using Smarthome.Domain.Entities.Common;
using Smarthome.Domain.Enums;

namespace Smarthome.Domain.Entities.Sales
{
    public class Order : BaseEntity
    {
        public string OrderNumber { get; set; } = string.Empty;
        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAmount { get; set; }
        public OrderStatus Status { get; set; } = OrderStatus.Pending;


        public string ReceiverName { get; set; } = string.Empty;
        public string ReceiverPhone { get; set; } = string.Empty;
        public string ShippingAddress { get; set; } = string.Empty;
        public string PaymentMethod { get; set; } = "COD";

        public int UserId { get; set; }

        // Cancel/Return tracking
        public string? CancelReason { get; set; }
        public string? ReturnRequestReason { get; set; }
        public ReturnRequestStatus? ReturnRequestStatus { get; set; }
        public DateTime? ReturnRequestDate { get; set; }

        public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
        public virtual ICollection<OrderStatusHistory> StatusHistories { get; set; } = new List<OrderStatusHistory>();



    }
}
