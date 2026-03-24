using Smarthome.Domain.Entities.Common;
using Smarthome.Domain.Entities.Identity;

namespace Smarthome.Domain.Entities.Content;

public class UserAddress : BaseEntity
{
    public string ContactName { get; set; } = string.Empty; // Tên người nhận
    public string Phone { get; set; } = string.Empty;
    public string Province { get; set; } = string.Empty; // Tỉnh/Thành
    public string District { get; set; } = string.Empty; // Quận/Huyện
    public string Ward { get; set; } = string.Empty;     // Phường/Xã
    public string DetailAddress { get; set; } = string.Empty; // Số nhà, tên đường
    public bool IsDefault { get; set; }

    public int UserId { get; set; }
    public virtual AppUser User { get; set; } = null!;
}