using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Smarthome.Application.DTOs.Sales;
using Smarthome.Application.Helpers;
using Smarthome.Domain.Entities.Sales;
using Smarthome.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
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

            // Validate stock before creating order
            foreach (var item in cartItems)
            {
                if (item.Product.StockQuantity < item.Quantity)
                    throw new Exception($"Sản phẩm \"{item.Product.Name}\" không đủ hàng trong kho. Số lượng hiện có: {item.Product.StockQuantity}");
            }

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

            // Reduce stock and create inventory log for each order item
            foreach (var item in cartItems)
            {
                // Reduce product stock
                item.Product.StockQuantity -= item.Quantity;
                _unitOfWork.Repository<Domain.Entities.Catalog.Product>().Update(item.Product);

                // Create inventory log for sale
                var inventoryLog = new Domain.Entities.Inventory.InventoryLog
                {
                    ProductId = item.ProductId,
                    ChangeQuantity = -item.Quantity, // Negative for reducing stock
                    Reason = Domain.Enums.InventoryChangeReason.Sale,
                    Note = $"Bán hàng qua đơn #{order.OrderNumber}",
                    CreatedDate = DateTime.Now
                };
                await _unitOfWork.Repository<Domain.Entities.Inventory.InventoryLog>().AddAsync(inventoryLog);

                // Remove cart item
                _unitOfWork.Repository<CartItem>().Delete(item);
            }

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
            var orders = await _unitOfWork.Repository<Order>().GetAllAsync(o => o.OrderItems);
            
            // Materialize and ensure products are loaded if needed
            var result = new List<OrderDto>();
            foreach (var order in orders.OrderByDescending(o => o.CreatedDate))
            {
                // We need to make sure OrderItem.Product is loaded.
                // Since our generic repository doesn't support ThenInclude yet,
                // and the current GetAllAsync doesn't support nested includes,
                // we'll load the product names separately or use a spec if we could.
                
                // Let's manually ensure product names are populated to avoid empty names in UI
                var orderDto = MapToDto(order);
                foreach (var item in orderDto.Items)
                {
                    if (string.IsNullOrEmpty(item.ProductName))
                    {
                        var product = await _unitOfWork.Repository<Domain.Entities.Catalog.Product>().GetByIdAsync(item.ProductId);
                        item.ProductName = product?.Name ?? "Sản phẩm không tồn tại";
                    }
                }
                result.Add(orderDto);
            }
            return result;
        }

        public async Task<OrderDto?> GetOrderByIdAsync(int orderId, int userId)
        {
            var spec = new OrderDetailSpecification(orderId, userId);
            var order = await _unitOfWork.Repository<Order>().FirstOrDefaultAsync(spec);
            return order == null ? null : MapToDto(order);
        }

        public async Task<bool> UpdateOrderStatusAsync(int orderId, string status)
        {
            var order = await _unitOfWork.Repository<Order>().GetEntityWithSpecAsync(new OrderWithItemsSpecification(orderId));
            if (order == null) return false;

            if (Enum.TryParse<OrderStatus>(status, true, out var orderStatus))
            {
                // Handle inventory when order status changes to "Returned" or "Cancelled"
                if ((orderStatus == OrderStatus.Returned || orderStatus == OrderStatus.Cancelled) 
                    && (order.Status != OrderStatus.Returned && order.Status != OrderStatus.Cancelled))
                {
                    // Increase stock back for returned/cancelled items
                    foreach (var item in order.OrderItems)
                    {
                        var product = await _unitOfWork.Repository<Domain.Entities.Catalog.Product>().GetByIdAsync(item.ProductId);
                        if (product != null)
                        {
                            product.StockQuantity += item.Quantity;
                            _unitOfWork.Repository<Domain.Entities.Catalog.Product>().Update(product);

                            // Create inventory log for return/cancellation
                            var reason = orderStatus == OrderStatus.Returned 
                                ? Domain.Enums.InventoryChangeReason.Return 
                                : Domain.Enums.InventoryChangeReason.Cancellation;

                            var inventoryLog = new Domain.Entities.Inventory.InventoryLog
                            {
                                ProductId = item.ProductId,
                                ChangeQuantity = item.Quantity, // Positive for increasing stock
                                Reason = reason,
                                Note = orderStatus == OrderStatus.Returned 
                                    ? $"Khách trả hàng từ đơn #{order.OrderNumber}" 
                                    : $"Đơn hàng #{order.OrderNumber} đã hủy",
                                CreatedDate = DateTime.Now
                            };
                            await _unitOfWork.Repository<Domain.Entities.Inventory.InventoryLog>().AddAsync(inventoryLog);
                        }
                    }
                }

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
