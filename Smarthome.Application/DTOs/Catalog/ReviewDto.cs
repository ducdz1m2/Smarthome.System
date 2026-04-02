namespace Smarthome.Application.DTOs.Catalog
{
    public class CreateReviewDto
    {
        public int OrderItemId { get; set; }
        public int ProductId { get; set; }
        public int Rating { get; set; }       // 1-5
        public string Content { get; set; } = string.Empty;
    }

    public class ReviewReplyDto
    {
        public int ReviewId { get; set; }
        public string Reply { get; set; } = string.Empty;
    }

    public class MyReviewDto
    {
        public int Id { get; set; }
        public string Content { get; set; } = string.Empty;
        public int Rating { get; set; }
        public DateTime CreatedDate { get; set; }
        public string? Reply { get; set; }
        public DateTime? ReplyDate { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string ProductImageUrl { get; set; } = string.Empty;
    }

    public class ReviewListDto
    {
        public int Id { get; set; }
        public string Content { get; set; } = string.Empty;
        public int Rating { get; set; }
        public DateTime CreatedDate { get; set; }
        public string? Reply { get; set; }
        public DateTime? ReplyDate { get; set; }
        public int UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string ProductImageUrl { get; set; } = string.Empty;
        public bool IsHidden { get; set; }
    }
}
