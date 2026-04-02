using Microsoft.EntityFrameworkCore;
using Smarthome.Application.DTOs.Catalog;
using Smarthome.Domain.Entities.Catalog;
using Smarthome.Domain.Interfaces;

namespace Smarthome.Application.Services.Catalog
{
    public class ProductAttributeService : IProductAttributeService
    {
        private readonly IUnitOfWork _unitOfWork;

        public ProductAttributeService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<ProductAttributeDto>> GetAllAsync()
        {
            var attributes = await _unitOfWork.Repository<ProductAttribute>().ListAllAsync();
            return attributes.Select(a => new ProductAttributeDto
            {
                Id = a.Id,
                Name = a.Name
            });
        }

        public async Task<ProductAttributeDto?> GetByIdAsync(int id)
        {
            var attribute = await _unitOfWork.Repository<ProductAttribute>().GetByIdAsync(id);
            if (attribute == null) return null;

            return new ProductAttributeDto
            {
                Id = attribute.Id,
                Name = attribute.Name
            };
        }

        public async Task<ProductAttributeDto> CreateAsync(CreateProductAttributeDto dto)
        {
            // Check for duplicate name
            var existing = await _unitOfWork.Repository<ProductAttribute>()
                .FindAsync(a => a.Name.ToLower() == dto.Name.ToLower());
            
            if (existing.Any())
                throw new InvalidOperationException($"Thuộc tính '{dto.Name}' đã tồn tại");

            var attribute = new ProductAttribute
            {
                Name = dto.Name
            };

            await _unitOfWork.Repository<ProductAttribute>().AddAsync(attribute);
            await _unitOfWork.CompleteAsync();

            return new ProductAttributeDto
            {
                Id = attribute.Id,
                Name = attribute.Name
            };
        }

        public async Task<bool> UpdateAsync(int id, UpdateProductAttributeDto dto)
        {
            var attribute = await _unitOfWork.Repository<ProductAttribute>().GetByIdAsync(id);
            if (attribute == null) return false;

            // Check for duplicate name (exclude current)
            var existing = await _unitOfWork.Repository<ProductAttribute>()
                .FindAsync(a => a.Name.ToLower() == dto.Name.ToLower() && a.Id != id);
            
            if (existing.Any())
                throw new InvalidOperationException($"Thuộc tính '{dto.Name}' đã tồn tại");

            attribute.Name = dto.Name;
            _unitOfWork.Repository<ProductAttribute>().Update(attribute);
            await _unitOfWork.CompleteAsync();

            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var attribute = await _unitOfWork.Repository<ProductAttribute>().GetByIdAsync(id);
            if (attribute == null) return false;

            // Check if attribute is being used by any product
            var values = await _unitOfWork.Repository<ProductAttributeValue>()
                .FindAsync(v => v.AttributeId == id);
            
            if (values.Any())
            {
                // Delete all attribute values first
                foreach (var value in values)
                {
                    _unitOfWork.Repository<ProductAttributeValue>().Delete(value);
                }
            }

            _unitOfWork.Repository<ProductAttribute>().Delete(attribute);
            await _unitOfWork.CompleteAsync();

            return true;
        }
    }
}
