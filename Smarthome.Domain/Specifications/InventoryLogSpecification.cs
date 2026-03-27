using Smarthome.Domain.Entities.Inventory;

namespace Smarthome.Domain.Specifications
{
    public class InventoryLogSpecification : BaseSpecification<InventoryLog>
    {
        public InventoryLogSpecification(int? productId = null)
            : base(l => !productId.HasValue || l.ProductId == productId)
        {
            AddInclude(l => l.Product);
            ApplyOrderByDescending(l => l.CreatedDate);
        }
    }
}