using Microsoft.AspNetCore.SignalR;
using Smarthome.API.Hubs;
using Smarthome.Application.DTOs.Installation;
using Smarthome.Application.Services.Installation;

namespace Smarthome.API.Services;

public class InstallationNotificationService : IInstallationNotificationService
{
    private readonly IHubContext<InstallationHub> _hubContext;

    public InstallationNotificationService(IHubContext<InstallationHub> hubContext)
    {
        _hubContext = hubContext;
    }

    public async Task NotifyNewBookingToTechnician(int technicianId, BookingBriefDto booking)
    {
        await _hubContext.Clients.Group($"tech_{technicianId}")
            .SendAsync("NewBookingAssigned", booking);
    }

    public async Task NotifyBookingCancelled(int bookingId, string reason)
    {
        await _hubContext.Clients.Group($"booking_{bookingId}")
            .SendAsync("BookingCancelled", new { BookingId = bookingId, Reason = reason });
        
        await _hubContext.Clients.Group("admin_installation")
            .SendAsync("BookingCancelled", new { BookingId = bookingId, Reason = reason });
    }

    public async Task NotifyBookingRescheduled(int bookingId, InstallationSlotDto newSlot)
    {
        await _hubContext.Clients.Group($"booking_{bookingId}")
            .SendAsync("BookingRescheduled", new { BookingId = bookingId, NewSlot = newSlot });
    }

    public async Task NotifyTechnicianCheckedIn(int bookingId, DateTime checkInTime)
    {
        await _hubContext.Clients.Group($"booking_{bookingId}")
            .SendAsync("TechnicianCheckedIn", new { BookingId = bookingId, CheckedInAt = checkInTime });
        
        await _hubContext.Clients.Group("admin_installation")
            .SendAsync("TechnicianCheckedIn", new { BookingId = bookingId, CheckedInAt = checkInTime });
    }

    public async Task NotifyJobStarted(int bookingId, DateTime startTime)
    {
        await _hubContext.Clients.Group($"booking_{bookingId}")
            .SendAsync("JobStarted", new { BookingId = bookingId, StartedAt = startTime });
    }

    public async Task NotifyJobCompleted(int bookingId, DateTime completedTime, List<string> photos)
    {
        await _hubContext.Clients.Group($"booking_{bookingId}")
            .SendAsync("JobCompleted", new { 
                BookingId = bookingId, 
                CompletedAt = completedTime, 
                Photos = photos 
            });
        
        await _hubContext.Clients.Group("admin_installation")
            .SendAsync("JobCompleted", new { 
                BookingId = bookingId, 
                CompletedAt = completedTime 
            });
    }

    public async Task NotifySlotAvailable(int slotId, InstallationSlotDto slot)
    {
        await _hubContext.Clients.Group("admin_installation")
            .SendAsync("SlotAvailable", slot);
    }

    public async Task NotifyLowSlotAvailability(string district, DateTime date, int remainingSlots)
    {
        await _hubContext.Clients.Group("admin_installation")
            .SendAsync("LowSlotAvailability", new { 
                District = district, 
                Date = date, 
                RemainingSlots = remainingSlots 
            });
    }

    public async Task NotifyBookingTakenFromPool(int bookingId, int technicianId)
    {
        await _hubContext.Clients.Group("technician_pool")
            .SendAsync("BookingTakenFromPool", new { BookingId = bookingId, TechnicianId = technicianId });
    }

    public async Task NotifyBookingAssignedToTech(int bookingId, int technicianId)
    {
        await _hubContext.Clients.Group("technician_pool")
            .SendAsync("BookingAssignedToTech", new { BookingId = bookingId, TechnicianId = technicianId });
    }

    public async Task NotifyOrderStatusChanged(int orderId, string orderNumber, string status, string oldStatus)
    {
        await _hubContext.Clients.Group("admin_orders")
            .SendAsync("OrderStatusChanged", new { OrderId = orderId, OrderNumber = orderNumber, Status = status, OldStatus = oldStatus });
    }

    public async Task NotifyCustomerDatesProposed(int orderId, int bookingId)
    {
        await _hubContext.Clients.Group($"order_{orderId}")
            .SendAsync("DatesProposed", new { OrderId = orderId, BookingId = bookingId });
        
        await _hubContext.Clients.Group("admin_installation")
            .SendAsync("DatesProposed", new { OrderId = orderId, BookingId = bookingId });
    }

    public async Task NotifyTechnicianDateSelected(int technicianId, int bookingId, DateTime date, string timeRange)
    {
        await _hubContext.Clients.Group($"tech_{technicianId}")
            .SendAsync("DateSelected", new { BookingId = bookingId, Date = date, TimeRange = timeRange });
    }
}
