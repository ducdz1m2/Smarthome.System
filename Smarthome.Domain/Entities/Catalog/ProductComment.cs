using Smarthome.Domain.Entities.Common;

namespace Smarthome.Domain.Entities.Catalog
{
    public class ProductComment : BaseEntity
    {
        public string Content { get; set; } = string.Empty;
        public int Rating { get; set; } 

        public int ProductId { get; set; }
        public virtual Product Product { get; set; } = null!;

        public int UserId { get; set; }
    }
}
