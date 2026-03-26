using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Smarthome.Application.DTOs.Sales;
using Smarthome.Application.Helpers;
using Smarthome.Domain.Entities.Sales;
using Smarthome.Domain.Enums;
using Smarthome.Domain.Interfaces;
using Smarthome.Domain.Specifications;

namespace Smarthome.Application.Services.Sales
{
    public class OrderService : IOrderService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IConfiguration _config;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public OrderService(IUnitOfWork unitOfWork, IConfiguration config, IHttpContextAccessor httpContextAccessor)
        {
            _unitOfWork = unitOfWork;
            _config = config;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<OrderDto> CreateOrderAsync(int userId, CreateOrderDto dto)
        {
            var cartSpec = new CartByUserSpecification(userId);
            var cartItems = await _unitOfWork.Repository<CartItem>().ListAsync(cartSpec);

            if (!cartItems.Any())
                throw new Exception("Giỏ hàng trống.");

            var order = new Order
            {
                OrderNumber = $"DH{DateTime.Now:yyyyMMddHHmmss}{userId}",
                UserId = userId,
                ReceiverName = dto.ReceiverName,
                ReceiverPhone = dto.ReceiverPhone,
                ShippingAddress = dto.ShippingAddress,
                PaymentMethod = dto.PaymentMethod,
                Status = OrderStatus.Pending,
                TotalAmount = cartItems.Sum(i => i.Product.BasePrice * i.Quantity),
                OrderItems = cartItems.Select(i => new OrderItem
                {
                    ProductId = i.ProductId,
                    Quantity = i.Quantity,
                    UnitPrice = i.Product.BasePrice
                }).ToList()
            };

            await _unitOfWork.Repository<Order>().AddAsync(order);

            foreach (var item in cartItems)
                _unitOfWork.Repository<CartItem>().Delete(item);

            await _unitOfWork.CompleteAsync();

            var result = MapToDto(order);

            // Tạo VNPay URL nếu chọn VNPAY
            if (dto.PaymentMethod == "VNPAY")
            {
                var vnp = _config.GetSection("VNPay");
                var ip = _httpContextAccessor.HttpContext?.Connection.RemoteIpAddress?.ToString() ?? "127.0.0.1";
                result.PaymentUrl = VNPayHelper.BuildPaymentUrl(
                    tmnCode: vnp["TmnCode"]!,
                    hashSecret: vnp["HashSecret"]!,
                    baseUrl: vnp["BaseUrl"]!,
                    returnUrl: vnp["ReturnUrl"]!,
                    orderId: order.Id,
                    amount: (long)order.TotalAmount,
                    orderInfo: $"Thanh toan don hang {order.OrderNumber}",
                    ipAddress: ip
                );
            }

            return result;
        }

        public async Task<IEnumerable<OrderDto>> GetMyOrdersAsync(int userId)
        {
            var spec = new OrdersByUserSpecification(userId);
            var orders = await _unitOfWork.Repository<Order>().ListAsync(spec);
            return orders.Select(MapToDto);
        }

        public async Task<IEnumerable<OrderDto>> GetAllOrdersAsync()
        {
            var orders = await _unitOfWork.Repository<Order>().GetAllAsync();
            return orders.Select(MapToDto);
        }

        public async Task<OrderDto?> GetOrderByIdAsync(int orderId, int userId)
        {
            var spec = new OrderDetailSpecification(orderId, userId);
            var order = await _unitOfWork.Repository<Order>().FirstOrDefaultAsync(spec);
            return order == null ? null : MapToDto(order);
        }

        public async Task<bool> UpdateOrderStatusAsync(int orderId, string status)
        {
            var order = await _unitOfWork.Repository<Order>().GetByIdAsync(orderId);
            if (order == null) return false;

            if (Enum.TryParse<OrderStatus>(status, true, out var orderStatus))
            {
                order.Status = orderStatus;
                order.UpdatedDate = DateTime.Now;
                _unitOfWork.Repository<Order>().Update(order);
                await _unitOfWork.CompleteAsync();
                return true;
            }
            return false;
        }

        private static OrderDto MapToDto(Order o) => new()
        {
            Id = o.Id,
            OrderNumber = o.OrderNumber,
            TotalAmount = o.TotalAmount,
            Status = o.Status.ToString(),
            PaymentMethod = o.PaymentMethod,
            ReceiverName = o.ReceiverName,
            ReceiverPhone = o.ReceiverPhone,
            ShippingAddress = o.ShippingAddress,
            CreatedDate = o.CreatedDate,
            Items = o.OrderItems?.Select(i => new OrderItemDto
            {
                Id = i.Id,
                ProductId = i.ProductId,
                ProductName = i.Product?.Name ?? "",
                UnitPrice = i.UnitPrice,
                Quantity = i.Quantity
            }).ToList() ?? new()
        };
    }
}
