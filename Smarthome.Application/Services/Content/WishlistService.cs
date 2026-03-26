using Microsoft.Extensions.Configuration;
using Smarthome.Application.DTOs.Catalog;
using Smarthome.Domain.Entities.Content;
using Smarthome.Domain.Interfaces;
using Smarthome.Domain.Specifications;

namespace Smarthome.Application.Services.Content
{
    public class WishlistService : IWishlistService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IConfiguration _config;

        public WishlistService(IUnitOfWork unitOfWork, IConfiguration config)
        {
            _unitOfWork = unitOfWork;
            _config = config;
        }

        private string BuildImageUrl(string? fileName)
        {
            var imageServer = _config["ImageServerUrl"] ?? "";
            return string.IsNullOrEmpty(fileName) ? imageServer + "placeholder.jpg" : imageServer + fileName;
        }

        public async Task<IEnumerable<ProductDto>> GetWishlistAsync(int userId)
        {
            var spec = new WishlistByUserSpecification(userId);
            var items = await _unitOfWork.Repository<Wishlist>().ListAsync(spec);
            return items.Select(w => new ProductDto
            {
                Id = w.Product.Id,
                Name = w.Product.Name,
                SKU = w.Product.SKU,
                BasePrice = w.Product.BasePrice,
                StockQuantity = w.Product.StockQuantity,
                CategoryName = w.Product.Category?.Name ?? "",
                BrandName = w.Product.Brand?.Name ?? "",
                ImageUrl = BuildImageUrl(w.Product.Images?.FirstOrDefault(i => i.IsDefault)?.ImageUrl
                           ?? w.Product.Images?.FirstOrDefault()?.ImageUrl)
            });
        }

        public async Task<bool> AddToWishlistAsync(int userId, int productId)
        {
            var existSpec = new WishlistItemSpecification(userId, productId);
            var existing = await _unitOfWork.Repository<Wishlist>().FirstOrDefaultAsync(existSpec);
            if (existing != null) return false; // đã có rồi

            await _unitOfWork.Repository<Wishlist>().AddAsync(new Wishlist
            {
                UserId = userId,
                ProductId = productId
            });
            await _unitOfWork.CompleteAsync();
            return true;
        }

        public async Task<bool> RemoveFromWishlistAsync(int userId, int productId)
        {
            var spec = new WishlistItemSpecification(userId, productId);
            var item = await _unitOfWork.Repository<Wishlist>().FirstOrDefaultAsync(spec);
            if (item == null) return false;

            _unitOfWork.Repository<Wishlist>().Delete(item);
            await _unitOfWork.CompleteAsync();
            return true;
        }

        public async Task<bool> IsInWishlistAsync(int userId, int productId)
        {
            var spec = new WishlistItemSpecification(userId, productId);
            return await _unitOfWork.Repository<Wishlist>().FirstOrDefaultAsync(spec) != null;
        }
    }
}
