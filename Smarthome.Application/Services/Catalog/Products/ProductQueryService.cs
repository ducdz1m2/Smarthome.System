using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Smarthome.Application.DTOs.Catalog;
using Smarthome.Application.DTOs.Catalog.Variants;
using Smarthome.Domain.Entities.Catalog;
using Smarthome.Domain.Entities.Catalog.Variants;
using Smarthome.Domain.Entities.Identity;
using Smarthome.Domain.Entities.Promotions;
using Smarthome.Domain.Interfaces;
using Smarthome.Domain.Specifications;

namespace Smarthome.Application.Services.Catalog;

public class ProductQueryService : IProductQueryService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IConfiguration _config;
    private readonly ILogger<ProductQueryService> _logger;

    public ProductQueryService(IUnitOfWork unitOfWork, IConfiguration config, ILogger<ProductQueryService> logger)
    {
        _unitOfWork = unitOfWork;
        _config = config;
        _logger = logger;
    }

    private string BuildImageUrl(string? fileName)
    {
        var imageServer = _config["ImageServerUrl"] ?? "";
        return string.IsNullOrEmpty(fileName)
            ? imageServer + "placeholder.jpg"
            : imageServer + fileName;
    }

    private async Task<Promotion?> GetActivePromotionForProduct(int productId)
    {
        var now = DateTime.Now;
        var pps = await _unitOfWork.Repository<ProductPromotion>().FindAsync(pp => pp.ProductId == productId);
        if (!pps.Any()) return null;

        var promotionIds = pps.Select(pp => pp.PromotionId).ToList();
        var promotions = await _unitOfWork.Repository<Promotion>().FindAsync(p =>
            promotionIds.Contains(p.Id) && p.StartDate <= now && p.EndDate >= now);

        return promotions.OrderByDescending(p => p.DiscountPercent).FirstOrDefault();
    }

    private async Task<Dictionary<int, Promotion>> GetActivePromotionMap(IEnumerable<int> productIds)
    {
        var now = DateTime.Now;
        var ids = productIds.ToList();
        var pps = await _unitOfWork.Repository<ProductPromotion>().FindAsync(pp => ids.Contains(pp.ProductId));
        if (!pps.Any()) return new Dictionary<int, Promotion>();

        var promotionIds = pps.Select(pp => pp.PromotionId).Distinct().ToList();
        var activePromotions = (await _unitOfWork.Repository<Promotion>().FindAsync(p =>
            promotionIds.Contains(p.Id) && p.StartDate <= now && p.EndDate >= now))
            .ToDictionary(p => p.Id);

        var result = new Dictionary<int, Promotion>();
        foreach (var pp in pps)
        {
            if (!activePromotions.TryGetValue(pp.PromotionId, out var promo)) continue;
            if (!result.TryGetValue(pp.ProductId, out var existing) || promo.DiscountPercent > existing.DiscountPercent)
                result[pp.ProductId] = promo;
        }
        return result;
    }

    private async Task<Dictionary<int, List<Promotion>>> GetAllActivePromotionsMap(IEnumerable<int> productIds)
    {
        var now = DateTime.Now;
        var ids = productIds.ToList();
        var pps = await _unitOfWork.Repository<ProductPromotion>().FindAsync(pp => ids.Contains(pp.ProductId));
        if (!pps.Any()) return new Dictionary<int, List<Promotion>>();

        var promotionIds = pps.Select(pp => pp.PromotionId).Distinct().ToList();
        var activePromotions = (await _unitOfWork.Repository<Promotion>().FindAsync(p =>
            promotionIds.Contains(p.Id) && p.StartDate <= now && p.EndDate >= now))
            .ToDictionary(p => p.Id);

        var result = new Dictionary<int, List<Promotion>>();
        foreach (var pp in pps)
        {
            if (!activePromotions.TryGetValue(pp.PromotionId, out var promo)) continue;
            if (!result.ContainsKey(pp.ProductId)) result[pp.ProductId] = new List<Promotion>();
            result[pp.ProductId].Add(promo);
        }
        return result;
    }

    public async Task<PagedResult<ProductDto>> GetAllProductsAdminAsync(ProductSpecParams @params)
    {
        var adminSpec = new AdminProductSpecification(@params);
        var countAdminSpec = new AdminProductSpecification(new ProductSpecParams
        {
            Search = @params.Search, CategoryId = @params.CategoryId, BrandId = @params.BrandId
        });
        var totalCount = await _unitOfWork.Repository<Product>().CountAsync(countAdminSpec);
        var products = await _unitOfWork.Repository<Product>().ListAsync(adminSpec);

        var promotionMap = await GetActivePromotionMap(products.Select(p => p.Id));

        var items = products.Select(p =>
        {
            promotionMap.TryGetValue(p.Id, out var promo);
            var discountedPrice = promo != null ? Math.Round(p.BasePrice * (1 - promo.DiscountPercent / 100), 0) : (decimal?)null;
            return new ProductDto
            {
                Id = p.Id, Name = p.Name, SKU = p.SKU,
                BasePrice = p.BasePrice, StockQuantity = p.StockQuantity,
                FrozenStockQuantity = p.FrozenStockQuantity,
                CategoryName = p.Category?.Name ?? "", BrandName = p.Brand?.Name ?? "",
                ImageUrl = BuildImageUrl(p.Images?.FirstOrDefault(i => i.IsDefault)?.ImageUrl ?? p.Images?.FirstOrDefault()?.ImageUrl),
                SupplierId = p.SupplierId, SupplierName = p.Supplier?.Name ?? "",
                IsActive = p.IsActive,
                DiscountPercent = promo?.DiscountPercent, DiscountedPrice = discountedPrice, PromotionName = promo?.Name
            };
        }).ToList();

        return new PagedResult<ProductDto>
        {
            Items = items, TotalCount = totalCount,
            PageIndex = @params.PageIndex ?? 1, PageSize = @params.PageSize ?? 10
        };
    }

    public async Task<PagedResult<ProductDto>> GetProductsAsync(ProductSpecParams @params)
    {
        var countParams = new ProductSpecParams
        {
            Search = @params.Search,
            CategoryId = @params.CategoryId,
            BrandId = @params.BrandId,
            PageIndex = null,
            PageSize = null
        };
        var countSpec = new ProductWithTypesAndBrandsSpecification(countParams);
        var totalCount = await _unitOfWork.Repository<Product>().CountAsync(countSpec);

        var spec = new ProductWithTypesAndBrandsSpecification(@params);
        var products = await _unitOfWork.Repository<Product>().ListAsync(spec);

        var promotionMap = await GetActivePromotionMap(products.Select(p => p.Id));
        var allPromotionsMap = await GetAllActivePromotionsMap(products.Select(p => p.Id));

        var items = products.Select(p =>
        {
            promotionMap.TryGetValue(p.Id, out var promo);
            allPromotionsMap.TryGetValue(p.Id, out var allPromos);
            var discountedPrice = promo != null ? Math.Round(p.BasePrice * (1 - promo.DiscountPercent / 100), 0) : (decimal?)null;
            return new ProductDto
            {
                Id = p.Id,
                Name = p.Name,
                SKU = p.SKU,
                BasePrice = p.BasePrice,
                StockQuantity = p.StockQuantity,
                FrozenStockQuantity = p.FrozenStockQuantity,
                CategoryName = p.Category?.Name ?? "Chưa phân loại",
                BrandName = p.Brand?.Name ?? "Chưa có thương hiệu",
                ImageUrl = BuildImageUrl(p.Images?.FirstOrDefault(i => i.IsDefault)?.ImageUrl
                           ?? p.Images?.FirstOrDefault()?.ImageUrl),
                SupplierId = p.SupplierId,
                SupplierName = p.Supplier?.Name ?? "",
                IsActive = p.IsActive,
                DiscountPercent = promo?.DiscountPercent,
                DiscountedPrice = discountedPrice,
                PromotionName = promo?.Name,
                ActivePromotions = (allPromos ?? new List<Promotion>())
                    .OrderByDescending(x => x.DiscountPercent)
                    .Select(x => new ActivePromotionInfo
                    {
                        Id = x.Id,
                        Name = x.Name,
                        DiscountPercent = x.DiscountPercent,
                        EndDate = x.EndDate
                    }).ToList()
            };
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

        var activePromo = await GetActivePromotionForProduct(id);
        var discountedPrice = activePromo != null ? Math.Round(product.BasePrice * (1 - activePromo.DiscountPercent / 100), 0) : (decimal?)null;

        var comments = product.Comments?.ToList() ?? new List<ProductComment>();
        var averageRating = comments.Any() ? comments.Average(c => c.Rating) : (double?)null;
        var ratingDistribution = comments.GroupBy(c => c.Rating)
            .ToDictionary(g => g.Key, g => g.Count());

        for (int i = 1; i <= 5; i++)
            if (!ratingDistribution.ContainsKey(i))
                ratingDistribution[i] = 0;

        // Load variants if product has variants
        var variants = new List<ProductVariantSummaryDto>();
        if (product.HasVariants)
        {
            var productVariants = await _unitOfWork.Repository<ProductVariant>()
                .FindAsync(pv => pv.ProductId == id && pv.IsActive);

            foreach (var variant in productVariants)
            {
                var variantValues = await _unitOfWork.Repository<ProductVariantValue>()
                    .FindAsync(pvv => pvv.ProductVariantId == variant.Id);

                var values = new List<VariantValueDto>();
                foreach (var pvv in variantValues)
                {
                    var value = await _unitOfWork.Repository<VariantValue>().GetByIdAsync(pvv.VariantValueId);
                    if (value != null)
                    {
                        var attribute = await _unitOfWork.Repository<VariantAttribute>().GetByIdAsync(value.VariantAttributeId);
                        values.Add(new VariantValueDto
                        {
                            Id = value.Id,
                            Value = value.Value,
                            DisplayValue = value.DisplayValue,
                            SortOrder = value.SortOrder,
                            VariantAttributeId = value.VariantAttributeId,
                            AttributeName = attribute?.Name
                        });
                    }
                }

                variants.Add(new ProductVariantSummaryDto
                {
                    Id = variant.Id,
                    SKU = variant.SKU,
                    VariantName = variant.VariantName,
                    Price = variant.Price,
                    StockQuantity = variant.StockQuantity,
                    IsActive = variant.IsActive,
                    ImageUrl = variant.ImageUrl,
                    SelectedValues = values
                });
            }
        }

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
            WarrantyMonths = product.WarrantyMonths,
            RequiresInstallation = product.RequiresInstallation,
            HasVariants = product.HasVariants,
            DiscountPercent = activePromo?.DiscountPercent,
            DiscountedPrice = discountedPrice,
            PromotionName = activePromo?.Name,
            AverageRating = averageRating,
            TotalReviews = comments.Count,
            RatingDistribution = ratingDistribution,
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
            Comments = comments.OrderByDescending(c => c.CreatedDate).Select(c => new ProductCommentDto
            {
                Id = c.Id,
                Content = c.Content,
                Rating = c.Rating,
                UserId = c.UserId,
                UserName = c.User?.FullName ?? $"User #{c.UserId}",
                UserAvatar = c.User?.Avatar,
                CreatedDate = c.CreatedDate,
                Reply = c.Reply,
                ReplyDate = c.ReplyDate
            }).ToList() ?? new(),
            Variants = variants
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

    public async Task<IEnumerable<RecentReviewDto>> GetRecentReviewsAsync(int count = 6)
    {
        var comments = await _unitOfWork.Repository<ProductComment>().FindAsync(_ => true);
        if (!comments.Any()) return Enumerable.Empty<RecentReviewDto>();

        var userIds = comments.Select(c => c.UserId).Distinct().ToList();
        var users = (await _unitOfWork.Repository<AppUser>().FindAsync(u => userIds.Contains(u.Id)))
            .ToDictionary(u => u.Id);
        var productIds = comments.Select(c => c.ProductId).Distinct().ToList();
        var products = (await _unitOfWork.Repository<Product>().FindAsync(p => productIds.Contains(p.Id)))
            .ToDictionary(p => p.Id);

        return comments
            .OrderByDescending(c => c.CreatedDate)
            .Take(count)
            .Select(c =>
            {
                users.TryGetValue(c.UserId, out var user);
                products.TryGetValue(c.ProductId, out var product);
                return new RecentReviewDto
                {
                    Id = c.Id,
                    Content = c.Content,
                    Rating = c.Rating,
                    ReviewerName = user?.FullName ?? $"Khách hàng #{c.UserId}",
                    ReviewerAvatar = user?.Avatar,
                    ProductName = product?.Name ?? "",
                    CreatedDate = c.CreatedDate
                };
            });
    }

    public async Task<IEnumerable<ProductDto>> GetRelatedProductsAsync(int productId, int categoryId, int count = 4)
    {
        var spec = new ProductWithTypesAndBrandsSpecification(new ProductSpecParams { CategoryId = categoryId });
        var products = await _unitOfWork.Repository<Product>().ListAsync(spec);

        var filtered = products
            .Where(p => p.Id != productId && p.IsActive && p.CategoryId == categoryId)
            .OrderByDescending(p => p.CreatedDate)
            .Take(count);

        var promotionMap = await GetActivePromotionMap(filtered.Select(p => p.Id));

        return filtered.Select(p =>
        {
            promotionMap.TryGetValue(p.Id, out var promo);
            var discountedPrice = promo != null ? Math.Round(p.BasePrice * (1 - promo.DiscountPercent / 100), 0) : (decimal?)null;
            return new ProductDto
            {
                Id = p.Id,
                Name = p.Name,
                SKU = p.SKU,
                BasePrice = p.BasePrice,
                StockQuantity = p.StockQuantity,
                FrozenStockQuantity = p.FrozenStockQuantity,
                CategoryName = p.Category?.Name ?? "Chưa phân loại",
                BrandName = p.Brand?.Name ?? "Chưa có thương hiệu",
                ImageUrl = BuildImageUrl(p.Images?.FirstOrDefault(i => i.IsDefault)?.ImageUrl
                           ?? p.Images?.FirstOrDefault()?.ImageUrl),
                SupplierId = p.SupplierId,
                SupplierName = p.Supplier?.Name ?? "",
                IsActive = p.IsActive,
                DiscountPercent = promo?.DiscountPercent,
                DiscountedPrice = discountedPrice,
                PromotionName = promo?.Name
            };
        });
    }

    public async Task<IEnumerable<ProductAttributeDto>> GetProductAttributesAsync()
    {
        var attributes = await _unitOfWork.Repository<ProductAttribute>().ListAllAsync();
        return attributes.Select(a => new ProductAttributeDto
        {
            Id = a.Id,
            Name = a.Name
        });
    }
}
