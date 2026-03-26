using Microsoft.AspNetCore.Identity;

namespace Smarthome.Domain.Entities.Identity
{
    public class AppRole : IdentityRole<int>
    {
        public string? Description { get; set; }
    }
}
