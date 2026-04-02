namespace Smarthome.Domain.Entities.Installation;

public class InstallationSlot
{
    public int Id { get; set; }
    public DateTime Date { get; set; }
    public string TimeRange { get; set; } = string.Empty;
    public int TechnicianId { get; set; }
    public TechnicianProfile Technician { get; set; } = null!;
    public int MaxBookings { get; set; } = 3;
    public int CurrentBookings { get; set; }
    public bool IsAvailable => CurrentBookings < MaxBookings && Date > DateTime.Now;
    public decimal BaseFee { get; set; } = 100000;
    public decimal? DistanceSurcharge { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedDate { get; set; } = DateTime.Now;
    
    public virtual ICollection<InstallationBooking> Bookings { get; set; } = new List<InstallationBooking>();
}
