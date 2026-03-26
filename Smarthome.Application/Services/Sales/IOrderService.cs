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
        Task<bool> UpdateOrderStatusAsync(int orderId, string status);
    }
}
