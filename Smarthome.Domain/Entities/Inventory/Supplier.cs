using Smarthome.Domain.Entities.Common;

namespace Smarthome.Domain.Entities.Inventory
{
    public class Supplier : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string? ContactName { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? Address { get; set; }

        public virtual ICollection<StockEntry> StockEntries { get; set; } = new List<StockEntry>();
    }
}
