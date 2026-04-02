using Microsoft.Extensions.Configuration;
using Smarthome.Application.DTOs.Sales;
using Smarthome.Domain.Entities.Sales;
using Smarthome.Domain.Interfaces;
using Smarthome.Domain.Specifications;

namespace Smarthome.Application.Services.Sales
{
    public class CartService : ICartService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IConfiguration _config;

        public CartService(IUnitOfWork unitOfWork, IConfiguration config)
        {
            _unitOfWork = unitOfWork;
            _config = config;
        }

        private string BuildImageUrl(string? fileName)
        {
            var imageServer = _config["ImageServerUrl"] ?? "";
            return string.IsNullOrEmpty(fileName) ? imageServer + "placeholder.jpg" : imageServer + fileName;
        }

        public async Task<IEnumerable<CartItemDto>> GetCartAsync(int userId)
        {
            var spec = new CartByUserSpecification(userId);
            var items = await _unitOfWork.Repository<CartItem>().ListAsync(spec);
            return items.Select(MapToDto);
        }

        public async Task<CartItemDto> AddToCartAsync(int userId, AddToCartDto dto)
        {
            // Kiểm tra sản phẩm tồn tại và còn hàng
            var product = await _unitOfWork.Repository<Domain.Entities.Catalog.Product>().GetByIdAsync(dto.ProductId)
                ?? throw new InvalidOperationException("Sản phẩm không tồn tại.");

            if (product.StockQuantity <= 0)
                throw new InvalidOperationException($"Sản phẩm \"{product.Name}\" đã hết hàng.");

            // Nếu sản phẩm đã có trong giỏ thì tăng số lượng
            var existSpec = new CartItemByUserAndProductSpecification(userId, dto.ProductId);
            var existing = await _unitOfWork.Repository<CartItem>().FirstOrDefaultAsync(existSpec);

            var newQty = (existing?.Quantity ?? 0) + dto.Quantity;
            if (newQty > product.StockQuantity)
                throw new InvalidOperationException($"Sản phẩm \"{product.Name}\" chỉ còn {product.StockQuantity} sản phẩm trong kho.");

            if (existing != null)
            {
                existing.Quantity = newQty;
                existing.ProductVariantId = dto.ProductVariantId;
                _unitOfWork.Repository<CartItem>().Update(existing);
            }
            else
            {
                existing = new CartItem
                {
                    UserId = userId,
                    ProductId = dto.ProductId,
                    ProductVariantId = dto.ProductVariantId,
                    Quantity = dto.Quantity
                };
                await _unitOfWork.Repository<CartItem>().AddAsync(existing);
            }

            await _unitOfWork.CompleteAsync();

            // Load lại với Product để map DTO
            var spec = new CartByUserSpecification(userId);
            var items = await _unitOfWork.Repository<CartItem>().ListAsync(spec);
            var item = items.FirstOrDefault(i => i.ProductId == dto.ProductId && i.ProductVariantId == dto.ProductVariantId)
                ?? items.FirstOrDefault(i => i.ProductId == dto.ProductId)
                ?? existing;
            return MapToDto(item);
        }

        public async Task<CartItemDto> UpdateCartItemAsync(int userId, int cartItemId, UpdateCartItemDto dto)
        {
            var item = await _unitOfWork.Repository<CartItem>().GetByIdAsync(cartItemId)
                ?? throw new Exception("Không tìm thấy sản phẩm trong giỏ hàng.");

            if (item.UserId != userId)
                throw new UnauthorizedAccessException();

            // Kiểm tra tồn kho khi tăng số lượng
            var product = await _unitOfWork.Repository<Domain.Entities.Catalog.Product>().GetByIdAsync(item.ProductId);
            if (product != null && dto.Quantity > product.StockQuantity)
                throw new InvalidOperationException($"Sản phẩm \"{product.Name}\" chỉ còn {product.StockQuantity} sản phẩm trong kho.");

            item.Quantity = dto.Quantity;
            if (dto.ProductVariantId.HasValue)
                item.ProductVariantId = dto.ProductVariantId;
            _unitOfWork.Repository<CartItem>().Update(item);
            await _unitOfWork.CompleteAsync();

            var spec = new CartByUserSpecification(userId);
            var items = await _unitOfWork.Repository<CartItem>().ListAsync(spec);
            return MapToDto(items.First(i => i.Id == cartItemId));
        }

        public async Task<bool> RemoveCartItemAsync(int userId, int cartItemId)
        {
            var item = await _unitOfWork.Repository<CartItem>().GetByIdAsync(cartItemId)
                ?? throw new Exception("Không tìm thấy sản phẩm trong giỏ hàng.");

            if (item.UserId != userId)
                throw new UnauthorizedAccessException();

            _unitOfWork.Repository<CartItem>().Delete(item);
            await _unitOfWork.CompleteAsync();
            return true;
        }

        public async Task<bool> ClearCartAsync(int userId)
        {
            var spec = new CartByUserSpecification(userId);
            var items = await _unitOfWork.Repository<CartItem>().ListAsync(spec);
            foreach (var item in items)
                _unitOfWork.Repository<CartItem>().Delete(item);
            await _unitOfWork.CompleteAsync();
            return true;
        }

        private CartItemDto MapToDto(CartItem item) => new()
        {
            Id = item.Id,
            ProductId = item.ProductId,
            ProductVariantId = item.ProductVariantId,
            ProductName = item.Product?.Name ?? "",
            VariantName = item.ProductVariant?.VariantName,
            UnitPrice = item.ProductVariant?.Price ?? item.Product?.BasePrice ?? 0,
            ImageUrl = BuildImageUrl(item.ProductVariant?.ImageUrl
                       ?? item.Product?.Images?.FirstOrDefault(i => i.IsDefault)?.ImageUrl
                       ?? item.Product?.Images?.FirstOrDefault()?.ImageUrl),
            Quantity = item.Quantity,
            StockQuantity = item.ProductVariant?.StockQuantity ?? item.Product?.StockQuantity ?? 0
        };
    }
}
