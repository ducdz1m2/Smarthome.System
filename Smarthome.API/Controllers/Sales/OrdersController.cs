using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Smarthome.Application.DTOs.Sales;
using Smarthome.Application.Services.Sales;
using System.Security.Claims;

namespace Smarthome.API.Controllers.Sales
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _orderService;
        public OrdersController(IOrderService orderService) => _orderService = orderService;

        private int GetUserId() => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        // GET /api/orders
        [HttpGet]
        public async Task<IActionResult> GetMyOrders()
        {
            var orders = await _orderService.GetMyOrdersAsync(GetUserId());
            return Ok(orders);
        }

        // GET /api/orders/all - Admin only
        [HttpGet("all")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAllOrders()
        {
            var orders = await _orderService.GetAllOrdersAsync();
            return Ok(orders);
        }

        // GET /api/orders/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetOrder(int id)
        {
            var order = await _orderService.GetOrderByIdAsync(id, GetUserId());
            if (order == null) return NotFound();
            return Ok(order);
        }

        // POST /api/orders
        [HttpPost]
        public async Task<IActionResult> CreateOrder([FromBody] CreateOrderDto dto)
        {
            try
            {
                var order = await _orderService.CreateOrderAsync(GetUserId(), dto);
                return Ok(order);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }

        // PUT /api/orders/{id}/status - Admin only
        [HttpPut("{id}/status")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateOrderStatus(int id, [FromBody] UpdateOrderStatusDto dto)
        {
            try
            {
                var result = await _orderService.UpdateOrderStatusAsync(id, dto.Status, dto.Note);
                if (!result) return NotFound(new { Message = $"Không tìm thấy đơn hàng #{id}" });
                return Ok(new { Message = "Cập nhật trạng thái thành công" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }

        // POST /api/orders/{id}/cancel - User cancels order with reason
        [HttpPost("{id}/cancel")]
        public async Task<IActionResult> CancelOrder(int id, [FromBody] CancelOrderDto dto)
        {
            try
            {
                var result = await _orderService.CancelOrderAsync(id, GetUserId(), dto.Reason);
                if (!result) return NotFound(new { Message = "Không tìm thấy đơn hàng" });
                return Ok(new { Message = "Đã hủy đơn hàng thành công" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }

        // POST /api/orders/{id}/return-request - User requests return
        [HttpPost("{id}/return-request")]
        public async Task<IActionResult> RequestReturn(int id, [FromBody] ReturnRequestDto dto)
        {
            try
            {
                var result = await _orderService.RequestReturnAsync(id, GetUserId(), dto.Reason);
                if (!result) return NotFound(new { Message = "Không tìm thấy đơn hàng" });
                return Ok(new { Message = "Đã gửi yêu cầu trả hàng. Vui lòng chờ admin duyệt." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }

        // POST /api/orders/{id}/process-return - Admin approves/rejects return request
        [HttpPost("{id}/process-return")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ProcessReturnRequest(int id, [FromBody] ProcessReturnRequestDto dto)
        {
            try
            {
                var result = await _orderService.ProcessReturnRequestAsync(id, dto.Approve, dto.AdminNote);
                if (!result) return NotFound(new { Message = "Không tìm thấy đơn hàng hoặc không có yêu cầu trả hàng đang chờ" });
                
                var message = dto.Approve ? "Đã duyệt yêu cầu trả hàng" : "Đã từ chối yêu cầu trả hàng";
                return Ok(new { Message = message });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }
    }
}
