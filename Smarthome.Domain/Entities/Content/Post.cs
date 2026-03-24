using Smarthome.Domain.Entities.Common;

namespace Smarthome.Domain.Entities.Content;

public class Post : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Content { get; set; } = string.Empty;
    public string? Thumbnail { get; set; }
    public bool IsPublished { get; set; } = true;
}