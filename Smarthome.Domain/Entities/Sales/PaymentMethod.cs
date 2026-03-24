using Smarthome.Domain.Entities.Common;
using Smarthome.Domain.Enums;

namespace Smarthome.Domain.Entities.Sales
{
    public class PaymentMethod : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public PaymentType Type { get; set; }
        public string? Description { get; set; } 

        public bool IsActive { get; set; } = true;
    }
}
