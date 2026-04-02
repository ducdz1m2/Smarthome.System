using Smarthome.Domain.Entities.Identity;
using Smarthome.Domain.Entities.Sales;

namespace Smarthome.Domain.Entities.Installation;

public class TechnicianProfile
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public AppUser User { get; set; } = null!;
    
    public string Districts { get; set; } = string.Empty;
    public decimal Rating { get; set; } = 5.0m;
    public int CompletedJobs { get; set; }
    public int CancelledJobs { get; set; }
    public bool IsAvailable { get; set; } = true;
    public string? PhoneNumber { get; set; }
    public DateTime CreatedDate { get; set; } = DateTime.Now;
    
    public virtual ICollection<InstallationSlot> Slots { get; set; } = new List<InstallationSlot>();
    public virtual ICollection<InstallationBooking> Bookings { get; set; } = new List<InstallationBooking>();
}
