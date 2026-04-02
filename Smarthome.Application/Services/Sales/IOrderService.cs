using Smarthome.Application.DTOs.Sales;
using Smarthome.Domain.Enums;

namespace Smarthome.Application.Services.Sales
{
    public interface IOrderService
    {
        Task<OrderDto> CreateOrderAsync(int userId, CreateOrderDto dto);
        Task<IEnumerable<OrderDto>> GetMyOrdersAsync(int userId);
        Task<IEnumerable<OrderDto>> GetAllOrdersAsync();
        Task<OrderDto?> GetOrderByIdAsync(int orderId, int userId);
        Task<bool> UpdateOrderStatusAsync(int orderId, string status, string? note = null);
        
        // User actions
        Task<bool> CancelOrderAsync(int orderId, int userId, string reason);
        Task<bool> RequestReturnAsync(int orderId, int userId, string reason);
        
        // Admin actions
        Task<bool> ProcessReturnRequestAsync(int orderId, bool approve, string? adminNote = null);
    }
}
