namespace Smarthome.Application.DTOs.Installation;

public class InstallationSlotDto
{
    public int Id { get; set; }
    public DateTime Date { get; set; }
    public string TimeRange { get; set; } = string.Empty;
    public bool IsAvailable { get; set; }
    public decimal BaseFee { get; set; }
    public decimal? DistanceSurcharge { get; set; }
    public TechnicianBriefDto? Technician { get; set; }
}

public class AvailableSlotRequestDto
{
    public string District { get; set; } = string.Empty;
    public DateTime? FromDate { get; set; }
    public int? DaysAhead { get; set; } = 7;
}

public class CreateSlotDto
{
    public DateTime Date { get; set; }
    public string TimeRange { get; set; } = string.Empty;
    public int TechnicianId { get; set; }
    public int MaxBookings { get; set; } = 3;
    public decimal BaseFee { get; set; } = 100000;
}

public class ProposedDateDto
{
    public DateTime Date { get; set; }
    public string TimeRange { get; set; } = string.Empty;
    public decimal BaseFee { get; set; } = 100000;
}
