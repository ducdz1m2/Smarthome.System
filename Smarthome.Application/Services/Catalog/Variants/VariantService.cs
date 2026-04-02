using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Smarthome.Application.DTOs.Catalog.Variants;
using Smarthome.Domain.Entities.Catalog;
using Smarthome.Domain.Entities.Catalog.Variants;
using Smarthome.Domain.Interfaces;

namespace Smarthome.Application.Services.Catalog.Variants;

public class VariantService : IVariantService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<VariantService> _logger;

    public VariantService(IUnitOfWork unitOfWork, ILogger<VariantService> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    #region Variant Attribute Management

    public async Task<IEnumerable<VariantAttributeDto>> GetAllAttributesAsync()
    {
        var attributes = await _unitOfWork.Repository<VariantAttribute>()
            .GetAllAsync(a => a.Values);

        return attributes.Select(a => new VariantAttributeDto
        {
            Id = a.Id,
            Name = a.Name,
            DisplayName = a.DisplayName,
            SortOrder = a.SortOrder,
            Values = a.Values?.Select(v => new VariantValueDto
            {
                Id = v.Id,
                Value = v.Value,
                DisplayValue = v.DisplayValue,
                SortOrder = v.SortOrder,
                VariantAttributeId = v.VariantAttributeId,
                AttributeName = a.Name
            }).ToList() ?? new List<VariantValueDto>()
        });
    }

    public async Task<VariantAttributeDto?> GetAttributeByIdAsync(int id)
    {
        var attribute = await _unitOfWork.Repository<VariantAttribute>()
            .GetByIdAsync(id);

        if (attribute == null) return null;

        var values = await _unitOfWork.Repository<VariantValue>()
            .FindAsync(v => v.VariantAttributeId == id);

        return new VariantAttributeDto
        {
            Id = attribute.Id,
            Name = attribute.Name,
            DisplayName = attribute.DisplayName,
            SortOrder = attribute.SortOrder,
            Values = values.Select(v => new VariantValueDto
            {
                Id = v.Id,
                Value = v.Value,
                DisplayValue = v.DisplayValue,
                SortOrder = v.SortOrder,
                VariantAttributeId = v.VariantAttributeId,
                AttributeName = attribute.Name
            }).ToList()
        };
    }

    public async Task<VariantAttributeDto> CreateAttributeAsync(CreateVariantAttributeDto dto)
    {
        var attribute = new VariantAttribute
        {
            Name = dto.Name,
            DisplayName = dto.DisplayName,
            SortOrder = dto.SortOrder
        };

        await _unitOfWork.Repository<VariantAttribute>().AddAsync(attribute);
        await _unitOfWork.CompleteAsync();

        return new VariantAttributeDto
        {
            Id = attribute.Id,
            Name = attribute.Name,
            DisplayName = attribute.DisplayName,
            SortOrder = attribute.SortOrder,
            Values = new List<VariantValueDto>()
        };
    }

    public async Task<bool> UpdateAttributeAsync(int id, UpdateVariantAttributeDto dto)
    {
        var attribute = await _unitOfWork.Repository<VariantAttribute>().GetByIdAsync(id);
        if (attribute == null) return false;

        attribute.Name = dto.Name;
        attribute.DisplayName = dto.DisplayName;
        attribute.SortOrder = dto.SortOrder;
        attribute.UpdatedDate = DateTime.Now;

        _unitOfWork.Repository<VariantAttribute>().Update(attribute);
        await _unitOfWork.CompleteAsync();
        return true;
    }

    public async Task<bool> DeleteAttributeAsync(int id)
    {
        var attribute = await _unitOfWork.Repository<VariantAttribute>().GetByIdAsync(id);
        if (attribute == null) return false;

        // Check if attribute has values
        var values = await _unitOfWork.Repository<VariantValue>()
            .FindAsync(v => v.VariantAttributeId == id);
        if (values.Any())
        {
            throw new InvalidOperationException("Cannot delete attribute that has values. Delete values first.");
        }

        _unitOfWork.Repository<VariantAttribute>().Delete(attribute);
        await _unitOfWork.CompleteAsync();
        return true;
    }

    #endregion

    #region Variant Value Management

    public async Task<IEnumerable<VariantValueDto>> GetValuesByAttributeIdAsync(int attributeId)
    {
        var values = await _unitOfWork.Repository<VariantValue>()
            .FindAsync(v => v.VariantAttributeId == attributeId);

        var attribute = await _unitOfWork.Repository<VariantAttribute>().GetByIdAsync(attributeId);

        return values.Select(v => new VariantValueDto
        {
            Id = v.Id,
            Value = v.Value,
            DisplayValue = v.DisplayValue,
            SortOrder = v.SortOrder,
            VariantAttributeId = v.VariantAttributeId,
            AttributeName = attribute?.Name
        });
    }

    public async Task<VariantValueDto?> GetValueByIdAsync(int id)
    {
        var value = await _unitOfWork.Repository<VariantValue>().GetByIdAsync(id);
        if (value == null) return null;

        var attribute = await _unitOfWork.Repository<VariantAttribute>().GetByIdAsync(value.VariantAttributeId);

        return new VariantValueDto
        {
            Id = value.Id,
            Value = value.Value,
            DisplayValue = value.DisplayValue,
            SortOrder = value.SortOrder,
            VariantAttributeId = value.VariantAttributeId,
            AttributeName = attribute?.Name
        };
    }

    public async Task<VariantValueDto> CreateValueAsync(CreateVariantValueDto dto)
    {
        // Verify attribute exists
        var attribute = await _unitOfWork.Repository<VariantAttribute>().GetByIdAsync(dto.VariantAttributeId);
        if (attribute == null)
            throw new InvalidOperationException($"Variant attribute with ID {dto.VariantAttributeId} not found");

        var value = new VariantValue
        {
            Value = dto.Value,
            DisplayValue = dto.DisplayValue,
            SortOrder = dto.SortOrder,
            VariantAttributeId = dto.VariantAttributeId
        };

        await _unitOfWork.Repository<VariantValue>().AddAsync(value);
        await _unitOfWork.CompleteAsync();

        return new VariantValueDto
        {
            Id = value.Id,
            Value = value.Value,
            DisplayValue = value.DisplayValue,
            SortOrder = value.SortOrder,
            VariantAttributeId = value.VariantAttributeId,
            AttributeName = attribute.Name
        };
    }

    public async Task<bool> UpdateValueAsync(int id, UpdateVariantValueDto dto)
    {
        var value = await _unitOfWork.Repository<VariantValue>().GetByIdAsync(id);
        if (value == null) return false;

        value.Value = dto.Value;
        value.DisplayValue = dto.DisplayValue;
        value.SortOrder = dto.SortOrder;
        value.UpdatedDate = DateTime.Now;

        _unitOfWork.Repository<VariantValue>().Update(value);
        await _unitOfWork.CompleteAsync();
        return true;
    }

    public async Task<bool> DeleteValueAsync(int id)
    {
        var value = await _unitOfWork.Repository<VariantValue>().GetByIdAsync(id);
        if (value == null) return false;

        // Check if value is used in any product variant
        var productVariantValues = await _unitOfWork.Repository<ProductVariantValue>()
            .FindAsync(pvv => pvv.VariantValueId == id);
        if (productVariantValues.Any())
        {
            throw new InvalidOperationException("Cannot delete value that is used in product variants.");
        }

        _unitOfWork.Repository<VariantValue>().Delete(value);
        await _unitOfWork.CompleteAsync();
        return true;
    }

    #endregion

    #region Product Variant Management

    public async Task<IEnumerable<ProductVariantDto>> GetVariantsByProductIdAsync(int productId)
    {
        var variants = await _unitOfWork.Repository<ProductVariant>()
            .FindAsync(pv => pv.ProductId == productId);

        var variantDtos = new List<ProductVariantDto>();

        foreach (var variant in variants)
        {
            var valueIds = await _unitOfWork.Repository<ProductVariantValue>()
                .FindAsync(pvv => pvv.ProductVariantId == variant.Id);

            var values = new List<VariantValueDto>();
            foreach (var pvv in valueIds)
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

            variantDtos.Add(new ProductVariantDto
            {
                Id = variant.Id,
                SKU = variant.SKU,
                VariantName = variant.VariantName,
                Price = variant.Price,
                CompareAtPrice = variant.CompareAtPrice,
                StockQuantity = variant.StockQuantity,
                IsActive = variant.IsActive,
                ImageUrl = variant.ImageUrl,
                SortOrder = variant.SortOrder,
                ProductId = variant.ProductId,
                SelectedValues = values
            });
        }

        return variantDtos;
    }

    public async Task<ProductVariantDto?> GetVariantByIdAsync(int id)
    {
        var variant = await _unitOfWork.Repository<ProductVariant>().GetByIdAsync(id);
        if (variant == null) return null;

        var valueIds = await _unitOfWork.Repository<ProductVariantValue>()
            .FindAsync(pvv => pvv.ProductVariantId == variant.Id);

        var values = new List<VariantValueDto>();
        foreach (var pvv in valueIds)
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

        return new ProductVariantDto
        {
            Id = variant.Id,
            SKU = variant.SKU,
            VariantName = variant.VariantName,
            Price = variant.Price,
            CompareAtPrice = variant.CompareAtPrice,
            StockQuantity = variant.StockQuantity,
            IsActive = variant.IsActive,
            ImageUrl = variant.ImageUrl,
            SortOrder = variant.SortOrder,
            ProductId = variant.ProductId,
            SelectedValues = values
        };
    }

    public async Task<ProductVariantDto?> GetVariantBySkuAsync(string sku)
    {
        var variants = await _unitOfWork.Repository<ProductVariant>()
            .FindAsync(pv => pv.SKU == sku);
        var variant = variants.FirstOrDefault();

        if (variant == null) return null;

        return await GetVariantByIdAsync(variant.Id);
    }

    public async Task<ProductVariantDto> CreateProductVariantAsync(CreateProductVariantDto dto)
    {
        // Verify product exists
        var product = await _unitOfWork.Repository<Product>().GetByIdAsync(dto.ProductId);
        if (product == null)
            throw new InvalidOperationException($"Product with ID {dto.ProductId} not found");

        // Check SKU uniqueness
        var existingSku = await _unitOfWork.Repository<ProductVariant>()
            .FindAsync(pv => pv.SKU == dto.SKU);
        if (existingSku.Any())
            throw new InvalidOperationException($"SKU '{dto.SKU}' already exists");

        // Validate variant values (optional now)
        List<string> valueNames = new();
        if (dto.VariantValueIds?.Any() == true)
        {
            var validValues = await ValidateVariantValuesAsync(dto.VariantValueIds);
            if (!validValues)
                throw new InvalidOperationException("One or more variant values are invalid");

            // Generate variant name from values
            foreach (var valueId in dto.VariantValueIds)
            {
                var value = await _unitOfWork.Repository<VariantValue>().GetByIdAsync(valueId);
                if (value != null)
                {
                    var attribute = await _unitOfWork.Repository<VariantAttribute>().GetByIdAsync(value.VariantAttributeId);
                    valueNames.Add($"{attribute?.DisplayName ?? attribute?.Name}: {value.DisplayValue ?? value.Value}");
                }
            }
        }

        var variantName = dto.VariantName ?? (valueNames.Any() ? string.Join(" | ", valueNames) : dto.SKU);

        var variant = new ProductVariant
        {
            SKU = dto.SKU,
            VariantName = variantName,
            Price = dto.Price,
            CompareAtPrice = dto.CompareAtPrice,
            StockQuantity = dto.StockQuantity,
            IsActive = true,
            ImageUrl = dto.ImageUrl,
            SortOrder = dto.SortOrder,
            ProductId = dto.ProductId
        };

        await _unitOfWork.Repository<ProductVariant>().AddAsync(variant);

        // Save to get the variant.Id
        await _unitOfWork.CompleteAsync();

        // Add variant values if provided
        if (dto.VariantValueIds?.Any() == true)
        {
            foreach (var valueId in dto.VariantValueIds)
            {
                var productVariantValue = new ProductVariantValue
                {
                    ProductVariantId = variant.Id,
                    VariantValueId = valueId
                };
                await _unitOfWork.Repository<ProductVariantValue>().AddAsync(productVariantValue);
            }
            await _unitOfWork.CompleteAsync();
        }

        // Update product to indicate it has variants
        product.HasVariants = true;
        _unitOfWork.Repository<Product>().Update(product);
        await _unitOfWork.CompleteAsync();

        return new ProductVariantDto
        {
            Id = variant.Id,
            SKU = variant.SKU,
            VariantName = variant.VariantName,
            Price = variant.Price,
            CompareAtPrice = variant.CompareAtPrice,
            StockQuantity = variant.StockQuantity,
            IsActive = variant.IsActive,
            ImageUrl = variant.ImageUrl,
            SortOrder = variant.SortOrder,
            ProductId = variant.ProductId
        };
    }

    public async Task<bool> UpdateProductVariantAsync(int id, UpdateProductVariantDto dto)
    {
        var variant = await _unitOfWork.Repository<ProductVariant>().GetByIdAsync(id);
        if (variant == null) return false;

        variant.VariantName = dto.VariantName;
        variant.Price = dto.Price;
        variant.CompareAtPrice = dto.CompareAtPrice;
        variant.StockQuantity = dto.StockQuantity;
        variant.IsActive = dto.IsActive;
        variant.ImageUrl = dto.ImageUrl;
        variant.SortOrder = dto.SortOrder;
        variant.UpdatedDate = DateTime.Now;

        _unitOfWork.Repository<ProductVariant>().Update(variant);

        // Update variant values if provided
        if (dto.VariantValueIds?.Any() == true)
        {
            // Remove existing values
            var existingValues = await _unitOfWork.Repository<ProductVariantValue>()
                .FindAsync(pvv => pvv.ProductVariantId == id);
            foreach (var existing in existingValues)
            {
                _unitOfWork.Repository<ProductVariantValue>().Delete(existing);
            }

            // Add new values
            foreach (var valueId in dto.VariantValueIds)
            {
                var productVariantValue = new ProductVariantValue
                {
                    ProductVariantId = id,
                    VariantValueId = valueId
                };
                await _unitOfWork.Repository<ProductVariantValue>().AddAsync(productVariantValue);
            }
        }

        await _unitOfWork.CompleteAsync();
        return true;
    }

    public async Task<bool> DeleteProductVariantAsync(int id)
    {
        var variant = await _unitOfWork.Repository<ProductVariant>().GetByIdAsync(id);
        if (variant == null) return false;

        // Remove variant values first
        var variantValues = await _unitOfWork.Repository<ProductVariantValue>()
            .FindAsync(pvv => pvv.ProductVariantId == id);
        foreach (var vv in variantValues)
        {
            _unitOfWork.Repository<ProductVariantValue>().Delete(vv);
        }

        _unitOfWork.Repository<ProductVariant>().Delete(variant);

        // Check if product still has other variants
        var remainingVariants = await _unitOfWork.Repository<ProductVariant>()
            .FindAsync(pv => pv.ProductId == variant.ProductId && pv.Id != id);
        if (!remainingVariants.Any())
        {
            var product = await _unitOfWork.Repository<Product>().GetByIdAsync(variant.ProductId);
            if (product != null)
            {
                product.HasVariants = false;
                _unitOfWork.Repository<Product>().Update(product);
            }
        }

        await _unitOfWork.CompleteAsync();
        return true;
    }

    public async Task<bool> ToggleVariantStatusAsync(int id)
    {
        var variant = await _unitOfWork.Repository<ProductVariant>().GetByIdAsync(id);
        if (variant == null) return false;

        variant.IsActive = !variant.IsActive;
        variant.UpdatedDate = DateTime.Now;

        _unitOfWork.Repository<ProductVariant>().Update(variant);
        await _unitOfWork.CompleteAsync();
        return true;
    }

    #endregion

    #region Utility Methods

    public async Task<bool> ValidateVariantValuesAsync(List<int> valueIds)
    {
        if (valueIds?.Any() != true) return false;

        foreach (var valueId in valueIds)
        {
            var value = await _unitOfWork.Repository<VariantValue>().GetByIdAsync(valueId);
            if (value == null) return false;
        }

        return true;
    }

    public async Task<decimal?> GetVariantPriceAsync(int variantId)
    {
        var variant = await _unitOfWork.Repository<ProductVariant>().GetByIdAsync(variantId);
        return variant?.Price;
    }

    #endregion
}
