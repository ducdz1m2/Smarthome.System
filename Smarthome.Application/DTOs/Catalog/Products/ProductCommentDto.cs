namespace Smarthome.Application.DTOs.Catalog;

public class ProductCommentDto
{
    public int Id { get; set; }
    public string Content { get; set; } = string.Empty;
    public int Rating { get; set; }
    public int UserId { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string? UserAvatar { get; set; }
    public DateTime CreatedDate { get; set; }
    public string? Reply { get; set; }
    public DateTime? ReplyDate { get; set; }
}
