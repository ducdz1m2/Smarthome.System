using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Smarthome.Application.DTOs.Inventory;
using Smarthome.Application.Services.Inventory;

namespace Smarthome.API.Controllers.Inventory
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class SuppliersController : ControllerBase
    {
        private readonly ISupplierService _supplierService;

        public SuppliersController(ISupplierService supplierService)
        {
            _supplierService = supplierService;
        }

        // GET /api/suppliers
        [HttpGet]
        public async Task<IActionResult> GetSuppliers()
        {
            var suppliers = await _supplierService.GetSuppliersAsync();
            return Ok(suppliers);
        }

        // GET /api/suppliers/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetSupplier(int id)
        {
            var supplier = await _supplierService.GetSupplierByIdAsync(id);
            if (supplier == null) return NotFound();
            return Ok(supplier);
        }

        // POST /api/suppliers
        [HttpPost]
        public async Task<IActionResult> CreateSupplier([FromBody] CreateSupplierDto dto)
        {
            try
            {
                var supplier = await _supplierService.CreateSupplierAsync(dto);
                return Ok(supplier);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }

        // PUT /api/suppliers/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateSupplier(int id, [FromBody] UpdateSupplierDto dto)
        {
            try
            {
                var result = await _supplierService.UpdateSupplierAsync(id, dto);
                if (!result) return NotFound();
                return Ok(new { Message = "Cập nhật nhà cung cấp thành công" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }

        // DELETE /api/suppliers/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSupplier(int id, [FromBody] DeactivateSupplierDto? dto)
        {
            var result = await _supplierService.DeleteSupplierAsync(id, dto?.Reason);
            if (!result) return NotFound();
            return Ok(new { Message = "Vô hiệu hóa nhà cung cấp thành công" });
        }

        // POST /api/suppliers/{id}/activate
        [HttpPost("{id}/activate")]
        public async Task<IActionResult> ActivateSupplier(int id)
        {
            var result = await _supplierService.ActivateSupplierAsync(id);
            if (!result) return NotFound();
            return Ok(new { Message = "Kích hoạt nhà cung cấp thành công" });
        }
    }
}