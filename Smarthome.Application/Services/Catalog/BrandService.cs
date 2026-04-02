using Smarthome.Application.DTOs.Catalog;
using Smarthome.Domain.Entities.Catalog;
using Smarthome.Domain.Interfaces;

namespace Smarthome.Application.Services.Catalog
{
    public class BrandService : IBrandService
    {
        private readonly IUnitOfWork _unitOfWork;

        public BrandService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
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

        public async Task<BrandDto?> GetBrandByIdAsync(int id)
        {
            var brand = await _unitOfWork.Repository<Brand>().GetByIdAsync(id);
            if (brand == null) return null;

            return new BrandDto
            {
                Id = brand.Id,
                Name = brand.Name,
                Description = brand.Description,
                LogoUrl = brand.LogoUrl
            };
        }

        public async Task<BrandDto> CreateBrandAsync(CreateBrandDto dto)
        {
            var brand = new Brand
            {
                Name = dto.Name,
                Description = dto.Description,
                LogoUrl = dto.LogoUrl,
                CreatedDate = DateTime.Now
            };

            await _unitOfWork.Repository<Brand>().AddAsync(brand);
            await _unitOfWork.CompleteAsync();

            return new BrandDto
            {
                Id = brand.Id,
                Name = brand.Name,
                Description = brand.Description,
                LogoUrl = brand.LogoUrl
            };
        }

        public async Task<bool> UpdateBrandAsync(int id, UpdateBrandDto dto)
        {
            var brand = await _unitOfWork.Repository<Brand>().GetByIdAsync(id);
            if (brand == null) return false;

            brand.Name = dto.Name;
            brand.Description = dto.Description;
            brand.LogoUrl = dto.LogoUrl;
            brand.UpdatedDate = DateTime.Now;

            _unitOfWork.Repository<Brand>().Update(brand);
            await _unitOfWork.CompleteAsync();
            return true;
        }

        public async Task<bool> DeleteBrandAsync(int id)
        {
            var brand = await _unitOfWork.Repository<Brand>().GetByIdAsync(id);
            if (brand == null) return false;

            // Soft delete: vô hiệu hóa thay vì xóa cứng
            brand.IsActive = false;
            brand.UpdatedDate = DateTime.Now;
            _unitOfWork.Repository<Brand>().Update(brand);
            await _unitOfWork.CompleteAsync();
            return true;
        }

        public async Task<bool> ActivateBrandAsync(int id)
        {
            var brand = await _unitOfWork.Repository<Brand>().GetByIdAsync(id);
            if (brand == null) return false;

            brand.IsActive = true;
            brand.UpdatedDate = DateTime.Now;
            _unitOfWork.Repository<Brand>().Update(brand);
            await _unitOfWork.CompleteAsync();
            return true;
        }
    }
}