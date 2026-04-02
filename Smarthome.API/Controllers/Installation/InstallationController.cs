using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Smarthome.Application.DTOs.Installation;
using Smarthome.Application.Services.Installation;
using System.Security.Claims;

namespace Smarthome.API.Controllers.Installation;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class InstallationController : ControllerBase
{
    private readonly IInstallationService _installationService;
    public InstallationController(IInstallationService installationService) => _installationService = installationService;

    private int GetUserId() => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    // ==================== PUBLIC / CUSTOMER APIs ====================

    // GET /api/installation/slots/available?district=...&fromDate=...&daysAhead=...
    [HttpGet("slots/available")]
    [AllowAnonymous]
    public async Task<IActionResult> GetAvailableSlots([FromQuery] AvailableSlotRequestDto request)
    {
        var fromDate = request.FromDate ?? DateTime.Now;
        var days = request.DaysAhead ?? 7;
        var slots = await _installationService.GetAvailableSlotsAsync(request.District, fromDate, days);
        return Ok(slots);
    }

    // GET /api/installation/slots/{id}
    [HttpGet("slots/{id}")]
    public async Task<IActionResult> GetSlot(int id)
    {
        var slot = await _installationService.GetSlotByIdAsync(id);
        if (slot == null) return NotFound();
        return Ok(slot);
    }

    // POST /api/installation/bookings - Customer creates booking
    [HttpPost("bookings")]
    public async Task<IActionResult> CreateBooking([FromBody] CreateBookingDto dto)
    {
        try
        {
            var booking = await _installationService.CreateBookingAsync(dto, GetUserId());
            return Ok(booking);
        }
        catch (Exception ex)
        {
            return BadRequest(new { Message = ex.Message });
        }
    }

    // GET /api/installation/bookings/{id}
    [HttpGet("bookings/{id}")]
    public async Task<IActionResult> GetBooking(int id)
    {
        var booking = await _installationService.GetBookingByIdAsync(id);
        if (booking == null) return NotFound();
        return Ok(booking);
    }

    // GET /api/installation/bookings/by-order/{orderId}
    [HttpGet("bookings/by-order/{orderId}")]
    public async Task<IActionResult> GetBookingsByOrder(int orderId)
    {
        var bookings = await _installationService.GetBookingsByOrderIdAsync(orderId);
        return Ok(bookings);
    }

    // POST /api/installation/bookings/{id}/cancel - Customer cancels
    [HttpPost("bookings/{id}/cancel")]
    public async Task<IActionResult> CancelBooking(int id, [FromBody] CancelBookingRequestDto dto)
    {
        try
        {
            var result = await _installationService.CancelBookingAsync(id, GetUserId(), dto.Reason);
            if (!result) return BadRequest(new { Message = "Không thể hủy lịch lắp đặt" });
            return Ok(new { Message = "Đã hủy lịch lắp đặt thành công" });
        }
        catch (Exception ex)
        {
            return BadRequest(new { Message = ex.Message });
        }
    }

    // POST /api/installation/bookings/{id}/reschedule - Customer reschedules
    [HttpPost("bookings/{id}/reschedule")]
    public async Task<IActionResult> RescheduleBooking(int id, [FromBody] RescheduleBookingDto dto)
    {
        try
        {
            var result = await _installationService.RescheduleBookingAsync(id, dto, GetUserId());
            if (!result) return BadRequest(new { Message = "Không thể đổi lịch" });
            return Ok(new { Message = "Đã đổi lịch thành công" });
        }
        catch (Exception ex)
        {
            return BadRequest(new { Message = ex.Message });
        }
    }

    // POST /api/installation/calculate-fee - Calculate fee before booking
    [HttpPost("calculate-fee")]
    public async Task<IActionResult> CalculateFee([FromBody] CalculateFeeRequestDto dto)
    {
        try
        {
            var fee = await _installationService.CalculateInstallationFeeAsync(dto.OrderId, dto.SlotId);
            return Ok(new { Fee = fee });
        }
        catch (Exception ex)
        {
            return BadRequest(new { Message = ex.Message });
        }
    }

