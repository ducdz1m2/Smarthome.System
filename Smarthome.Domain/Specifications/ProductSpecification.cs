using Smarthome.Domain.Entities.Catalog;

namespace Smarthome.Domain.Specifications
{
    public class ProductWithTypesAndBrandsSpecification : BaseSpecification<Product>
    {
        // Constructor này sẽ nhận tham số từ Controller truyền xuống
        public ProductWithTypesAndBrandsSpecification(ProductSpecParams @params)
            : base(p =>
                p.IsActive &&
                (string.IsNullOrEmpty(@params.Search) || p.Name.ToLower().Contains(@params.Search.ToLower())) &&
                (!@params.BrandId.HasValue || p.BrandId == @params.BrandId) &&
                (!@params.CategoryId.HasValue || p.CategoryId == @params.CategoryId)
            )
        {
            // Định nghĩa các bảng cần lấy kèm (Include)
            AddInclude(p => p.Category);
            AddInclude(p => p.Brand);
            AddInclude(p => p.Images);
            AddInclude(p => p.Supplier);

            // Xử lý sắp xếp (Sort)
            if (!string.IsNullOrEmpty(@params.Sort))
            {
                switch (@params.Sort)
                {
                    case "priceAsc":
                        ApplyOrderBy(p => p.BasePrice);
                        break;
                    case "priceDesc":
                        ApplyOrderByDescending(p => p.BasePrice);
                        break;
                    default:
                        ApplyOrderBy(p => p.Name);
                        break;
                }
            }

            if (@params.PageIndex.HasValue && @params.PageSize.HasValue)
            {
                ApplyPaging((@params.PageIndex.Value - 1) * @params.PageSize.Value, @params.PageSize.Value);
            }
        }
    }
}