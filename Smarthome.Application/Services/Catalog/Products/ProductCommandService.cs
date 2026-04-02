using Microsoft.Extensions.Logging;
using Smarthome.Application.DTOs.Catalog;
using Smarthome.Domain.Entities.Catalog;
using Smarthome.Domain.Entities.Inventory;
using Smarthome.Domain.Enums;
using Smarthome.Domain.Interfaces;

namespace Smarthome.Application.Services.Catalog;

public class ProductCommandService : IProductCommandService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<ProductCommandService> _logger;

    public ProductCommandService(IUnitOfWork unitOfWork, ILogger<ProductCommandService> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<ProductDto> CreateProductAsync(CreateProductDto dto)
    {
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
            WarrantyMonths = dto.WarrantyMonths > 0 ? dto.WarrantyMonths : 12,
            RequiresInstallation = dto.RequiresInstallation,
            CreatedDate = DateTime.Now
        };

        await _unitOfWork.Repository<Product>().AddAsync(product);
        await _unitOfWork.CompleteAsync();

        if (dto.AttributeValues?.Any() == true)
        {
            foreach (var attr in dto.AttributeValues)
            {
                var attributeValue = new ProductAttributeValue
                {
                    ProductId = product.Id,
                    AttributeId = attr.AttributeId,
                    Name = attr.Value
                };
                await _unitOfWork.Repository<ProductAttributeValue>().AddAsync(attributeValue);
            }
            await _unitOfWork.CompleteAsync();
        }

        if (dto.StockQuantity > 0)
        {
            await CreateInitialStockEntryAsync(product.Id, dto.StockQuantity, dto.BasePrice);
        }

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
            ImageUrl = ""
        };
    }

    private async Task CreateInitialStockEntryAsync(int productId, int quantity, decimal unitCost)
    {
        var entry = new StockEntry
        {
            Note = "Tồn kho khởi tạo khi tạo sản phẩm mới",
            EntryDate = DateTime.Now
        };
        await _unitOfWork.Repository<StockEntry>().AddAsync(entry);
        await _unitOfWork.CompleteAsync();

        var detail = new StockEntryDetail
        {
            StockEntryId = entry.Id,
            ProductId = productId,
            Quantity = quantity,
            UnitCost = unitCost
        };
        await _unitOfWork.Repository<StockEntryDetail>().AddAsync(detail);

        var log = new InventoryLog
        {
            ProductId = productId,
            ChangeQuantity = quantity,
            Reason = InventoryChangeReason.Import,
            Note = $"Nhập kho khởi tạo từ phiếu #{entry.Id} khi tạo sản phẩm mới"
        };
        await _unitOfWork.Repository<InventoryLog>().AddAsync(log);

        await _unitOfWork.CompleteAsync();
    }

    public async Task<bool> UpdateProductAsync(int id, UpdateProductDto dto)
    {
        var product = await _unitOfWork.Repository<Product>().GetByIdAsync(id);
        if (product == null) return false;

        var existing = await _unitOfWork.Repository<Product>().FindAsync(p => p.SKU == dto.SKU && p.Id != id);
        if (existing.Any())
            throw new InvalidOperationException($"SKU '{dto.SKU}' already exists");

        var category = await _unitOfWork.Repository<Category>().GetByIdAsync(dto.CategoryId);
        if (category == null)
            throw new InvalidOperationException($"Category with ID {dto.CategoryId} does not exist");

        var brand = await _unitOfWork.Repository<Brand>().GetByIdAsync(dto.BrandId);
        if (brand == null)
            throw new InvalidOperationException($"Brand with ID {dto.BrandId} does not exist");

        product.Name = dto.Name;
        product.SKU = dto.SKU;
        product.Description = dto.Description;
        product.BasePrice = dto.BasePrice;
        product.CategoryId = dto.CategoryId;
        product.BrandId = dto.BrandId;
        product.WarrantyMonths = dto.WarrantyMonths > 0 ? dto.WarrantyMonths : 12;
        product.RequiresInstallation = dto.RequiresInstallation;
        product.UpdatedDate = DateTime.Now;

        _unitOfWork.Repository<Product>().Update(product);
        await _unitOfWork.CompleteAsync();

        if (dto.AttributeValues != null)
        {
            var existingAttributes = await _unitOfWork.Repository<ProductAttributeValue>()
                .FindAsync(av => av.ProductId == id);

            var incomingIds = dto.AttributeValues.Where(a => a.Id.HasValue).Select(a => a.Id!.Value).ToList();
            var toDelete = existingAttributes.Where(ea => !incomingIds.Contains(ea.Id)).ToList();
            foreach (var attr in toDelete)
            {
                _unitOfWork.Repository<ProductAttributeValue>().Delete(attr);
            }

            foreach (var attrDto in dto.AttributeValues)
            {
                if (attrDto.Id.HasValue)
                {
                    var existingAttr = existingAttributes.FirstOrDefault(a => a.Id == attrDto.Id.Value);
                    if (existingAttr != null)
                    {
                        existingAttr.AttributeId = attrDto.AttributeId;
                        existingAttr.Name = attrDto.Value;
                        _unitOfWork.Repository<ProductAttributeValue>().Update(existingAttr);
                    }
                }
                else
                {
                    var newAttr = new ProductAttributeValue
                    {
                        ProductId = id,
                        AttributeId = attrDto.AttributeId,
                        Name = attrDto.Value
                    };
                    await _unitOfWork.Repository<ProductAttributeValue>().AddAsync(newAttr);
                }
            }

            await _unitOfWork.CompleteAsync();
        }

        return true;
    }

    public async Task<bool> DeleteProductAsync(int id)
    {
        var product = await _unitOfWork.Repository<Product>().GetByIdAsync(id);
        if (product == null) return false;

        product.IsActive = false;
        product.UpdatedDate = DateTime.Now;
        _unitOfWork.Repository<Product>().Update(product);
        await _unitOfWork.CompleteAsync();
        return true;
    }

    public async Task<bool> ActivateProductAsync(int id)
    {
        var product = await _unitOfWork.Repository<Product>().GetByIdAsync(id);
        if (product == null) return false;

        product.IsActive = true;
        product.UpdatedDate = DateTime.Now;
        _unitOfWork.Repository<Product>().Update(product);
        await _unitOfWork.CompleteAsync();
        return true;
    }

    public async Task CreateSampleDataAsync()
    {
        await Task.CompletedTask;
    }
}
