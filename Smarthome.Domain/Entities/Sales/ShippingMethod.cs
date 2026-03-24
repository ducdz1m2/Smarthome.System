using Smarthome.Domain.Entities.Common;
using Smarthome.Domain.Enums;

namespace Smarthome.Domain.Entities.Sales
{
    public class ShippingMethod : BaseEntity // Phải kế thừa BaseEntity để có ID (int)
    {
        public string Name { get; set; } = string.Empty; // VD: "Giao hàng hỏa tốc 24h"

        public decimal Price { get; set; } // Phí vận chuyển: 30000, 50000...

        public string? Description { get; set; } // Mô tả thêm cho khách dễ chọn

        public ShippingType Type { get; set; } 

        public bool IsActive { get; set; } = true;
    }
}
