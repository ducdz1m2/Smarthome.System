using Smarthome.Domain.Entities.Catalog.Variants;
using Smarthome.Domain.Entities.Common;
using Smarthome.Domain.Entities.Inventory;
using System.ComponentModel.DataAnnotations.Schema;

namespace Smarthome.Domain.Entities.Catalog;

public class Product : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string SKU { get; set; } = string.Empty;
    public string? Description { get; set; }
    [Column(TypeName = "decimal(18,2)")]
    public decimal BasePrice { get; set; }
    public int StockQuantity { get; set; }
    public int FrozenStockQuantity { get; set; }
    public int WarrantyMonths { get; set; } = 12;
    public bool IsActive { get; set; } = true;
    public bool RequiresInstallation { get; set; } = false;

    public int CategoryId { get; set; }
    public virtual Category Category { get; set; } = null!;

    public int BrandId { get; set; }
    public virtual Brand Brand { get; set; } = null!;

    public int? SupplierId { get; set; }
    public virtual Supplier? Supplier { get; set; }

    public virtual ICollection<ProductImage> Images { get; set; } = new List<ProductImage>();
    public virtual ICollection<ProductAttributeValue> AttributeValues { get; set; } = new List<ProductAttributeValue>();
    public virtual ICollection<ProductComment> Comments { get; set; } = new List<ProductComment>();
    
    // Product Variants
    public virtual ICollection<ProductVariant> Variants { get; set; } = new List<ProductVariant>();
    public bool HasVariants { get; set; } = false;
}

