using Smarthome.Domain.Entities.Catalog;
using Smarthome.Domain.Entities.Common;
using Smarthome.Domain.Entities.Identity;

namespace Smarthome.Domain.Entities.Content;

public class Wishlist : BaseEntity
{
    public int UserId { get; set; }
    public virtual AppUser User { get; set; } = null!;

    public int ProductId { get; set; }
    public virtual Product Product { get; set; } = null!;
}