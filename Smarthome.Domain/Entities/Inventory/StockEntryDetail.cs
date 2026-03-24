using Smarthome.Domain.Entities.Catalog;
using Smarthome.Domain.Entities.Common;

namespace Smarthome.Domain.Entities.Inventory
{
    public class StockEntryDetail : BaseEntity
    {
        public int Quantity { get; set; }
        public decimal UnitCost { get; set; } // Giá nhập vào (khác với giá bán lẻ)

        public int StockEntryId { get; set; }
        public virtual StockEntry StockEntry { get; set; } = null!;

        public int ProductId { get; set; }
        public virtual Product Product { get; set; } = null!;
    }
}
