namespace Smarthome.Application.DTOs.Sales
{
    public class OrderDto
    {
        public int Id { get; set; }
        public string OrderNumber { get; set; } = string.Empty;
        public decimal TotalAmount { get; set; }
        public string Status { get; set; } = string.Empty;
        public string ReceiverName { get; set; } = string.Empty;
        public string ReceiverPhone { get; set; } = string.Empty;
        public string ShippingAddress { get; set; } = string.Empty;
        public string PaymentMethod { get; set; } = string.Empty;
        public string? PaymentUrl { get; set; }
        public DateTime CreatedDate { get; set; }
        public List<OrderItemDto> Items { get; set; } = new();
        
        // Cancel/Return tracking
        public string? CancelReason { get; set; }
        public string? ReturnRequestReason { get; set; }
        public string? ReturnRequestStatus { get; set; }
        public DateTime? ReturnRequestDate { get; set; }
        
        // Installation info for technician review
        public InstallationInfoDto? Installation { get; set; }
    }

    public class InstallationInfoDto
    {
        public int BookingId { get; set; }
        public int TechnicianId { get; set; }
        public string TechnicianName { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public bool IsReviewed { get; set; }
    }

    public class OrderItemDto
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string? ProductImageUrl { get; set; }
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }
        public decimal SubTotal => UnitPrice * Quantity;
        public bool IsReviewed { get; set; } // đã đánh giá chưa
    }

    public class CreateOrderDto
    {
        public string ReceiverName { get; set; } = string.Empty;
        public string ReceiverPhone { get; set; } = string.Empty;
        public string ShippingAddress { get; set; } = string.Empty;
        public string PaymentMethod { get; set; } = "COD"; // COD | VNPAY
    }

    public class UpdateOrderStatusDto
    {
        public string Status { get; set; } = string.Empty;
        public string? Note { get; set; }
    }

    public class CancelOrderDto
    {
        public string Reason { get; set; } = string.Empty;
    }

    public class ReturnRequestDto
    {
        public string Reason { get; set; } = string.Empty;
    }

    public class ProcessReturnRequestDto
    {
        public bool Approve { get; set; }
        public string? AdminNote { get; set; }
    }
}
