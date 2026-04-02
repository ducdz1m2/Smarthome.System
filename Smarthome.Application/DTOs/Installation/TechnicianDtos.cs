namespace Smarthome.Application.DTOs.Installation;

public class TechnicianProfileDto
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public string? Avatar { get; set; }
    public decimal Rating { get; set; }
    public int CompletedJobs { get; set; }
    public bool IsAvailable { get; set; }
    public List<string> Districts { get; set; } = new();
}

public class TechnicianBriefDto
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public decimal Rating { get; set; }
}