    // ==================== TECHNICIAN APIs ====================

    // GET /api/installation/tech/my-bookings - Get technician's bookings
    [HttpGet("tech/my-bookings")]
    [Authorize(Roles = "Technician,Admin")]
    public async Task<IActionResult> GetMyTechnicianBookings([FromQuery] DateTime? date)
    {
        var profile = await _installationService.GetTechnicianProfileAsync(GetUserId());
        if (profile == null)
            return BadRequest(new { Message = "Bạn chưa đăng ký làm kỹ thuật viên" });

        var bookings = await _installationService.GetTechnicianBookingsAsync(profile.Id, date);
        return Ok(bookings);
    }

    // GET /api/installation/tech/profile
    [HttpGet("tech/profile")]
    [Authorize(Roles = "Technician,Admin")]
    public async Task<IActionResult> GetTechnicianProfile()
    {
        var profile = await _installationService.GetTechnicianProfileAsync(GetUserId());
        if (profile == null) return NotFound(new { Message = "Không tìm thấy hồ sơ kỹ thuật viên" });
        return Ok(profile);
    }

    // POST /api/installation/tech/checkin/{bookingId}
    [HttpPost("tech/checkin/{bookingId}")]
    [Authorize(Roles = "Technician,Admin")]
    public async Task<IActionResult> CheckIn(int bookingId, [FromBody] CheckInDto dto)
    {
        var profile = await _installationService.GetTechnicianProfileAsync(GetUserId());
        if (profile == null) return BadRequest(new { Message = "Không tìm thấy hồ sơ" });

        var result = await _installationService.CheckInAsync(bookingId, profile.Id, dto.Latitude, dto.Longitude);
        if (!result) return BadRequest(new { Message = "Không thể check-in" });
        return Ok(new { Message = "Check-in thành công" });
    }

    // POST /api/installation/tech/start/{bookingId}
    [HttpPost("tech/start/{bookingId}")]
    [Authorize(Roles = "Technician,Admin")]
    public async Task<IActionResult> StartJob(int bookingId)
    {
        var profile = await _installationService.GetTechnicianProfileAsync(GetUserId());
        if (profile == null) return BadRequest(new { Message = "Không tìm thấy hồ sơ" });

        var result = await _installationService.StartJobAsync(bookingId, profile.Id);
        if (!result) return BadRequest(new { Message = "Không thể bắt đầu công việc" });
        return Ok(new { Message = "Đã bắt đầu công việc" });
    }

    // POST /api/installation/tech/complete/{bookingId}
    [HttpPost("tech/complete/{bookingId}")]
    [Authorize(Roles = "Technician,Admin")]
    public async Task<IActionResult> CompleteJob(int bookingId, [FromBody] CompleteBookingDto dto)
    {
        var profile = await _installationService.GetTechnicianProfileAsync(GetUserId());
        if (profile == null) return BadRequest(new { Message = "Không tìm thấy hồ sơ" });

        var result = await _installationService.CompleteJobAsync(bookingId, profile.Id, dto);
        if (!result) return BadRequest(new { Message = "Không thể hoàn thành công việc" });
        return Ok(new { Message = "Đã hoàn thành lắp đặt" });
    }

    // ==================== ADMIN APIs ====================

