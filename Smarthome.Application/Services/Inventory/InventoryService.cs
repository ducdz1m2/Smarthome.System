using Microsoft.Extensions.Configuration;
using Smarthome.Application.DTOs.Inventory;
using Smarthome.Domain.Entities.Catalog;
using Smarthome.Domain.Entities.Inventory;
using Smarthome.Domain.Enums;
using Smarthome.Domain.Interfaces;

namespace Smarthome.Application.Services.Inventory
{
    public class InventoryService : IInventoryService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IConfiguration _config;

        public InventoryService(IUnitOfWork unitOfWork, IConfiguration config)
        {
            _unitOfWork = unitOfWork;
            _config = config;
        }

        private string BuildImageUrl(string? fileName)
        {
            var baseUrl = _config["ImageServerUrl"] ?? "";
            return string.IsNullOrEmpty(fileName)
                ? ""
                : baseUrl.TrimEnd('/') + fileName;
        }

        public async Task<IEnumerable<InventoryLogDto>> GetInventoryLogsAsync(int? productId = null)
        {
            var logs = productId.HasValue
                ? await _unitOfWork.Repository<InventoryLog>().FindAsync(l => l.ProductId == productId)
                : await _unitOfWork.Repository<InventoryLog>().GetAllAsync();

            var result = new List<InventoryLogDto>();
            foreach (var log in logs.OrderByDescending(l => l.CreatedDate))
            {
                var product = await _unitOfWork.Repository<Product>().GetByIdAsync(log.ProductId);
                result.Add(new InventoryLogDto
                {
                    Id = log.Id,
                    ProductId = log.ProductId,
                    ProductName = product?.Name ?? "",
                    ProductSku = product?.SKU ?? "",
                    ChangeQuantity = log.ChangeQuantity,
                    Reason = log.Reason.ToString(),
                    Note = log.Note,
                    CreatedDate = log.CreatedDate
                });
            }
            return result;
        }

        public async Task<IEnumerable<StockEntryDto>> GetStockEntriesAsync()
        {
            var entries = await _unitOfWork.Repository<StockEntry>().GetAllAsync();
            var result = new List<StockEntryDto>();

            foreach (var entry in entries.OrderByDescending(e => e.EntryDate))
            {
                var supplier = await _unitOfWork.Repository<Supplier>().GetByIdAsync(entry.SupplierId);
                var details = await _unitOfWork.Repository<StockEntryDetail>().FindAsync(d => d.StockEntryId == entry.Id);

                var detailDtos = new List<StockEntryDetailDto>();
                foreach (var d in details)
                {
                    var product = await _unitOfWork.Repository<Product>().GetByIdAsync(d.ProductId);
                    detailDtos.Add(new StockEntryDetailDto
                    {
                        ProductId = d.ProductId,
                        ProductName = product?.Name ?? "",
                        Quantity = d.Quantity,
                        UnitCost = d.UnitCost
                    });
                }

                result.Add(new StockEntryDto
                {
                    Id = entry.Id,
                    EntryDate = entry.EntryDate,
                    Note = entry.Note,
                    SupplierId = entry.SupplierId,
                    SupplierName = supplier?.Name ?? "",
                    Details = detailDtos
                });
            }
            return result;
        }

        public async Task<StockEntryDto> CreateStockEntryAsync(CreateStockEntryDto dto)
        {
            var entry = new StockEntry
            {
                SupplierId = dto.SupplierId,
                Note = dto.Note,
                EntryDate = DateTime.Now
            };

            await _unitOfWork.Repository<StockEntry>().AddAsync(entry);

            foreach (var detail in dto.Details)
            {
                // Add detail
                var entryDetail = new StockEntryDetail
                {
                    StockEntry = entry,
                    ProductId = detail.ProductId,
                    Quantity = detail.Quantity,
                    UnitCost = detail.UnitCost
                };
                await _unitOfWork.Repository<StockEntryDetail>().AddAsync(entryDetail);

                // Update product stock
                var product = await _unitOfWork.Repository<Product>().GetByIdAsync(detail.ProductId);
                if (product != null)
                {
                    product.StockQuantity += detail.Quantity;
                    _unitOfWork.Repository<Product>().Update(product);
                }

                // Create inventory log
                var log = new InventoryLog
                {
                    ProductId = detail.ProductId,
                    ChangeQuantity = detail.Quantity,
                    Reason = InventoryChangeReason.Import,
                    Note = $"Nhập kho từ phiếu #{entry.Id}"
                };
                await _unitOfWork.Repository<InventoryLog>().AddAsync(log);
            }

            await _unitOfWork.CompleteAsync();

            var supplier = await _unitOfWork.Repository<Supplier>().GetByIdAsync(dto.SupplierId);
            return new StockEntryDto
            {
                Id = entry.Id,
                EntryDate = entry.EntryDate,
                Note = entry.Note,
                SupplierId = entry.SupplierId,
                SupplierName = supplier?.Name ?? "",
                Details = dto.Details.Select(d => new StockEntryDetailDto
                {
                    ProductId = d.ProductId,
                    Quantity = d.Quantity,
                    UnitCost = d.UnitCost
                }).ToList()
            };
        }

        public async Task<bool> AdjustInventoryAsync(InventoryAdjustDto dto)
        {
            var product = await _unitOfWork.Repository<Product>().GetByIdAsync(dto.ProductId);
            if (product == null) return false;

            // Update stock
            product.StockQuantity += dto.Quantity;
            if (product.StockQuantity < 0)
                throw new InvalidOperationException("Số lượng tồn kho không thể âm");
            
            _unitOfWork.Repository<Product>().Update(product);

            // Create log
            var log = new InventoryLog
            {
                ProductId = dto.ProductId,
                ChangeQuantity = dto.Quantity,
                Reason = InventoryChangeReason.Adjustment,
                Note = dto.Note
            };
            await _unitOfWork.Repository<InventoryLog>().AddAsync(log);

            await _unitOfWork.CompleteAsync();
            return true;
        }

        public async Task<IEnumerable<LowStockProductDto>> GetLowStockProductsAsync(int threshold = 10)
        {
            var products = await _unitOfWork.Repository<Product>().FindAsync(p => p.StockQuantity <= threshold);
            
            return products.Select(p => new LowStockProductDto
            {
                Id = p.Id,
                Name = p.Name,
                SKU = p.SKU,
                StockQuantity = p.StockQuantity,
                CategoryName = p.Category?.Name ?? "",
                ImageUrl = BuildImageUrl(p.Images?.FirstOrDefault(i => i.IsDefault)?.ImageUrl 
                    ?? p.Images?.FirstOrDefault()?.ImageUrl)
            }).OrderBy(p => p.StockQuantity);
        }

        public async Task<IEnumerable<SupplierDto>> GetSuppliersAsync()
        {
            var suppliers = await _unitOfWork.Repository<Supplier>().GetAllAsync();
            return suppliers.Select(s => new SupplierDto
            {
                Id = s.Id,
                Name = s.Name,
                Phone = s.Phone,
                Address = s.Address
            });
        }

        public async Task<SupplierDto> CreateSupplierAsync(CreateSupplierDto dto)
        {
            var supplier = new Supplier
            {
                Name = dto.Name,
                Phone = dto.Phone,
                Address = dto.Address
            };

            await _unitOfWork.Repository<Supplier>().AddAsync(supplier);
            await _unitOfWork.CompleteAsync();

            return new SupplierDto
            {
                Id = supplier.Id,
                Name = supplier.Name,
                Phone = supplier.Phone,
                Address = supplier.Address
            };
        }
    }
}
