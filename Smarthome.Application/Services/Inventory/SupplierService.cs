using Smarthome.Application.DTOs.Inventory;
using Smarthome.Domain.Entities.Catalog;
using Smarthome.Domain.Entities.Inventory;
using Smarthome.Domain.Enums;
using Smarthome.Domain.Interfaces;

namespace Smarthome.Application.Services.Inventory
{
    public class SupplierService : ISupplierService
    {
        private readonly IUnitOfWork _unitOfWork;

        public SupplierService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<SupplierDto>> GetSuppliersAsync()
        {
            var suppliers = await _unitOfWork.Repository<Supplier>().ListAllAsync();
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

        public async Task<SupplierDto?> GetSupplierByIdAsync(int id)
        {
            var supplier = await _unitOfWork.Repository<Supplier>().GetByIdAsync(id);
            if (supplier == null) return null;

            return new SupplierDto
            {
                Id = supplier.Id,
                Name = supplier.Name,
                Phone = supplier.Phone,
                Email = supplier.Email,
                Address = supplier.Address
            };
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

        public async Task<bool> UpdateSupplierAsync(int id, UpdateSupplierDto dto)
        {
            var supplier = await _unitOfWork.Repository<Supplier>().GetByIdAsync(id);
            if (supplier == null) return false;

            supplier.Name = dto.Name;
            supplier.Phone = dto.Phone;
            supplier.Email = dto.Email;
            supplier.Address = dto.Address;

            _unitOfWork.Repository<Supplier>().Update(supplier);
            await _unitOfWork.CompleteAsync();
            return true;
        }

        public async Task<bool> DeleteSupplierAsync(int id, string? reason = null)
        {
            var supplier = await _unitOfWork.Repository<Supplier>().GetByIdAsync(id);
            if (supplier == null) return false;

            // Vô hiệu hóa supplier
            supplier.IsActive = false;
            supplier.DeactivationReason = reason;
            supplier.DeactivatedAt = DateTime.UtcNow;
            _unitOfWork.Repository<Supplier>().Update(supplier);

            // Vô hiệu hóa tất cả phiếu nhập hàng và đóng băng tồn kho
            var stockEntries = await _unitOfWork.Repository<StockEntry>().GetAllAsync(se => se.Details);
            var supplierStockEntries = stockEntries.Where(se => se.SupplierId == id && se.IsActive).ToList();
            
            Console.WriteLine($"[DEBUG] Found {supplierStockEntries.Count} active stock entries for supplier {id}");
            
            // Lấy tất cả products để cập nhật
            var allProducts = await _unitOfWork.Repository<Product>().ListAllAsync();
            var productDict = allProducts.ToDictionary(p => p.Id);

            foreach (var entry in supplierStockEntries)
            {
                entry.IsActive = false;
                _unitOfWork.Repository<StockEntry>().Update(entry);

                Console.WriteLine($"[DEBUG] Processing entry #{entry.Id}, Details count: {entry.Details?.Count ?? 0}");

                // Đóng băng tồn kho từ các chi tiết phiếu nhập
                foreach (var detail in entry.Details)
                {
                    Console.WriteLine($"[DEBUG]  -> Detail: ProductId={detail.ProductId}, Qty={detail.Quantity}");
                    if (productDict.TryGetValue(detail.ProductId, out var product))
                    {
                        Console.WriteLine($"[DEBUG]  -> Before: Stock={product.StockQuantity}, Frozen={product.FrozenStockQuantity}");
                        product.StockQuantity -= detail.Quantity;
                        product.FrozenStockQuantity += detail.Quantity;
                        Console.WriteLine($"[DEBUG]  -> After: Stock={product.StockQuantity}, Frozen={product.FrozenStockQuantity}");
                        _unitOfWork.Repository<Product>().Update(product);

                        // Tạo log biến động kho - đóng băng
                        var log = new InventoryLog
                        {
                            ProductId = detail.ProductId,
                            ChangeQuantity = -detail.Quantity, // Âm vì trừ khỏi tồn kho khả dụng
                            Reason = InventoryChangeReason.SupplierDeactivated,
                            Note = $"Đóng băng tồn kho do nhà cung cấp '{supplier.Name}' bị vô hiệu hóa. Phiếu nhập #{entry.Id}. Lý do: {reason ?? "Không có"}",
                            CreatedDate = DateTime.UtcNow
                        };
                        await _unitOfWork.Repository<InventoryLog>().AddAsync(log);
                    }
                    else
                    {
                        Console.WriteLine($"[DEBUG]  -> Product {detail.ProductId} NOT FOUND!");
                    }
                }
            }

            await _unitOfWork.CompleteAsync();
            return true;
        }

        public async Task<bool> ActivateSupplierAsync(int id)
        {
            var supplier = await _unitOfWork.Repository<Supplier>().GetByIdAsync(id);
            if (supplier == null) return false;

            supplier.IsActive = true;
            supplier.DeactivationReason = null;
            supplier.DeactivatedAt = null;
            _unitOfWork.Repository<Supplier>().Update(supplier);

            // Kích hoạt lại phiếu nhập và giải phóng tồn kho
            var stockEntries = await _unitOfWork.Repository<StockEntry>().GetAllAsync(se => se.Details);
            var supplierStockEntries = stockEntries.Where(se => se.SupplierId == id && !se.IsActive).ToList();
            
            // Lấy tất cả products để cập nhật
            var allProducts = await _unitOfWork.Repository<Product>().ListAllAsync();
            var productDict = allProducts.ToDictionary(p => p.Id);

            foreach (var entry in supplierStockEntries)
            {
                entry.IsActive = true;
                _unitOfWork.Repository<StockEntry>().Update(entry);

                // Giải phóng tồn kho đóng băng
                foreach (var detail in entry.Details)
                {
                    if (productDict.TryGetValue(detail.ProductId, out var product))
                    {
                        product.StockQuantity += detail.Quantity;
                        product.FrozenStockQuantity -= detail.Quantity;
                        _unitOfWork.Repository<Product>().Update(product);

                        // Tạo log biến động kho - giải phóng
                        var log = new InventoryLog
                        {
                            ProductId = detail.ProductId,
                            ChangeQuantity = detail.Quantity, // Dương vì cộng vào tồn kho khả dụng
                            Reason = InventoryChangeReason.SupplierReactivated,
                            Note = $"Giải phóng tồn kho do nhà cung cấp '{supplier.Name}' được kích hoạt lại. Phiếu nhập #{entry.Id}",
                            CreatedDate = DateTime.UtcNow
                        };
                        await _unitOfWork.Repository<InventoryLog>().AddAsync(log);
                    }
                }
            }

            await _unitOfWork.CompleteAsync();
            return true;
        }
    }
}