using Smarthome.Application.DTOs.Installation;

namespace Smarthome.Application.Services.Installation;

public interface IInstallationNotificationService
{
    Task NotifyNewBookingToTechnician(int technicianId, BookingBriefDto booking);
    Task NotifyBookingCancelled(int bookingId, string reason);
    Task NotifyBookingRescheduled(int bookingId, InstallationSlotDto newSlot);
    Task NotifyTechnicianCheckedIn(int bookingId, DateTime checkInTime);
    Task NotifyJobStarted(int bookingId, DateTime startTime);
    Task NotifyJobCompleted(int bookingId, DateTime completedTime, List<string> photos);
    Task NotifySlotAvailable(int slotId, InstallationSlotDto slot);
    Task NotifyLowSlotAvailability(string district, DateTime date, int remainingSlots);
    
    // Pool notifications
    Task NotifyBookingTakenFromPool(int bookingId, int technicianId);
    Task NotifyBookingAssignedToTech(int bookingId, int technicianId);
    
    // New scheduling flow notifications
    Task NotifyCustomerDatesProposed(int orderId, int bookingId);
    Task NotifyTechnicianDateSelected(int technicianId, int bookingId, DateTime date, string timeRange);
    Task NotifyOrderStatusChanged(int orderId, string orderNumber, string status, string oldStatus);
}
