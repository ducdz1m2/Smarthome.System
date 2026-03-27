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
            // Đếm tổng (không phân trang, không sắp xếp để tránh lỗi COUNT)
            var countParams = new ProductSpecParams
            {
                Search = @params.Search,
                CategoryId = @params.CategoryId,
                BrandId = @params.BrandId,
                PageIndex = null, // Tắt phân trang cho COUNT
                PageSize = null
            };
            var countSpec = new ProductWithTypesAndBrandsSpecification(countParams);
            var totalCount = await _unitOfWork.Repository<Product>().CountAsync(countSpec);

            // Lấy danh sách (có phân trang và sắp xếp)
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
                           ?? p.Images?.FirstOrDefault()?.ImageUrl),
                SupplierId = p.SupplierId,
                SupplierName = p.Supplier?.Name ?? ""
            }).ToList();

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

        // Admin CRUD
        public async Task<ProductDto> CreateProductAsync(CreateProductDto dto)
        {
            // Check SKU uniqueness
            var existing = await _unitOfWork.Repository<Product>().FindAsync(p => p.SKU == dto.SKU);
            if (existing.Any())
                throw new InvalidOperationException($"SKU '{dto.SKU}' already exists");

            var product = new Product
            {
                Name = dto.Name,
                SKU = dto.SKU,
                Description = dto.Description,
                BasePrice = dto.BasePrice,
                StockQuantity = dto.StockQuantity,
                CategoryId = dto.CategoryId,
                BrandId = dto.BrandId,
                CreatedDate = DateTime.Now
            };

            await _unitOfWork.Repository<Product>().AddAsync(product);
            await _unitOfWork.CompleteAsync();

            // Load related data for response
            var created = await _unitOfWork.Repository<Product>().GetByIdAsync(product.Id);
            return new ProductDto
            {
                Id = created!.Id,
                Name = created.Name,
                SKU = created.SKU,
                BasePrice = created.BasePrice,
                StockQuantity = created.StockQuantity,
                CategoryName = created.Category?.Name ?? "",
                BrandName = created.Brand?.Name ?? "",
                ImageUrl = BuildImageUrl(created.Images?.FirstOrDefault()?.ImageUrl)
            };
        }

        public async Task<bool> UpdateProductAsync(int id, UpdateProductDto dto)
        {
            var product = await _unitOfWork.Repository<Product>().GetByIdAsync(id);
            if (product == null) return false;

            // Check SKU uniqueness (exclude current product)
            var existing = await _unitOfWork.Repository<Product>().FindAsync(p => p.SKU == dto.SKU && p.Id != id);
            if (existing.Any())
                throw new InvalidOperationException($"SKU '{dto.SKU}' already exists");

            // Validate Category exists
            var category = await _unitOfWork.Repository<Category>().GetByIdAsync(dto.CategoryId);
            if (category == null)
                throw new InvalidOperationException($"Category with ID {dto.CategoryId} does not exist");

            // Validate Brand exists
            var brand = await _unitOfWork.Repository<Brand>().GetByIdAsync(dto.BrandId);
            if (brand == null)
                throw new InvalidOperationException($"Brand with ID {dto.BrandId} does not exist");

            product.Name = dto.Name;
            product.SKU = dto.SKU;
            product.Description = dto.Description;
            product.BasePrice = dto.BasePrice;
            product.StockQuantity = dto.StockQuantity;
            product.CategoryId = dto.CategoryId;
            product.BrandId = dto.BrandId;
            product.UpdatedDate = DateTime.Now;

            _unitOfWork.Repository<Product>().Update(product);
            await _unitOfWork.CompleteAsync();
            return true;
        }

        public async Task<bool> DeleteProductAsync(int id)
        {
            var product = await _unitOfWork.Repository<Product>().GetByIdAsync(id);
            if (product == null) return false;

            _unitOfWork.Repository<Product>().Delete(product);
            await _unitOfWork.CompleteAsync();
            return true;
        }

        public async Task<IEnumerable<ProductDto>> GetProductsBySupplierAsync(int supplierId)
        {
            var spec = new ProductWithTypesAndBrandsSpecification(new ProductSpecParams());
            var products = await _unitOfWork.Repository<Product>().ListAsync(spec);
            
            return products.Where(p => p.SupplierId == supplierId).Select(product => new ProductDto
            {
                Id = product.Id,
                Name = product.Name,
                SKU = product.SKU,
                BasePrice = product.BasePrice,
                StockQuantity = product.StockQuantity,
                CategoryName = product.Category?.Name ?? "",
                BrandName = product.Brand?.Name ?? "",
                ImageUrl = BuildImageUrl(product.Images?.FirstOrDefault(i => i.IsDefault)?.ImageUrl
                           ?? product.Images?.FirstOrDefault()?.ImageUrl),
                SupplierId = product.SupplierId,
                SupplierName = product.Supplier?.Name ?? ""
            });
        }

        public async Task CreateSampleDataAsync()
        {
            // Implementation for creating sample data
            // This would create sample products, categories, brands, etc.
            await Task.CompletedTask;
        }
    }
}
