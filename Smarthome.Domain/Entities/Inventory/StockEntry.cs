using Smarthome.Domain.Entities.Common;

namespace Smarthome.Domain.Entities.Inventory
{
    public class StockEntry : BaseEntity
    {
        public DateTime EntryDate { get; set; } = DateTime.Now;
        public string Note { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;

        public int? SupplierId { get; set; }
        public virtual Supplier? Supplier { get; set; }

        public virtual ICollection<StockEntryDetail> Details { get; set; } = new List<StockEntryDetail>();
    }
}
