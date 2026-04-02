namespace Smarthome.Application.DTOs.Installation;

public class CreateTechnicianWithUserDto
{
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public List<string> Districts { get; set; } = new();
}
