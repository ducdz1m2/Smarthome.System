namespace Smarthome.Application.DTOs.Catalog;

public class RecentReviewDto
{
    public int Id { get; set; }
    public string Content { get; set; } = string.Empty;
    public int Rating { get; set; }
    public string ReviewerName { get; set; } = string.Empty;
    public string? ReviewerAvatar { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public DateTime CreatedDate { get; set; }
}
