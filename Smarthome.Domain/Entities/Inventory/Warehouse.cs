using Smarthome.Domain.Entities.Common;

namespace Smarthome.Domain.Entities.Inventory
{
    public class Warehouse : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string? Code { get; set; }
        public string? Address { get; set; }
        public bool IsActive { get; set; } = true;

        // Quan hệ với Product (nếu cần quản lý tồn kho theo kho)
        // public virtual ICollection<ProductWarehouse> ProductWarehouses { get; set; } = new List<ProductWarehouse>();
    }
}
