using System.ComponentModel.DataAnnotations.Schema;
using Smarthome.Domain.Entities.Catalog;
using Smarthome.Domain.Entities.Common;

namespace Smarthome.Domain.Entities.Sales
{
    public class OrderItem : BaseEntity
    {
        public int Quantity { get; set; }
        [Column(TypeName = "decimal(18,2)")]
        public decimal UnitPrice { get; set; }
        public int OrderId { get; set; }
        public virtual Order Order { get; set; } = null!;

        public int ProductId { get; set; }
        public virtual Product Product { get; set; } = null!;
    }
}
