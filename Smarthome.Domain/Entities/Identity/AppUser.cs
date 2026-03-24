using Microsoft.AspNetCore.Identity;
using Smarthome.Domain.Entities.Content;
using Smarthome.Domain.Entities.Sales;
namespace Smarthome.Domain.Entities.Identity;

public class AppUser : IdentityUser<int>
{
    public string FullName { get; set; } = string.Empty;
    public string? Avatar { get; set; }
    public DateTime? DateOfBirth { get; set; }
    public DateTime CreatedDate { get; set; } = DateTime.Now;

    // Các mối quan hệ để dễ dàng truy vấn từ User
    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
    public virtual ICollection<UserAddress> Addresses { get; set; } = new List<UserAddress>();
    public virtual ICollection<Wishlist> Wishlists { get; set; } = new List<Wishlist>();
}

