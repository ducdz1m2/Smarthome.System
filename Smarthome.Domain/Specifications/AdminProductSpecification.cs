using Smarthome.Domain.Entities.Catalog;

namespace Smarthome.Domain.Specifications
{
    /// <summary>Spec cho admin - không lọc IsActive, thấy cả sản phẩm đã vô hiệu hóa</summary>
    public class AdminProductSpecification : BaseSpecification<Product>
    {
        public AdminProductSpecification(ProductSpecParams @params)
            : base(p =>
                (string.IsNullOrEmpty(@params.Search) || p.Name.ToLower().Contains(@params.Search.ToLower())) &&
                (!@params.BrandId.HasValue || p.BrandId == @params.BrandId) &&
                (!@params.CategoryId.HasValue || p.CategoryId == @params.CategoryId)
            )
        {
            AddInclude(p => p.Category);
            AddInclude(p => p.Brand);
            AddInclude(p => p.Images);
            AddInclude(p => p.Supplier);

            if (!string.IsNullOrEmpty(@params.Sort))
            {
                switch (@params.Sort)
                {
                    case "priceAsc": ApplyOrderBy(p => p.BasePrice); break;
                    case "priceDesc": ApplyOrderByDescending(p => p.BasePrice); break;
                    default: ApplyOrderBy(p => p.Name); break;
                }
            }

            if (@params.PageIndex.HasValue && @params.PageSize.HasValue)
                ApplyPaging((@params.PageIndex.Value - 1) * @params.PageSize.Value, @params.PageSize.Value);
        }
    }
}
