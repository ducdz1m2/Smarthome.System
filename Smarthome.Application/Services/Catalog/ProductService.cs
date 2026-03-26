using Microsoft.Extensions.Configuration;
using Smarthome.Application.DTOs.Catalog;
using Smarthome.Domain.Entities.Catalog;
using Smarthome.Domain.Interfaces;
using Smarthome.Domain.Specifications;

namespace Smarthome.Application.Services.Catalog
{
    public class ProductService : IProductService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IConfiguration _config;

        public ProductService(IUnitOfWork unitOfWork, IConfiguration config)
        {
            _unitOfWork = unitOfWork;
            _config = config;
        }

        private string BuildImageUrl(string? fileName)
        {
            var imageServer = _config["ImageServerUrl"] ?? "";
            return string.IsNullOrEmpty(fileName)
                ? imageServer + "placeholder.jpg"
                : imageServer + fileName;
        }

        public async Task<PagedResult<ProductDto>> GetProductsAsync(ProductSpecParams @params)
        {
            // Đếm tổng (không phân trang)
            var countSpec = new ProductWithTypesAndBrandsSpecification(new ProductSpecParams
            {
                Search = @params.Search,
                CategoryId = @params.CategoryId,
                BrandId = @params.BrandId,
                Sort = @params.Sort
            });
            var totalCount = await _unitOfWork.Repository<Product>().CountAsync(countSpec);

            // Lấy danh sách (có phân trang)
            var spec = new ProductWithTypesAndBrandsSpecification(@params);
            var products = await _unitOfWork.Repository<Product>().ListAsync(spec);

            var items = products.Select(p => new ProductDto
            {
                Id = p.Id,
                Name = p.Name,
                SKU = p.SKU,
                BasePrice = p.BasePrice,
                StockQuantity = p.StockQuantity,
                CategoryName = p.Category?.Name ?? "Chưa phân loại",
                BrandName = p.Brand?.Name ?? "Chưa có thương hiệu",
                ImageUrl = BuildImageUrl(p.Images?.FirstOrDefault(i => i.IsDefault)?.ImageUrl
                           ?? p.Images?.FirstOrDefault()?.ImageUrl)
            });

            return new PagedResult<ProductDto>
            {
                Items = items,
                TotalCount = totalCount,
                PageIndex = @params.PageIndex ?? 1,
                PageSize = @params.PageSize ?? 10
            };
        }

        public async Task<ProductDetailDto?> GetProductByIdAsync(int id)
        {
            var spec = new ProductDetailSpecification(id);
            var product = await _unitOfWork.Repository<Product>().FirstOrDefaultAsync(spec);
            if (product == null) return null;

            return new ProductDetailDto
            {
                Id = product.Id,
                Name = product.Name,
                SKU = product.SKU,
                Description = product.Description,
                BasePrice = product.BasePrice,
                StockQuantity = product.StockQuantity,
                CategoryId = product.CategoryId,
                CategoryName = product.Category?.Name ?? "",
                BrandId = product.BrandId,
                BrandName = product.Brand?.Name ?? "",
                Images = product.Images?.OrderBy(i => i.SortOrder).Select(i => new ProductImageDto
                {
                    Id = i.Id,
                    ImageUrl = BuildImageUrl(i.ImageUrl),
                    IsDefault = i.IsDefault,
                    SortOrder = i.SortOrder
                }).ToList() ?? new(),
                AttributeValues = product.AttributeValues?.Select(av => new ProductAttributeValueDto
                {
                    Id = av.Id,
                    AttributeName = av.Attribute?.Name ?? "",
                    Value = av.Name
                }).ToList() ?? new(),
                Comments = product.Comments?.OrderByDescending(c => c.CreatedDate).Select(c => new ProductCommentDto
                {
                    Id = c.Id,
                    Content = c.Content,
                    Rating = c.Rating,
                    UserId = c.UserId,
                    CreatedDate = c.CreatedDate
                }).ToList() ?? new()
            };
        }

        public async Task<IEnumerable<CategoryDto>> GetCategoriesAsync()
        {
            var categories = await _unitOfWork.Repository<Category>().ListAllAsync();
            return categories.Select(c => new CategoryDto
            {
                Id = c.Id,
                Name = c.Name,
                Description = c.Description
            });
        }

        public async Task<IEnumerable<BrandDto>> GetBrandsAsync()
        {
            var brands = await _unitOfWork.Repository<Brand>().ListAllAsync();
            return brands.Select(b => new BrandDto
            {
                Id = b.Id,
                Name = b.Name,
                Description = b.Description,
                LogoUrl = b.LogoUrl
            });
        }

        public async Task<bool> AddProductImageAsync(int productId, string imageUrl)
        {
            var newImage = new ProductImage
            {
                ProductId = productId,
                ImageUrl = imageUrl,
                IsDefault = false,
                SortOrder = 1,
            };
            await _unitOfWork.Repository<ProductImage>().AddAsync(newImage);
            await _unitOfWork.CompleteAsync();
            return true;
        }
    }
}
