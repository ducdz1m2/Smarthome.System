using Smarthome.Application.DTOs.Sales;

namespace Smarthome.Application.DTOs.Installation;

public class InstallationBookingDto
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public decimal Fee { get; set; }
    public string? CustomerNote { get; set; }
    public string? TechnicianNote { get; set; }
    
    public DateTime? CheckedInAt { get; set; }
    public DateTime? StartedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    
    public InstallationSlotDto Slot { get; set; } = null!;
    public TechnicianBriefDto Technician { get; set; } = null!;
    public OrderBriefDto Order { get; set; } = null!;
    public List<string>? CompletionPhotos { get; set; }
}

public class BookingBriefDto
{
    public int Id { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    public string TimeRange { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public decimal Fee { get; set; }
}

public class OrderBriefDto
{
    public int Id { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;
    public string CustomerPhone { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public List<string> ProductNames { get; set; } = new();
    public int UserId { get; set; }
}

public class CreateBookingDto
{
    public int OrderId { get; set; }
    public int SlotId { get; set; }
    public string? CustomerNote { get; set; }
}

public class CheckInDto
{
    public double Latitude { get; set; }
    public double Longitude { get; set; }
}

public class CompleteBookingDto
{
    public string TechnicianNote { get; set; } = string.Empty;
    public List<string> PhotoUrls { get; set; } = new();
}

public class RescheduleBookingDto
{
    public int NewSlotId { get; set; }
    public string Reason { get; set; } = string.Empty;
}
