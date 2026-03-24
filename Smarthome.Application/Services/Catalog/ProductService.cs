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
        public async Task<IEnumerable<ProductDto>> GetProductsAsync(ProductSpecParams @params)
        {
            var spec = new ProductWithTypesAndBrandsSpecification(@params);
            var products = await _unitOfWork.Repository<Product>().ListAsync(spec);

            var imageServer = _config["ImageServerUrl"];
            // 3. Mapping dữ liệu sang DTO để trả về cho Client
            return products.Select(p => new ProductDto
            {
                Id = p.Id,
                Name = p.Name,
                SKU = p.SKU,
                BasePrice = p.BasePrice,
                StockQuantity = p.StockQuantity,
                // Dữ liệu Category và Brand đã được tự động Include bên trong Spec
                CategoryName = p.Category?.Name ?? "Chưa phân loại",
                BrandName = p.Brand?.Name ?? "Chưa có thương hiệu",
                ImageUrl = p.Images != null && p.Images.Any()
                ? imageServer + p.Images.FirstOrDefault()?.ImageUrl
                : imageServer + "placeholder.jpg"
            });
        }



    }
}
