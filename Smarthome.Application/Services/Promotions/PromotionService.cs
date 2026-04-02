using Microsoft.Extensions.Configuration;
using Smarthome.Application.DTOs.Promotions;
using Smarthome.Application.Services.Notification;
using Smarthome.Domain.Entities.Catalog;
using Smarthome.Domain.Entities.Promotions;
using Smarthome.Domain.Interfaces;

namespace Smarthome.Application.Services.Promotions
{
    public class PromotionService : IPromotionService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IConfiguration _config;
        private readonly INotificationService _notificationService;

        public PromotionService(IUnitOfWork unitOfWork, IConfiguration config, INotificationService notificationService)
        {
            _unitOfWork = unitOfWork;
            _config = config;
            _notificationService = notificationService;
        }

        private string BuildImageUrl(string? fileName)
        {
            var baseUrl = _config["ImageServerUrl"] ?? "";
            return string.IsNullOrEmpty(fileName) ? "" : baseUrl.TrimEnd('/') + fileName;
        }

        private async Task<PromotionDto> ToDto(Promotion p)
        {
            var allProducts = (await _unitOfWork.Repository<Product>().GetAllAsync(x => x.Images)).ToDictionary(x => x.Id);
            var productDtos = p.ProductPromotions.Select(pp =>
            {
                allProducts.TryGetValue(pp.ProductId, out var product);
                return new PromotionProductDto
                {
                    ProductId = pp.ProductId,
                    ProductName = product?.Name ?? $"SP#{pp.ProductId}",
                    ProductSku = product?.SKU ?? "",
                    BasePrice = product?.BasePrice ?? 0,
                    ImageUrl = BuildImageUrl(product?.Images?.FirstOrDefault(i => i.IsDefault)?.ImageUrl
                               ?? product?.Images?.FirstOrDefault()?.ImageUrl)
                };
            }).ToList();

            return new PromotionDto
            {
                Id = p.Id,
                Name = p.Name,
                DiscountPercent = p.DiscountPercent,
                StartDate = p.StartDate,
                EndDate = p.EndDate,
                Products = productDtos
            };
        }

        public async Task<IEnumerable<PromotionDto>> GetAllAsync()
        {
            var promotions = await _unitOfWork.Repository<Promotion>().GetAllAsync(p => p.ProductPromotions);
            var result = new List<PromotionDto>();
            foreach (var p in promotions.OrderByDescending(p => p.StartDate))
                result.Add(await ToDto(p));
            return result;
        }

        public async Task<IEnumerable<PromotionDto>> GetActiveAsync()
        {
            var now = DateTime.Now;
            var promotions = await _unitOfWork.Repository<Promotion>().FindAsync(p => p.StartDate <= now && p.EndDate >= now);
            var withDetails = await _unitOfWork.Repository<Promotion>().GetAllAsync(p => p.ProductPromotions);
            var activeIds = promotions.Select(p => p.Id).ToHashSet();
            var result = new List<PromotionDto>();
            foreach (var p in withDetails.Where(p => activeIds.Contains(p.Id)))
                result.Add(await ToDto(p));
            return result;
        }

        public async Task<PromotionDto?> GetByIdAsync(int id)
        {
            var promotions = await _unitOfWork.Repository<Promotion>().GetAllAsync(p => p.ProductPromotions);
            var promotion = promotions.FirstOrDefault(p => p.Id == id);
            return promotion == null ? null : await ToDto(promotion);
        }

        public async Task<PromotionDto> CreateAsync(CreatePromotionDto dto)
        {
            if (dto.EndDate <= dto.StartDate)
                throw new InvalidOperationException("Ngày kết thúc phải sau ngày bắt đầu");
            if (dto.DiscountPercent <= 0 || dto.DiscountPercent > 100)
                throw new InvalidOperationException("Phần trăm giảm giá phải từ 1 đến 100");

            var promotion = new Promotion
            {
                Name = dto.Name,
                DiscountPercent = dto.DiscountPercent,
                StartDate = dto.StartDate,
                EndDate = dto.EndDate,
                CreatedDate = DateTime.Now
            };

            await _unitOfWork.Repository<Promotion>().AddAsync(promotion);
            await _unitOfWork.CompleteAsync();

            foreach (var productId in dto.ProductIds.Distinct())
            {
                var pp = new ProductPromotion { ProductId = productId, PromotionId = promotion.Id };
                await _unitOfWork.Repository<ProductPromotion>().AddAsync(pp);
            }
            await _unitOfWork.CompleteAsync();

            // Broadcast promotion mới cho tất cả user
            await _notificationService.NotifyNewPromotionAsync(dto.Name, dto.DiscountPercent);

            return (await GetByIdAsync(promotion.Id))!;
        }

        public async Task<bool> UpdateAsync(int id, UpdatePromotionDto dto)
        {
            var promotion = await _unitOfWork.Repository<Promotion>().GetByIdAsync(id);
            if (promotion == null) return false;

            if (dto.EndDate <= dto.StartDate)
                throw new InvalidOperationException("Ngày kết thúc phải sau ngày bắt đầu");
            if (dto.DiscountPercent <= 0 || dto.DiscountPercent > 100)
                throw new InvalidOperationException("Phần trăm giảm giá phải từ 1 đến 100");

            promotion.Name = dto.Name;
            promotion.DiscountPercent = dto.DiscountPercent;
            promotion.StartDate = dto.StartDate;
            promotion.EndDate = dto.EndDate;
            promotion.UpdatedDate = DateTime.Now;
            _unitOfWork.Repository<Promotion>().Update(promotion);

            // Xoá ProductPromotions cũ rồi thêm lại
            var existing = await _unitOfWork.Repository<ProductPromotion>().FindAsync(pp => pp.PromotionId == id);
            foreach (var pp in existing)
                _unitOfWork.Repository<ProductPromotion>().Delete(pp);

            foreach (var productId in dto.ProductIds.Distinct())
            {
                var pp = new ProductPromotion { ProductId = productId, PromotionId = id };
                await _unitOfWork.Repository<ProductPromotion>().AddAsync(pp);
            }

            await _unitOfWork.CompleteAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var promotion = await _unitOfWork.Repository<Promotion>().GetByIdAsync(id);
            if (promotion == null) return false;

            var existing = await _unitOfWork.Repository<ProductPromotion>().FindAsync(pp => pp.PromotionId == id);
            foreach (var pp in existing)
                _unitOfWork.Repository<ProductPromotion>().Delete(pp);

            _unitOfWork.Repository<Promotion>().Delete(promotion);
            await _unitOfWork.CompleteAsync();
            return true;
        }
    }
}
