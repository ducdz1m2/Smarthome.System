using Smarthome.Domain.Entities.Identity;

namespace Smarthome.Domain.Entities.Installation;

public class TechnicianReview
{
    public int Id { get; set; }
    
    // FK to InstallationBooking
    public int BookingId { get; set; }
    public InstallationBooking Booking { get; set; } = null!;
    
    // FK to Technician
    public int TechnicianId { get; set; }
    public TechnicianProfile Technician { get; set; } = null!;
    
    // FK to Customer who made the review
    public int CustomerId { get; set; }
    public AppUser Customer { get; set; } = null!;
    
    // OrderId for reference (no navigation to avoid cascade)
    public int OrderId { get; set; }
    
    // Review Details
    public int Rating { get; set; } = 5; // 1-5 stars
    public string? Comment { get; set; }
    public string? Tags { get; set; } // Comma-separated tags
    
    // Specific Criteria Ratings (1-5)
    public int PunctualityRating { get; set; } = 5;
    public int SkillRating { get; set; } = 5;
    public int AttitudeRating { get; set; } = 5;
    public int CleanlinessRating { get; set; } = 5;
    
    // Timestamps
    public DateTime CreatedDate { get; set; } = DateTime.Now;
    public DateTime? ModifiedDate { get; set; }
    
    // Admin response
    public string? AdminResponse { get; set; }
    public DateTime? AdminResponseDate { get; set; }
    
    // Is visible to public
    public bool IsPublished { get; set; } = true;
    
    // Is verified purchase
    public bool IsVerified { get; set; } = true;
}