    // GET /api/installation/bookings - Admin gets all bookings
    [HttpGet("bookings")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetAllBookings([FromQuery] DateTime? from, [FromQuery] DateTime? to, [FromQuery] string? status)
    {
        var bookings = await _installationService.GetAllBookingsAsync(from, to, status);
        return Ok(bookings);
    }

    // POST /api/installation/slots - Admin creates slot
    [HttpPost("slots")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> CreateSlot([FromBody] CreateSlotDto dto)
    {
        try
        {
            var slot = await _installationService.CreateSlotAsync(dto);
            return Ok(slot);
        }
        catch (Exception ex)
        {
            return BadRequest(new { Message = ex.Message });
        }
    }

    // DELETE /api/installation/slots/{id} - Admin deletes slot
    [HttpDelete("slots/{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteSlot(int id)
    {
        var result = await _installationService.DeleteSlotAsync(id);
        if (!result) return BadRequest(new { Message = "Không thể xóa slot (có booking hoặc không tồn tại)" });
        return Ok(new { Message = "Đã xóa slot" });
    }

    // POST /api/installation/technicians - Admin creates technician
    [HttpPost("technicians")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> CreateTechnician([FromBody] CreateTechnicianDto dto)
    {
        try
        {
            var profile = await _installationService.CreateTechnicianProfileAsync(dto.UserId, dto.Districts, dto.PhoneNumber);
            return Ok(profile);
        }
        catch (Exception ex)
        {
            return BadRequest(new { Message = ex.Message });
        }
    }

    // GET /api/installation/technicians/all - Admin gets ALL technicians
    [HttpGet("technicians/all")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetAllTechnicians()
    {
        var techs = await _installationService.GetAllTechniciansAsync();
        return Ok(techs);
    }

    // POST /api/installation/technicians/create-with-user - Admin creates user + technician profile
    [HttpPost("technicians/create-with-user")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> CreateTechnicianWithUser([FromBody] CreateTechnicianWithUserDto dto)
    {
        try
        {
            var profile = await _installationService.CreateTechnicianWithUserAsync(dto);
            return Ok(profile);
        }
        catch (Exception ex)
        {
            return BadRequest(new { Message = ex.Message });
        }
    }

    // GET /api/installation/technicians - Admin gets available technicians
    [HttpGet("technicians")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetAvailableTechnicians([FromQuery] string district)
    {
        var techs = await _installationService.GetAvailableTechniciansAsync(district);
        return Ok(techs);
    }

    // GET /api/installation/technicians/{id}/bookings - Admin gets specific technician's bookings
    [HttpGet("technicians/{id}/bookings")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetTechnicianBookings(int id, [FromQuery] DateTime? date)
    {
        var bookings = await _installationService.GetTechnicianBookingsAsync(id, date);
        return Ok(bookings);
    }

    // POST /api/installation/bookings/{id}/assign - Admin assigns technician
    [HttpPost("bookings/{id}/assign")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> AssignTechnician(int id, [FromBody] AssignTechnicianDto dto)
    {
        var result = await _installationService.AssignTechnicianAsync(id, dto.TechnicianId);
        if (!result) return BadRequest(new { Message = "Không thể phân công" });
        return Ok(new { Message = "Đã phân công kỹ thuật viên" });
    }

    // POST /api/installation/bookings/{id}/auto-assign - Auto assign to available technician
    [HttpPost("bookings/{id}/auto-assign")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> AutoAssignTechnician(int id)
    {
        var result = await _installationService.AutoAssignTechnicianAsync(id);
        if (!result) return BadRequest(new { Message = "Không có kỹ thuật viên khả dụng" });
        return Ok(new { Message = "Đã tự động phân công" });
    }

    // ==================== POOL BOOKING APIs (New Flow) ====================

    // GET /api/installation/pool - Get pending bookings pool (for techs to choose)
    [HttpGet("pool")]
    [Authorize(Roles = "Technician,Admin")]
    public async Task<IActionResult> GetPendingBookings([FromQuery] string? district)
    {
        var bookings = await _installationService.GetPendingBookingsAsync(district);
        return Ok(bookings);
    }

    // POST /api/installation/pool/{bookingId}/accept - Technician accepts booking
    [HttpPost("pool/{bookingId}/accept")]
    [Authorize(Roles = "Technician")]
    public async Task<IActionResult> AcceptBooking(int bookingId)
    {
        var profile = await _installationService.GetTechnicianProfileAsync(GetUserId());
        if (profile == null) return BadRequest(new { Message = "Không tìm thấy hồ sơ kỹ thuật viên" });

        var result = await _installationService.AcceptBookingAsync(bookingId, profile.Id);
        if (!result) return BadRequest(new { Message = "Không thể nhận công việc (đã được nhận hoặc không khả dụng)" });
        return Ok(new { Message = "Đã nhận công việc" });
    }

    // POST /api/installation/bookings/{bookingId}/propose-dates - Technician proposes installation dates
    [HttpPost("bookings/{bookingId}/propose-dates")]
    [Authorize(Roles = "Technician")]
    public async Task<IActionResult> ProposeDates(int bookingId, [FromBody] List<ProposedDateDto> proposedDates)
    {
        var profile = await _installationService.GetTechnicianProfileAsync(GetUserId());
        if (profile == null) return BadRequest(new { Message = "Không tìm thấy hồ sơ" });

        var result = await _installationService.ProposeDatesAsync(bookingId, profile.Id, proposedDates);
        if (!result) return BadRequest(new { Message = "Không thể đề xuất ngày" });
        return Ok(new { Message = "Đã đề xuất ngày lắp đặt" });
    }

    // POST /api/installation/bookings/{bookingId}/select-date - Customer selects a proposed date
    [HttpPost("bookings/{bookingId}/select-date")]
    public async Task<IActionResult> CustomerSelectDate(int bookingId, [FromBody] SelectDateDto dto)
    {
        var result = await _installationService.CustomerSelectDateAsync(bookingId, GetUserId(), dto.SlotId);
        if (!result) return BadRequest(new { Message = "Không thể chọn ngày" });
        return Ok(new { Message = "Đã chọn ngày lắp đặt" });
    }

    // GET /api/installation/bookings/{bookingId}/proposed-slots - Get proposed slots for customer
    [HttpGet("bookings/{bookingId}/proposed-slots")]
    [Authorize]
    public async Task<IActionResult> GetProposedSlots(int bookingId)
    {
        var booking = await _installationService.GetBookingByIdAsync(bookingId);
        if (booking == null) return NotFound();
        
        // Verify order belongs to current user
        if (booking.Order?.UserId != GetUserId())
            return Unauthorized();
            
        // Get slots proposed by technician (same date, same tech, currentBookings = 0)
        var slots = await _installationService.GetAvailableSlotsAsync(
            booking.Order?.Address, 
            DateTime.Now, 
            30
        );
        
        // Filter slots by technician and booking status
        var proposedSlots = slots.Where(s => 
            s.Technician?.Id == booking.Technician?.Id && 
            booking.Status == "DateProposed"
        );
        
        return Ok(proposedSlots);
    }

    // POST /api/installation/bookings/{bookingId}/schedule - Technician schedules slot
    [HttpPost("bookings/{bookingId}/schedule")]
    [Authorize(Roles = "Technician")]
    public async Task<IActionResult> ScheduleBooking(int bookingId, [FromBody] ScheduleBookingDto dto)
    {
        var profile = await _installationService.GetTechnicianProfileAsync(GetUserId());
        if (profile == null) return BadRequest(new { Message = "Không tìm thấy hồ sơ" });

        var result = await _installationService.ScheduleBookingAsync(bookingId, profile.Id, dto.SlotId);
        if (!result) return BadRequest(new { Message = "Không thể lên lịch" });
        return Ok(new { Message = "Đã lên lịch thành công" });
    }
}

// Helper DTOs for controller
public class CancelBookingRequestDto
{
    public string Reason { get; set; } = string.Empty;
}

public class CalculateFeeRequestDto
{
    public int OrderId { get; set; }
    public int SlotId { get; set; }
}

public class CreateTechnicianDto
{
    public int UserId { get; set; }
    public List<string> Districts { get; set; } = new();
    public string? PhoneNumber { get; set; }
}

public class AssignTechnicianDto
{
    public int TechnicianId { get; set; }
}

public class ScheduleBookingDto
{
    public int SlotId { get; set; }
}

public class SelectDateDto
{
    public int SlotId { get; set; }
}
