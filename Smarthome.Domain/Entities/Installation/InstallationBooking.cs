using Smarthome.Domain.Entities.Sales;

namespace Smarthome.Domain.Entities.Installation;

public class InstallationBooking
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public Order Order { get; set; } = null!;
    public int? SlotId { get; set; }
    public InstallationSlot? Slot { get; set; }
    public int? TechnicianId { get; set; }
    public TechnicianProfile? Technician { get; set; }
    
    public string Status { get; set; } = "Pending"; // Pending, Scheduled, InProgress, Completed, Cancelled
    public decimal Fee { get; set; }
    public string? CustomerNote { get; set; }
    public string? TechnicianNote { get; set; }
    
    public DateTime? CheckedInAt { get; set; }
    public double? CheckInLatitude { get; set; }
    public double? CheckInLongitude { get; set; }
    
    public DateTime? StartedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    
    public string? CompletionPhotos { get; set; }
    public string? CancellationReason { get; set; }
    
    public DateTime CreatedDate { get; set; } = DateTime.Now;
    public DateTime? ModifiedDate { get; set; }
}
