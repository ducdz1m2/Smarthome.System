using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Smarthome.Domain.Entities.Installation;
using Smarthome.Infrastucture.Data;
using System.Security.Claims;

namespace Smarthome.API.Controllers.Installation;

[Route("api/technician-reviews")]
[ApiController]
[Authorize]
public class TechnicianReviewsController : ControllerBase
{
    private readonly AppDbContext _context;

    public TechnicianReviewsController(AppDbContext context)
    {
        _context = context;
    }

    private int GetUserId() => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetReviews([FromQuery] int? technicianId, [FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        var query = _context.TechnicianReviews
            .Include(r => r.Customer)
            .Include(r => r.Technician)
            .ThenInclude(t => t.User)
            .Include(r => r.Booking)
            .ThenInclude(b => b.Order)
            .Where(r => r.IsPublished);

        if (technicianId.HasValue)
            query = query.Where(r => r.TechnicianId == technicianId.Value);

        var total = await query.CountAsync();
        var reviews = await query
            .OrderByDescending(r => r.CreatedDate)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(r => new
            {
                r.Id,
                r.Rating,
                r.Comment,
                r.Tags,
                r.PunctualityRating,
                r.SkillRating,
                r.AttitudeRating,
                r.CleanlinessRating,
                r.CreatedDate,
                r.AdminResponse,
                r.IsVerified,
                CustomerName = r.Customer.FullName,
                CustomerAvatar = r.Customer.Avatar,
                OrderNumber = r.Booking.Order.OrderNumber,
                TechnicianName = r.Technician.User.FullName
            })
            .ToListAsync();

        return Ok(new { items = reviews, total, page, pageSize, totalPages = (int)Math.Ceiling((double)total / pageSize) });
    }

    [HttpGet("{id}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetReview(int id)
    {
        var review = await _context.TechnicianReviews
            .Include(r => r.Customer)
            .Include(r => r.Technician)
            .ThenInclude(t => t.User)
            .Include(r => r.Booking)
            .ThenInclude(b => b.Order)
            .Where(r => r.Id == id && r.IsPublished)
            .Select(r => new
            {
                r.Id,
                r.Rating,
                r.Comment,
                r.Tags,
                r.PunctualityRating,
                r.SkillRating,
                r.AttitudeRating,
                r.CleanlinessRating,
                r.CreatedDate,
                r.AdminResponse,
                r.IsVerified,
                CustomerName = r.Customer.FullName,
                CustomerAvatar = r.Customer.Avatar,
                OrderNumber = r.Booking.Order.OrderNumber,
                TechnicianName = r.Technician.User.FullName
            })
            .FirstOrDefaultAsync();

        if (review == null) return NotFound();
        return Ok(review);
    }

    [HttpPost]
    [Authorize(Roles = "Customer")]
    public async Task<IActionResult> CreateReview([FromBody] CreateReviewRequest request)
    {
        var customerId = GetUserId();

        var booking = await _context.InstallationBookings
            .Include(b => b.Order)
            .FirstOrDefaultAsync(b => b.Id == request.BookingId && b.Order.UserId == customerId);

        if (booking == null || booking.Status != "Completed")
            return BadRequest(new { Message = "Không thể đánh giá - đơn hàng chưa hoàn thành" });

        var existingReview = await _context.TechnicianReviews
            .FirstOrDefaultAsync(r => r.BookingId == request.BookingId && r.CustomerId == customerId);

        if (existingReview != null)
            return BadRequest(new { Message = "Bạn đã đánh giá booking này rồi" });

        if (!booking.TechnicianId.HasValue)
            return BadRequest(new { Message = "Booking chưa có technician" });

        var review = new TechnicianReview
        {
            BookingId = request.BookingId,
            TechnicianId = booking.TechnicianId.Value,
            OrderId = booking.OrderId,
            CustomerId = customerId,
            Rating = request.Rating,
            Comment = request.Comment,
            Tags = request.Tags,
            PunctualityRating = request.PunctualityRating,
            SkillRating = request.SkillRating,
            AttitudeRating = request.AttitudeRating,
            CleanlinessRating = request.CleanlinessRating,
            IsVerified = true
        };

        _context.TechnicianReviews.Add(review);
        await UpdateTechnicianRating(booking.TechnicianId.Value);
        await _context.SaveChangesAsync();

        return Ok(new { Message = "Đánh giá đã được gửi", ReviewId = review.Id });
    }

    [HttpPost("by-order")]
    [Authorize(Roles = "Customer")]
    public async Task<IActionResult> CreateReviewByOrder([FromBody] CreateReviewByOrderRequest request)
    {
        var customerId = GetUserId();

        var booking = await _context.InstallationBookings
            .Include(b => b.Order)
            .FirstOrDefaultAsync(b => b.OrderId == request.OrderId && b.Order.UserId == customerId);

        if (booking == null)
            return BadRequest(new { Message = "Không tìm thấy lịch lắp đặt cho đơn hàng này" });

        if (booking.Status != "Completed")
            return BadRequest(new { Message = "Không thể đánh giá - đơn hàng chưa hoàn thành lắp đặt" });

        var existingReview = await _context.TechnicianReviews
            .FirstOrDefaultAsync(r => r.BookingId == booking.Id && r.CustomerId == customerId);

        if (existingReview != null)
            return BadRequest(new { Message = "Bạn đã đánh giá kỹ thuật viên cho đơn hàng này rồi" });

        if (!booking.TechnicianId.HasValue)
            return BadRequest(new { Message = "Đơn hàng chưa được phân công kỹ thuật viên" });

        var review = new TechnicianReview
        {
            BookingId = booking.Id,
            TechnicianId = booking.TechnicianId.Value,
            OrderId = booking.OrderId,
            CustomerId = customerId,
            Rating = request.Rating,
            Comment = request.Comment,
            Tags = request.Tags,
            PunctualityRating = request.PunctualityRating,
            SkillRating = request.SkillRating,
            AttitudeRating = request.AttitudeRating,
            CleanlinessRating = request.CleanlinessRating,
            IsVerified = true
        };

        _context.TechnicianReviews.Add(review);
        await UpdateTechnicianRating(booking.TechnicianId.Value);
        await _context.SaveChangesAsync();

        return Ok(new { Message = "Đánh giá kỹ thuật viên đã được gửi", ReviewId = review.Id });
    }

    [HttpPut("{id}/response")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> AddAdminResponse(int id, [FromBody] AdminResponseRequest request)
    {
        var review = await _context.TechnicianReviews.FindAsync(id);
        if (review == null) return NotFound();

        review.AdminResponse = request.Response;
        review.AdminResponseDate = DateTime.Now;

        await _context.SaveChangesAsync();
        return Ok(new { Message = "Phản hồi đã được thêm" });
    }

    [HttpGet("stats/{technicianId}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetStats(int technicianId)
    {
        var reviews = await _context.TechnicianReviews
            .Where(r => r.TechnicianId == technicianId && r.IsPublished)
            .ToListAsync();

        if (!reviews.Any())
            return Ok(new { totalReviews = 0, averageRating = 0.0, breakdown = new Dictionary<int, int>() });

        var stats = new
        {
            totalReviews = reviews.Count,
            averageRating = reviews.Average(r => r.Rating),
            punctualityAvg = reviews.Average(r => r.PunctualityRating),
            skillAvg = reviews.Average(r => r.SkillRating),
            attitudeAvg = reviews.Average(r => r.AttitudeRating),
            cleanlinessAvg = reviews.Average(r => r.CleanlinessRating),
            breakdown = reviews.GroupBy(r => r.Rating).ToDictionary(g => g.Key, g => g.Count()),
            recentTags = reviews.Where(r => !string.IsNullOrEmpty(r.Tags))
                .SelectMany(r => r.Tags!.Split(','))
                .GroupBy(t => t)
                .OrderByDescending(g => g.Count())
                .Take(5)
                .Select(g => new { tag = g.Key, count = g.Count() })
        };

        return Ok(stats);
    }

    private async Task UpdateTechnicianRating(int technicianId)
    {
        var reviews = await _context.TechnicianReviews
            .Where(r => r.TechnicianId == technicianId)
            .ToListAsync();

        var technician = await _context.TechnicianProfiles.FindAsync(technicianId);
        if (technician != null && reviews.Any())
            technician.Rating = (decimal)reviews.Average(r => r.Rating);
    }
}

public class CreateReviewByOrderRequest
{
    public int OrderId { get; set; }
    public int Rating { get; set; } = 5;
    public string? Comment { get; set; }
    public string? Tags { get; set; }
    public int PunctualityRating { get; set; } = 5;
    public int SkillRating { get; set; } = 5;
    public int AttitudeRating { get; set; } = 5;
    public int CleanlinessRating { get; set; } = 5;
}

public class CreateReviewRequest
{
    public int BookingId { get; set; }
    public int Rating { get; set; } = 5;
    public string? Comment { get; set; }
    public string? Tags { get; set; }
    public int PunctualityRating { get; set; } = 5;
    public int SkillRating { get; set; } = 5;
    public int AttitudeRating { get; set; } = 5;
    public int CleanlinessRating { get; set; } = 5;
}

public class AdminResponseRequest
{
    public string Response { get; set; } = string.Empty;
}
