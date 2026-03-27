using Microsoft.Extensions.Configuration;
using Smarthome.Application.DTOs.Promotions;
using Smarthome.Domain.Entities.Promotions;
using Smarthome.Domain.Interfaces;

namespace Smarthome.Application.Services.Promotions
{
    public class BannerService : IBannerService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IConfiguration _config;

        public BannerService(IUnitOfWork unitOfWork, IConfiguration config)
        {
            _unitOfWork = unitOfWork;
            _config = config;
        }

        private string BuildImageUrl(string? imageUrl)
        {
            var baseUrl = _config["ImageServerUrl"] ?? "";
            if (string.IsNullOrEmpty(imageUrl)) return "";
            if (imageUrl.StartsWith("http")) return imageUrl;
            return baseUrl.TrimEnd('/') + imageUrl;
        }

        public async Task<IEnumerable<BannerDto>> GetAllAsync()
        {
            var banners = await _unitOfWork.Repository<Banner>().GetAllAsync();
            return banners.Select(b => new BannerDto
            {
                Id = b.Id,
                Title = b.Title,
                Description = b.Description,
                ImageUrl = BuildImageUrl(b.ImageUrl),
                LinkUrl = b.LinkUrl,
                SortOrder = b.SortOrder,
                IsActive = b.IsActive,
                CreatedDate = b.CreatedDate
            }).OrderBy(b => b.SortOrder);
        }

        public async Task<IEnumerable<BannerDto>> GetActiveAsync()
        {
            var banners = await _unitOfWork.Repository<Banner>().FindAsync(b => b.IsActive);
            return banners.Select(b => new BannerDto
            {
                Id = b.Id,
                Title = b.Title,
                Description = b.Description,
                ImageUrl = BuildImageUrl(b.ImageUrl),
                LinkUrl = b.LinkUrl,
                SortOrder = b.SortOrder,
                IsActive = b.IsActive,
                CreatedDate = b.CreatedDate
            }).OrderBy(b => b.SortOrder);
        }

        public async Task<BannerDto?> GetByIdAsync(int id)
        {
            var banner = await _unitOfWork.Repository<Banner>().GetByIdAsync(id);
            if (banner == null) return null;

            return new BannerDto
            {
                Id = banner.Id,
                Title = banner.Title,
                Description = banner.Description,
                ImageUrl = BuildImageUrl(banner.ImageUrl),
                LinkUrl = banner.LinkUrl,
                SortOrder = banner.SortOrder,
                IsActive = banner.IsActive,
                CreatedDate = banner.CreatedDate
            };
        }

        public async Task<BannerDto> CreateAsync(CreateBannerDto dto)
        {
            var banner = new Banner
            {
                Title = dto.Title,
                Description = dto.Description,
                ImageUrl = dto.ImageUrl,
                LinkUrl = dto.LinkUrl,
                SortOrder = dto.SortOrder,
                IsActive = dto.IsActive,
                CreatedDate = DateTime.Now
            };

            await _unitOfWork.Repository<Banner>().AddAsync(banner);
            await _unitOfWork.CompleteAsync();

            return new BannerDto
            {
                Id = banner.Id,
                Title = banner.Title,
                Description = banner.Description,
                ImageUrl = banner.ImageUrl,
                LinkUrl = banner.LinkUrl,
                SortOrder = banner.SortOrder,
                IsActive = banner.IsActive,
                CreatedDate = banner.CreatedDate
            };
        }

        public async Task<bool> UpdateAsync(int id, UpdateBannerDto dto)
        {
            var banner = await _unitOfWork.Repository<Banner>().GetByIdAsync(id);
            if (banner == null) return false;

            banner.Title = dto.Title;
            banner.Description = dto.Description;
            banner.ImageUrl = dto.ImageUrl;
            banner.LinkUrl = dto.LinkUrl;
            banner.SortOrder = dto.SortOrder;
            banner.IsActive = dto.IsActive;
            banner.UpdatedDate = DateTime.Now;

            _unitOfWork.Repository<Banner>().Update(banner);
            await _unitOfWork.CompleteAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var banner = await _unitOfWork.Repository<Banner>().GetByIdAsync(id);
            if (banner == null) return false;

            _unitOfWork.Repository<Banner>().Delete(banner);
            await _unitOfWork.CompleteAsync();
            return true;
        }
    }
}
