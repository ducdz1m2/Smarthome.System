using Smarthome.Domain.Entities.Common;
using System.ComponentModel.DataAnnotations.Schema;

namespace Smarthome.Domain.Entities.Catalog.Variants;

public class ProductVariant : BaseEntity
{
    public string SKU { get; set; } = string.Empty;
    public string? VariantName { get; set; }
    
    [Column(TypeName = "decimal(18,2)")]
    public decimal Price { get; set; }
    
    [Column(TypeName = "decimal(18,2)")]
    public decimal? CompareAtPrice { get; set; }
    
    public int StockQuantity { get; set; }
    public bool IsActive { get; set; } = true;
    public string? ImageUrl { get; set; }
    public int SortOrder { get; set; } = 0;
    
    public int ProductId { get; set; }
    public virtual Product Product { get; set; } = null!;
    
    public virtual ICollection<ProductVariantValue> VariantValues { get; set; } = new List<ProductVariantValue>();
}
