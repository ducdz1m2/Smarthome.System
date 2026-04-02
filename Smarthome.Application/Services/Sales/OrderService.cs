using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Smarthome.Application.DTOs.Sales;
using Smarthome.Application.Helpers;
using Smarthome.Application.Services.Notification;
using Smarthome.Application.Services.Installation;
using Smarthome.Domain.Entities.Installation;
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
        private readonly INotificationService _notificationService;
        private readonly IWarrantyService _warrantyService;
        private readonly IInstallationNotificationService _installationNotification;

        public OrderService(IUnitOfWork unitOfWork, IConfiguration config, IHttpContextAccessor httpContextAccessor, INotificationService notificationService, IWarrantyService warrantyService, IInstallationNotificationService installationNotification)
        {
            _unitOfWork = unitOfWork;
            _config = config;
            _httpContextAccessor = httpContextAccessor;
            _notificationService = notificationService;
            _warrantyService = warrantyService;
            _installationNotification = installationNotification;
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

                // Notify admin nếu sắp hết hoặc hết hàng
                if (item.Product.StockQuantity == 0)
                    await _notificationService.NotifyAdminOutOfStockAsync(item.Product.Name);
                else if (item.Product.StockQuantity <= 5)
                    await _notificationService.NotifyAdminLowStockAsync(item.Product.Name, item.Product.StockQuantity);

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

            var result = await MapToDtoAsync(order);

            // Notify admin về đơn hàng mới
            await _notificationService.NotifyAdminNewOrderAsync(
                order.OrderNumber,
                dto.ReceiverName,
                order.TotalAmount
            );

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
            var result = new List<OrderDto>();
            foreach (var order in orders)
            {
                result.Add(await MapToDtoAsync(order));
            }
            return result;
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
                var orderDto = await MapToDtoAsync(order);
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
            return order == null ? null : await MapToDtoAsync(order);
        }

        public async Task<bool> UpdateOrderStatusAsync(int orderId, string status, string? note = null)
        {
            var order = await _unitOfWork.Repository<Order>().GetEntityWithSpecAsync(new OrderWithItemsSpecification(orderId));
            if (order == null) return false;

            if (Enum.TryParse<OrderStatus>(status, true, out var orderStatus))
            {
                // Validate status workflow - only allow forward transitions
                if (!IsValidStatusTransition(order.Status, orderStatus))
                {
                    throw new Exception($"Không thể chuyển trạng thái từ '{GetStatusLabel(order.Status)}' sang '{GetStatusLabel(orderStatus)}'. Chỉ được chuyển tiến về phía trước.");
                }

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

                var oldStatus = order.Status;
                order.Status = orderStatus;
                order.UpdatedDate = DateTime.Now;
                _unitOfWork.Repository<Order>().Update(order);

                // Add status history
                var statusHistory = new OrderStatusHistory
                {
                    OrderId = order.Id,
                    Status = orderStatus,
                    Note = note ?? $"Chuyển từ {GetStatusLabel(oldStatus)} sang {GetStatusLabel(orderStatus)}",
                    CreatedDate = DateTime.Now
                };
                await _unitOfWork.Repository<OrderStatusHistory>().AddAsync(statusHistory);

                await _unitOfWork.CompleteAsync();

                // Tự động tạo InstallationBooking khi đơn hàng Confirmed có sản phẩm cần lắp đặt
                if (orderStatus == OrderStatus.Confirmed)
                {
                    // Load products for order items to check RequiresInstallation
                    var productIds = order.OrderItems.Select(i => i.ProductId).ToList();
                    var products = await _unitOfWork.Repository<Domain.Entities.Catalog.Product>().FindAsync(p => productIds.Contains(p.Id));
                    var hasInstallableProducts = products.Any(p => p.RequiresInstallation);
                    
                    if (hasInstallableProducts)
                    {
                        // Check if booking already exists
                        var existingBookingSpec = new BookingsByOrderIdSpecification(order.Id);
                        var existingBookings = await _unitOfWork.Repository<InstallationBooking>().ListAsync(existingBookingSpec);
                        
                        if (!existingBookings.Any())
                        {
                            // Create pending booking for technician pool
                            var booking = new InstallationBooking
                            {
                                OrderId = order.Id,
                                Status = "Pending",
                                Fee = CalculateInstallationFee(order, products),
                                CreatedDate = DateTime.Now
                            };
                            await _unitOfWork.Repository<InstallationBooking>().AddAsync(booking);
                            await _unitOfWork.CompleteAsync();
                            
                            // Notify admin about new installation needed
                            await _notificationService.NotifyAdminNewOrderAsync(order.OrderNumber, order.ReceiverName, booking.Fee);
                        }
                    }
                }

                // Tự động tạo Warranty khi đơn hàng được giao thành công
                if (orderStatus == OrderStatus.Delivered)
                {
                    foreach (var item in order.OrderItems)
                    {
                        await _warrantyService.CreateWarrantyForOrderItemAsync(item.Id, order.UserId, item.ProductId, DateTime.Now);
                    }
                }

                // Push notification cho user
                if (order.UserId > 0)
                    await _notificationService.NotifyOrderStatusChangedAsync(order.UserId, order.OrderNumber, status);
                
                // SignalR realtime notification cho admin orders page
                await _installationNotification.NotifyOrderStatusChanged(order.Id, order.OrderNumber, status, oldStatus.ToString());

                return true;
            }
            return false;
        }

        // User cancels order with reason
        public async Task<bool> CancelOrderAsync(int orderId, int userId, string reason)
        {
            var spec = new OrderDetailSpecification(orderId, userId);
            var order = await _unitOfWork.Repository<Order>().FirstOrDefaultAsync(spec);
            if (order == null) return false;

            // Only allow cancel when status is Pending or Confirmed
            if (order.Status != OrderStatus.Pending && order.Status != OrderStatus.Confirmed)
            {
                throw new Exception("Chỉ có thể hủy đơn hàng khi đang ở trạng thái 'Chờ xác nhận' hoặc 'Đã xác nhận'.");
            }

            // Restore inventory
            foreach (var item in order.OrderItems)
            {
                var product = await _unitOfWork.Repository<Domain.Entities.Catalog.Product>().GetByIdAsync(item.ProductId);
                if (product != null)
                {
                    product.StockQuantity += item.Quantity;
                    _unitOfWork.Repository<Domain.Entities.Catalog.Product>().Update(product);

                    var inventoryLog = new Domain.Entities.Inventory.InventoryLog
                    {
                        ProductId = item.ProductId,
                        ChangeQuantity = item.Quantity,
                        Reason = Domain.Enums.InventoryChangeReason.Cancellation,
                        Note = $"Khách hủy đơn #{order.OrderNumber}. Lý do: {reason}",
                        CreatedDate = DateTime.Now
                    };
                    await _unitOfWork.Repository<Domain.Entities.Inventory.InventoryLog>().AddAsync(inventoryLog);
                }
            }

            order.Status = OrderStatus.Cancelled;
            order.CancelReason = reason;
            order.UpdatedDate = DateTime.Now;
            _unitOfWork.Repository<Order>().Update(order);

            // Add status history
            var statusHistory = new OrderStatusHistory
            {
                OrderId = order.Id,
                Status = OrderStatus.Cancelled,
                Note = $"Khách hủy đơn. Lý do: {reason}",
                CreatedDate = DateTime.Now
            };
            await _unitOfWork.Repository<OrderStatusHistory>().AddAsync(statusHistory);

            await _unitOfWork.CompleteAsync();

            // Notify admin
            await _notificationService.NotifyAdminOrderCancelledAsync(order.OrderNumber, reason);

            return true;
        }

        // User requests return with reason
        public async Task<bool> RequestReturnAsync(int orderId, int userId, string reason)
        {
            var spec = new OrderDetailSpecification(orderId, userId);
            var order = await _unitOfWork.Repository<Order>().FirstOrDefaultAsync(spec);
            if (order == null) return false;

            // Only allow return request when status is Delivered
            if (order.Status != OrderStatus.Delivered)
            {
                throw new Exception("Chỉ có thể yêu cầu trả hàng khi đơn hàng đã được giao thành công.");
            }

            order.ReturnRequestReason = reason;
            order.ReturnRequestStatus = Domain.Enums.ReturnRequestStatus.Pending;
            order.ReturnRequestDate = DateTime.Now;
            order.UpdatedDate = DateTime.Now;
            _unitOfWork.Repository<Order>().Update(order);

            await _unitOfWork.CompleteAsync();

            // Notify admin about return request
            await _notificationService.NotifyAdminReturnRequestAsync(order.OrderNumber, reason);

            return true;
        }

        // Admin approves or rejects return request
        public async Task<bool> ProcessReturnRequestAsync(int orderId, bool approve, string? adminNote = null)
        {
            var order = await _unitOfWork.Repository<Order>().GetEntityWithSpecAsync(new OrderWithItemsSpecification(orderId));
            if (order == null) return false;

            if (order.ReturnRequestStatus != Domain.Enums.ReturnRequestStatus.Pending)
            {
                throw new Exception("Không có yêu cầu trả hàng đang chờ duyệt cho đơn hàng này.");
            }

            if (approve)
            {
                // Approve return - restore inventory and change status
                foreach (var item in order.OrderItems)
                {
                    var product = await _unitOfWork.Repository<Domain.Entities.Catalog.Product>().GetByIdAsync(item.ProductId);
                    if (product != null)
                    {
                        product.StockQuantity += item.Quantity;
                        _unitOfWork.Repository<Domain.Entities.Catalog.Product>().Update(product);

                        var inventoryLog = new Domain.Entities.Inventory.InventoryLog
                        {
                            ProductId = item.ProductId,
                            ChangeQuantity = item.Quantity,
                            Reason = Domain.Enums.InventoryChangeReason.Return,
                            Note = $"Khách trả hàng từ đơn #{order.OrderNumber}. Lý do: {order.ReturnRequestReason}",
                            CreatedDate = DateTime.Now
                        };
                        await _unitOfWork.Repository<Domain.Entities.Inventory.InventoryLog>().AddAsync(inventoryLog);
                    }
                }

                order.Status = OrderStatus.Returned;
                order.ReturnRequestStatus = Domain.Enums.ReturnRequestStatus.Approved;
                
                // Add status history
                var statusHistory = new OrderStatusHistory
                {
                    OrderId = order.Id,
                    Status = OrderStatus.Returned,
                    Note = $"Yêu cầu trả hàng được duyệt. Ghi chú admin: {adminNote ?? "Không có"}",
                    CreatedDate = DateTime.Now
                };
                await _unitOfWork.Repository<OrderStatusHistory>().AddAsync(statusHistory);

                // Notify user
                await _notificationService.NotifyUserReturnApprovedAsync(order.UserId, order.OrderNumber);
            }
            else
            {
                // Reject return
                order.ReturnRequestStatus = Domain.Enums.ReturnRequestStatus.Rejected;
                
                // Add status history
                var statusHistory = new OrderStatusHistory
                {
                    OrderId = order.Id,
                    Status = order.Status,
                    Note = $"Yêu cầu trả hàng bị từ chối. Lý do: {adminNote ?? "Không đủ điều kiện"}",
                    CreatedDate = DateTime.Now
                };
                await _unitOfWork.Repository<OrderStatusHistory>().AddAsync(statusHistory);

                // Notify user
                await _notificationService.NotifyUserReturnRejectedAsync(order.UserId, order.OrderNumber, adminNote);
            }

            order.UpdatedDate = DateTime.Now;
            _unitOfWork.Repository<Order>().Update(order);
            await _unitOfWork.CompleteAsync();

            return true;
        }

        private decimal CalculateInstallationFee(Order order, IEnumerable<Domain.Entities.Catalog.Product> products)
        {
            decimal baseFee = 100000;
            int installableItemCount = order.OrderItems.Count(i => products.Any(p => p.Id == i.ProductId && p.RequiresInstallation));
            
            decimal itemFee = installableItemCount <= 3 
                ? installableItemCount * 50000 
                : 150000;

            return Math.Min(baseFee + itemFee, 400000);
        }

        // Validate status transition according to workflow
        private bool IsValidStatusTransition(OrderStatus currentStatus, OrderStatus newStatus)
        {
            // Define valid transitions
            var validTransitions = new Dictionary<OrderStatus, OrderStatus[]>
            {
                { OrderStatus.Pending, new[] { OrderStatus.Confirmed, OrderStatus.Cancelled } },
                { OrderStatus.Confirmed, new[] { OrderStatus.Processing, OrderStatus.Cancelled } },
                { OrderStatus.Processing, new[] { OrderStatus.Shipping } },
                { OrderStatus.Shipping, new[] { OrderStatus.Delivered } },
                { OrderStatus.Delivered, new[] { OrderStatus.Returned } }, // Return requires approval, handled separately
                { OrderStatus.Cancelled, Array.Empty<OrderStatus>() }, // Terminal state
                { OrderStatus.Returned, Array.Empty<OrderStatus>() }  // Terminal state
            };

            if (validTransitions.TryGetValue(currentStatus, out var allowedStatuses))
            {
                return allowedStatuses.Contains(newStatus);
            }

            return false;
        }

        private string GetStatusLabel(OrderStatus status)
        {
            return status switch
            {
                OrderStatus.Pending => "Chờ xác nhận",
                OrderStatus.Confirmed => "Đã xác nhận",
                OrderStatus.Processing => "Đang chuẩn bị",
                OrderStatus.Shipping => "Đang giao",
                OrderStatus.Delivered => "Đã giao",
                OrderStatus.Cancelled => "Đã hủy",
                OrderStatus.Returned => "Đã hoàn trả",
                _ => status.ToString()
            };
        }

        private async Task<OrderDto> MapToDtoAsync(Order o)
        {
            var dto = new OrderDto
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
                CancelReason = o.CancelReason,
                ReturnRequestReason = o.ReturnRequestReason,
                ReturnRequestStatus = o.ReturnRequestStatus?.ToString(),
                ReturnRequestDate = o.ReturnRequestDate,
                Items = o.OrderItems?.Select(i => new OrderItemDto
                {
                    Id = i.Id,
                    ProductId = i.ProductId,
                    ProductName = i.Product?.Name ?? "",
                    ProductImageUrl = i.Product?.Images?.FirstOrDefault(img => img.IsDefault)?.ImageUrl
                                      ?? i.Product?.Images?.FirstOrDefault()?.ImageUrl,
                    UnitPrice = i.UnitPrice,
                    Quantity = i.Quantity,
                    IsReviewed = i.Comment != null
                }).ToList() ?? new()
            };

            // Load installation info if exists
            var bookingSpec = new BookingsByOrderIdSpecification(o.Id);
            var bookings = await _unitOfWork.Repository<InstallationBooking>().ListAsync(bookingSpec);
            var booking = bookings.FirstOrDefault(b => b.TechnicianId.HasValue);
            
            if (booking != null)
            {
                var technician = await _unitOfWork.Repository<TechnicianProfile>().GetByIdAsync(booking.TechnicianId.Value);
                var reviewCount = await _unitOfWork.Repository<TechnicianReview>()
                    .CountAsync(r => r.BookingId == booking.Id && r.CustomerId == o.UserId);
                
                dto.Installation = new InstallationInfoDto
                {
                    BookingId = booking.Id,
                    TechnicianId = booking.TechnicianId.Value,
                    TechnicianName = technician?.User?.FullName ?? "Kỹ thuật viên",
                    Status = booking.Status,
                    IsReviewed = reviewCount > 0
                };
            }

            return dto;
        }
    }
}
