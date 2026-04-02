using Microsoft.Extensions.Configuration;
using Smarthome.Application.DTOs.Inventory;
using Smarthome.Domain.Entities.Catalog;
using Smarthome.Domain.Entities.Inventory;
using Smarthome.Domain.Enums;
using Smarthome.Domain.Interfaces;

using Smarthome.Domain.Specifications;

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
            var spec = new InventoryLogSpecification(productId);
            var logs = await _unitOfWork.Repository<InventoryLog>().ListAsync(spec);

            return logs.Select(log => new InventoryLogDto
                {
                    Id = log.Id,
                    ProductId = log.ProductId,
                    ProductName = log.Product?.Name ?? "",
                    ProductSku = log.Product?.SKU ?? "",
                    ChangeQuantity = log.ChangeQuantity,
                    Reason = log.Reason.ToString(),
                    Note = log.Note,
                    CreatedDate = log.CreatedDate
                });
        }

        public async Task<IEnumerable<StockEntryDto>> GetStockEntriesAsync()
        {
            var entries = await _unitOfWork.Repository<StockEntry>().GetAllAsync(e => e.Supplier, e => e.Details);
            var result = new List<StockEntryDto>();

            // Get all products once to avoid N+1
            var allProducts = (await _unitOfWork.Repository<Product>().GetAllAsync()).ToDictionary(p => p.Id);

            foreach (var entry in entries.OrderByDescending(e => e.EntryDate))
            {
                var detailDtos = new List<StockEntryDetailDto>();
                foreach (var d in entry.Details)
                {
                    var product = allProducts.GetValueOrDefault(d.ProductId);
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
                    SupplierName = entry.Supplier?.Name ?? "",
                    IsActive = entry.IsActive,
                    Details = detailDtos
                });
            }
            return result;
        }

        public async Task<StockEntryDto> CreateStockEntryAsync(CreateStockEntryDto dto)
        {
            var supplier = await _unitOfWork.Repository<Supplier>().GetByIdAsync(dto.SupplierId);
            if (supplier == null)
                throw new InvalidOperationException($"Không tìm thấy nhà cung cấp #{dto.SupplierId}");

            var entry = new StockEntry
            {
                SupplierId = dto.SupplierId,
                Note = dto.Note,
                EntryDate = DateTime.Now
            };

            await _unitOfWork.Repository<StockEntry>().AddAsync(entry);
            await _unitOfWork.CompleteAsync(); // Lưu để có entry.Id
            
            // Refresh entry để lấy ID từ DB
            var savedEntry = await _unitOfWork.Repository<StockEntry>().GetByIdAsync(entry.Id);
            var entryId = savedEntry?.Id ?? entry.Id;

            foreach (var detail in dto.Details)
            {
                var product = await _unitOfWork.Repository<Product>().GetByIdAsync(detail.ProductId);
                if (product == null)
                    throw new InvalidOperationException($"Không tìm thấy sản phẩm #{detail.ProductId}");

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
                product.StockQuantity += detail.Quantity;
                _unitOfWork.Repository<Product>().Update(product);

                // Create inventory log
                var log = new InventoryLog
                {
                    ProductId = detail.ProductId,
                    ChangeQuantity = detail.Quantity,
                    Reason = InventoryChangeReason.Import,
                    Note = $"Nhập kho từ phiếu #{entryId}. Ghi chú: {dto.Note}"
                };
                await _unitOfWork.Repository<InventoryLog>().AddAsync(log);
            }

            await _unitOfWork.CompleteAsync();

            return new StockEntryDto
            {
                Id = entry.Id,
                EntryDate = entry.EntryDate,
                Note = entry.Note,
                SupplierId = entry.SupplierId,
                SupplierName = supplier.Name,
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
            var products = await _unitOfWork.Repository<Product>().GetAllAsync(p => p.Category, p => p.Images);
            
            return products.Where(p => p.StockQuantity <= threshold)
                .Select(p => new LowStockProductDto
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
                Email = s.Email,
                Address = s.Address,
                IsActive = s.IsActive
            });
        }

        public async Task<SupplierDto> CreateSupplierAsync(CreateSupplierDto dto)
        {
            var supplier = new Supplier
            {
                Name = dto.Name,
                Phone = dto.Phone,
                Email = dto.Email,
                Address = dto.Address
            };

            await _unitOfWork.Repository<Supplier>().AddAsync(supplier);
            await _unitOfWork.CompleteAsync();

            return new SupplierDto
            {
                Id = supplier.Id,
                Name = supplier.Name,
                Phone = supplier.Phone,
                Email = supplier.Email,
                Address = supplier.Address
            };
        }

        public async Task<bool> ReportDamagedInventoryAsync(DamagedInventoryDto dto)
        {
            var product = await _unitOfWork.Repository<Product>().GetByIdAsync(dto.ProductId);
            if (product == null) return false;

            // Validate quantity
            if (dto.Quantity <= 0 || dto.Quantity > product.StockQuantity)
                throw new InvalidOperationException($"Số lượng hư hỏng không hợp lệ. Tồn kho hiện tại: {product.StockQuantity}");

            // Reduce stock
            product.StockQuantity -= dto.Quantity;
            _unitOfWork.Repository<Product>().Update(product);

            // Create inventory log for damaged items
            var log = new InventoryLog
            {
                ProductId = dto.ProductId,
                ChangeQuantity = -dto.Quantity, // Negative for reducing stock
                Reason = InventoryChangeReason.Damaged,
                Note = string.IsNullOrEmpty(dto.Note) 
                    ? $"Hàng hư hỏng (người báo cáo: {dto.ReportedBy ?? "Admin"})" 
                    : $"{dto.Note} (người báo cáo: {dto.ReportedBy ?? "Admin"})",
                CreatedDate = DateTime.Now
            };
            await _unitOfWork.Repository<InventoryLog>().AddAsync(log);

            await _unitOfWork.CompleteAsync();
            return true;
        }

        public async Task<InventoryDashboardDto> GetDashboardStatisticsAsync(int lowStockThreshold = 10)
        {
            var productsList = (await _unitOfWork.Repository<Product>().GetAllAsync()).ToList();

            var totalProducts = productsList.Count;
            var totalStockQuantity = productsList.Sum(p => p.StockQuantity);
            var lowStockCount = productsList.Count(p => p.StockQuantity <= lowStockThreshold && p.StockQuantity > 0);
            var outOfStockCount = productsList.Count(p => p.StockQuantity == 0);
            var totalInventoryValue = productsList.Sum(p => p.BasePrice * p.StockQuantity);

            // Get recent inventory movements (last 10)
            var recentLogs = (await _unitOfWork.Repository<InventoryLog>().GetAllAsync(l => l.Product))
                .OrderByDescending(l => l.CreatedDate)
                .Take(10)
                .ToList();

            var recentMovements = recentLogs.Select(log => new InventoryMovementDto
            {
                Date = log.CreatedDate,
                ProductName = log.Product?.Name ?? $"SP#{log.ProductId}",
                Reason = log.Reason.ToString(),
                ChangeQuantity = log.ChangeQuantity,
                Note = log.Note ?? string.Empty
            }).ToList();

            // Get low stock products
            var lowStockProducts = await GetLowStockProductsAsync(lowStockThreshold);

            return new InventoryDashboardDto
            {
                TotalProducts = totalProducts,
                TotalStockQuantity = totalStockQuantity,
                LowStockCount = lowStockCount,
                OutOfStockCount = outOfStockCount,
                TotalInventoryValue = totalInventoryValue,
                RecentMovements = recentMovements,
                LowStockProducts = lowStockProducts.ToList()
            };
        }
    }
}
