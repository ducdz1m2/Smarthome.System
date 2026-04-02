using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Smarthome.Application.DTOs.Statistics;
using Smarthome.Application.Services.Statistics;

namespace Smarthome.API.Controllers.Statistics
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class StatisticsController : ControllerBase
    {
        private readonly IStatisticsService _statisticsService;

        public StatisticsController(IStatisticsService statisticsService)
        {
            _statisticsService = statisticsService;
        }

        [HttpGet("dashboard")]
        public async Task<IActionResult> GetDashboardStatistics()
        {
            try
            {
                var stats = await _statisticsService.GetDashboardStatisticsAsync();
                return Ok(stats);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "Lỗi khi lấy dữ liệu thống kê", Error = ex.Message });
            }
        }

        [HttpGet("sales")]
        public async Task<IActionResult> GetSalesStatistics([FromQuery] DateTime? fromDate, [FromQuery] DateTime? toDate)
        {
            try
            {
                var stats = await _statisticsService.GetSalesStatisticsAsync(fromDate, toDate);
                return Ok(stats);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "Lỗi khi lấy thống kê bán hàng", Error = ex.Message });
            }
        }

        [HttpGet("products")]
        public async Task<IActionResult> GetProductStatistics()
        {
            try
            {
                var stats = await _statisticsService.GetProductStatisticsAsync();
                return Ok(stats);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "Lỗi khi lấy thống kê sản phẩm", Error = ex.Message });
            }
        }

        [HttpGet("users")]
        public async Task<IActionResult> GetUserStatistics()
        {
            try
            {
                var stats = await _statisticsService.GetUserStatisticsAsync();
                return Ok(stats);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "Lỗi khi lấy thống kê người dùng", Error = ex.Message });
            }
        }

        [HttpGet("inventory")]
        public async Task<IActionResult> GetInventoryStatistics()
        {
            try
            {
                var stats = await _statisticsService.GetInventoryStatisticsAsync();
                return Ok(stats);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "Lỗi khi lấy thống kê kho hàng", Error = ex.Message });
            }
        }

        [HttpGet("installation")]
        public async Task<IActionResult> GetInstallationStatistics()
        {
            try
            {
                var stats = await _statisticsService.GetInstallationStatisticsAsync();
                return Ok(stats);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "Lỗi khi lấy thống kê lắp đặt", Error = ex.Message });
            }
        }

        [HttpGet("warranty")]
        public async Task<IActionResult> GetWarrantyStatistics()
        {
            try
            {
                var stats = await _statisticsService.GetWarrantyStatisticsAsync();
                return Ok(stats);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "Lỗi khi lấy thống kê bảo hành", Error = ex.Message });
            }
        }

        #region Export Endpoints

        [HttpGet("export/dashboard")]
        public async Task<IActionResult> ExportDashboardReport([FromQuery] string format = "csv")
        {
            try
            {
                var data = await _statisticsService.ExportDashboardReportAsync(format);
                var contentType = format.ToLower() == "excel" || format.ToLower() == "xlsx"
                    ? "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"
                    : "text/csv";
                var extension = format.ToLower() == "excel" || format.ToLower() == "xlsx" ? "xlsx" : "csv";
                return File(data, contentType, $"dashboard-report-{DateTime.Now:yyyyMMdd}.{extension}");
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "Lỗi khi xuất báo cáo", Error = ex.Message });
            }
        }

        [HttpGet("export/sales")]
        public async Task<IActionResult> ExportSalesReport(
            [FromQuery] DateTime? fromDate,
            [FromQuery] DateTime? toDate,
            [FromQuery] string format = "csv")
        {
            try
            {
                var data = await _statisticsService.ExportSalesReportAsync(fromDate, toDate, format);
                var contentType = format.ToLower() == "excel" || format.ToLower() == "xlsx"
                    ? "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"
                    : "text/csv";
                var extension = format.ToLower() == "excel" || format.ToLower() == "xlsx" ? "xlsx" : "csv";
                return File(data, contentType, $"sales-report-{DateTime.Now:yyyyMMdd}.{extension}");
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "Lỗi khi xuất báo cáo bán hàng", Error = ex.Message });
            }
        }

        [HttpGet("export/products")]
        public async Task<IActionResult> ExportProductsReport([FromQuery] string format = "csv")
        {
            try
            {
                var data = await _statisticsService.ExportProductsReportAsync(format);
                var contentType = format.ToLower() == "excel" || format.ToLower() == "xlsx"
                    ? "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"
                    : "text/csv";
                var extension = format.ToLower() == "excel" || format.ToLower() == "xlsx" ? "xlsx" : "csv";
                return File(data, contentType, $"products-report-{DateTime.Now:yyyyMMdd}.{extension}");
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "Lỗi khi xuất báo cáo sản phẩm", Error = ex.Message });
            }
        }

        [HttpGet("export/users")]
        public async Task<IActionResult> ExportUsersReport([FromQuery] string format = "csv")
        {
            try
            {
                var data = await _statisticsService.ExportUsersReportAsync(format);
                var contentType = format.ToLower() == "excel" || format.ToLower() == "xlsx"
                    ? "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"
                    : "text/csv";
                var extension = format.ToLower() == "excel" || format.ToLower() == "xlsx" ? "xlsx" : "csv";
                return File(data, contentType, $"users-report-{DateTime.Now:yyyyMMdd}.{extension}");
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "Lỗi khi xuất báo cáo người dùng", Error = ex.Message });
            }
        }

        [HttpGet("export/inventory")]
        public async Task<IActionResult> ExportInventoryReport([FromQuery] string format = "csv")
        {
            try
            {
                var data = await _statisticsService.ExportInventoryReportAsync(format);
                var contentType = format.ToLower() == "excel" || format.ToLower() == "xlsx"
                    ? "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"
                    : "text/csv";
                var extension = format.ToLower() == "excel" || format.ToLower() == "xlsx" ? "xlsx" : "csv";
                return File(data, contentType, $"inventory-report-{DateTime.Now:yyyyMMdd}.{extension}");
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "Lỗi khi xuất báo cáo kho hàng", Error = ex.Message });
            }
        }

        #endregion

        #region Entity Export Endpoints

        [HttpGet("export/installation")]
        public async Task<IActionResult> ExportInstallationReport([FromQuery] string format = "csv")
        {
            try
            {
                var data = await _statisticsService.ExportInstallationReportAsync(format);
                var contentType = format.ToLower() == "excel" || format.ToLower() == "xlsx"
                    ? "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"
                    : "text/csv";
                var extension = format.ToLower() == "excel" || format.ToLower() == "xlsx" ? "xlsx" : "csv";
                return File(data, contentType, $"installation-report-{DateTime.Now:yyyyMMdd}.{extension}");
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "Lỗi khi xuất báo cáo lắp đặt", Error = ex.Message });
            }
        }

        [HttpGet("export/warranty")]
        public async Task<IActionResult> ExportWarrantyReport([FromQuery] string format = "csv")
        {
            try
            {
                var data = await _statisticsService.ExportWarrantyReportAsync(format);
                var contentType = format.ToLower() == "excel" || format.ToLower() == "xlsx"
                    ? "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"
                    : "text/csv";
                var extension = format.ToLower() == "excel" || format.ToLower() == "xlsx" ? "xlsx" : "csv";
                return File(data, contentType, $"warranty-report-{DateTime.Now:yyyyMMdd}.{extension}");
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "Lỗi khi xuất báo cáo bảo hành", Error = ex.Message });
            }
        }

        [HttpGet("export/all-products")]
        public async Task<IActionResult> ExportAllProducts([FromQuery] string format = "csv")
        {
            try
            {
                var data = await _statisticsService.ExportAllProductsAsync(format);
                var contentType = format.ToLower() == "excel" || format.ToLower() == "xlsx"
                    ? "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"
                    : "text/csv";
                var extension = format.ToLower() == "excel" || format.ToLower() == "xlsx" ? "xlsx" : "csv";
                return File(data, contentType, $"products-list-{DateTime.Now:yyyyMMdd}.{extension}");
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "Lỗi khi xuất danh sách sản phẩm", Error = ex.Message });
            }
        }

        [HttpGet("export/all-orders")]
        public async Task<IActionResult> ExportAllOrders([FromQuery] string format = "csv")
        {
            try
            {
                var data = await _statisticsService.ExportAllOrdersAsync(format);
                var contentType = format.ToLower() == "excel" || format.ToLower() == "xlsx"
                    ? "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"
                    : "text/csv";
                var extension = format.ToLower() == "excel" || format.ToLower() == "xlsx" ? "xlsx" : "csv";
                return File(data, contentType, $"orders-list-{DateTime.Now:yyyyMMdd}.{extension}");
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "Lỗi khi xuất danh sách đơn hàng", Error = ex.Message });
            }
        }

        [HttpGet("export/all-warehouses")]
        public async Task<IActionResult> ExportAllWarehouses([FromQuery] string format = "csv")
        {
            try
            {
                var data = await _statisticsService.ExportAllWarehousesAsync(format);
                var contentType = format.ToLower() == "excel" || format.ToLower() == "xlsx"
                    ? "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"
                    : "text/csv";
                var extension = format.ToLower() == "excel" || format.ToLower() == "xlsx" ? "xlsx" : "csv";
                return File(data, contentType, $"warehouses-list-{DateTime.Now:yyyyMMdd}.{extension}");
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "Lỗi khi xuất danh sách kho", Error = ex.Message });
            }
        }

        [HttpGet("export/all-technicians")]
        public async Task<IActionResult> ExportAllTechnicians([FromQuery] string format = "csv")
        {
            try
            {
                var data = await _statisticsService.ExportAllTechniciansAsync(format);
                var contentType = format.ToLower() == "excel" || format.ToLower() == "xlsx"
                    ? "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"
                    : "text/csv";
                var extension = format.ToLower() == "excel" || format.ToLower() == "xlsx" ? "xlsx" : "csv";
                return File(data, contentType, $"technicians-list-{DateTime.Now:yyyyMMdd}.{extension}");
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "Lỗi khi xuất danh sách kỹ thuật viên", Error = ex.Message });
            }
        }

        [HttpGet("export/all-suppliers")]
        public async Task<IActionResult> ExportAllSuppliers([FromQuery] string format = "csv")
        {
            try
            {
                var data = await _statisticsService.ExportAllSuppliersAsync(format);
                var contentType = format.ToLower() == "excel" || format.ToLower() == "xlsx"
                    ? "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"
                    : "text/csv";
                var extension = format.ToLower() == "excel" || format.ToLower() == "xlsx" ? "xlsx" : "csv";
                return File(data, contentType, $"suppliers-list-{DateTime.Now:yyyyMMdd}.{extension}");
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "Lỗi khi xuất danh sách nhà cung cấp", Error = ex.Message });
            }
        }

        #endregion
    }
}
