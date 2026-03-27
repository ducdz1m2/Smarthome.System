using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Smarthome.Application.DTOs.Inventory;
using Smarthome.Application.Services.Inventory;

namespace Smarthome.API.Controllers.Inventory
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class InventoryController : ControllerBase
    {
        private readonly IInventoryService _inventoryService;

        public InventoryController(IInventoryService inventoryService)
        {
            _inventoryService = inventoryService;
        }

        // GET /api/inventory/logs
        [HttpGet("logs")]
        public async Task<IActionResult> GetLogs([FromQuery] int? productId)
        {
            var logs = await _inventoryService.GetInventoryLogsAsync(productId);
            return Ok(logs);
        }

        // GET /api/inventory/low-stock
        [HttpGet("low-stock")]
        public async Task<IActionResult> GetLowStock([FromQuery] int threshold = 10)
        {
            var products = await _inventoryService.GetLowStockProductsAsync(threshold);
            return Ok(products);
        }

        // POST /api/inventory/adjust
        [HttpPost("adjust")]
        public async Task<IActionResult> AdjustInventory([FromBody] InventoryAdjustDto dto)
        {
            try
            {
                var result = await _inventoryService.AdjustInventoryAsync(dto);
                if (!result) return NotFound(new { Message = $"Không tìm thấy sản phẩm #{dto.ProductId}" });
                return Ok(new { Message = "Điều chỉnh tồn kho thành công" });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }

        // GET /api/inventory/entries
        [HttpGet("entries")]
        public async Task<IActionResult> GetEntries()
        {
            var entries = await _inventoryService.GetStockEntriesAsync();
            return Ok(entries);
        }

        // POST /api/inventory/entries
        [HttpPost("entries")]
        public async Task<IActionResult> CreateEntry([FromBody] CreateStockEntryDto dto)
        {
            try
            {
                var entry = await _inventoryService.CreateStockEntryAsync(dto);
                return Ok(entry);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }

        // GET /api/inventory/suppliers
        [HttpGet("suppliers")]
        public async Task<IActionResult> GetSuppliers()
        {
            var suppliers = await _inventoryService.GetSuppliersAsync();
            return Ok(suppliers);
        }

        // POST /api/inventory/suppliers
        [HttpPost("suppliers")]
        public async Task<IActionResult> CreateSupplier([FromBody] CreateSupplierDto dto)
        {
            var supplier = await _inventoryService.CreateSupplierAsync(dto);
            return Ok(supplier);
        }

        // POST /api/inventory/damaged
        [HttpPost("damaged")]
        public async Task<IActionResult> ReportDamaged([FromBody] DamagedInventoryDto dto)
        {
            try
            {
                var result = await _inventoryService.ReportDamagedInventoryAsync(dto);
                if (!result) return NotFound(new { Message = $"Không tìm thấy sản phẩm #{dto.ProductId}" });
                return Ok(new { Message = "Báo cáo hàng hư hỏng thành công" });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }

        // GET /api/inventory/dashboard
        [HttpGet("dashboard")]
        public async Task<IActionResult> GetDashboard()
        {
            var stats = await _inventoryService.GetDashboardStatisticsAsync();
            return Ok(stats);
        }
    }
}
