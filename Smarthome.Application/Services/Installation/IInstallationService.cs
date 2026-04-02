using Smarthome.Application.DTOs.Installation;

namespace Smarthome.Application.Services.Installation;

public interface IInstallationService
{
    // Slot management
    Task<IEnumerable<InstallationSlotDto>> GetAvailableSlotsAsync(string? district = null, DateTime? fromDate = null, int daysAhead = 7);
    Task<InstallationSlotDto?> GetSlotByIdAsync(int id);
    Task<InstallationSlotDto> CreateSlotAsync(CreateSlotDto dto);
    Task<bool> DeleteSlotAsync(int id);
    
    // Booking management - Customer/Admin
    Task<InstallationBookingDto> CreateBookingAsync(CreateBookingDto dto, int userId);
    Task<InstallationBookingDto?> GetBookingByIdAsync(int id);
    Task<IEnumerable<InstallationBookingDto>> GetBookingsByOrderIdAsync(int orderId);
    Task<bool> CancelBookingAsync(int bookingId, int userId, string reason);
    Task<bool> RescheduleBookingAsync(int bookingId, RescheduleBookingDto dto, int userId);
    
    // Technician operations
    Task<IEnumerable<BookingBriefDto>> GetTechnicianBookingsAsync(int technicianId, DateTime? date = null);
    Task<bool> CheckInAsync(int bookingId, int technicianId, double latitude, double longitude);
    Task<bool> StartJobAsync(int bookingId, int technicianId);
    Task<bool> CompleteJobAsync(int bookingId, int technicianId, CompleteBookingDto dto);
    
    // Technician profile
    Task<TechnicianProfileDto?> GetTechnicianProfileAsync(int userId);
    Task<TechnicianProfileDto> CreateTechnicianProfileAsync(int userId, List<string> districts, string? phoneNumber);
    Task<IEnumerable<TechnicianBriefDto>> GetAvailableTechniciansAsync(string district);
    
    // Admin/Scheduler
    Task<IEnumerable<InstallationBookingDto>> GetAllBookingsAsync(DateTime? fromDate = null, DateTime? toDate = null, string? status = null);
    Task<IEnumerable<TechnicianProfileDto>> GetAllTechniciansAsync();
    Task<TechnicianProfileDto> CreateTechnicianWithUserAsync(CreateTechnicianWithUserDto dto);
    Task<bool> AssignTechnicianAsync(int bookingId, int technicianId);
    Task<decimal> CalculateInstallationFeeAsync(int orderId, int slotId);
    
    // New Pool Booking flow
    Task<IEnumerable<BookingBriefDto>> GetPendingBookingsAsync(string? district = null);
    Task<bool> AcceptBookingAsync(int bookingId, int technicianId);
    Task<bool> ProposeDatesAsync(int bookingId, int technicianId, List<ProposedDateDto> proposedDates);
    Task<bool> CustomerSelectDateAsync(int bookingId, int userId, int slotId);
    Task<bool> ScheduleBookingAsync(int bookingId, int technicianId, int slotId);
    Task<bool> AutoAssignTechnicianAsync(int bookingId);
}
