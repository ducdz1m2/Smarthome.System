using Smarthome.Application.DTOs.Catalog;
using Smarthome.Domain.Entities.Catalog;
using Smarthome.Domain.Entities.Identity;
using Smarthome.Domain.Entities.Sales;
using Smarthome.Domain.Enums;
using Smarthome.Domain.Interfaces;

namespace Smarthome.Application.Services.Catalog
{
    public interface IReviewService
    {
        Task<ProductComment> CreateReviewAsync(int userId, CreateReviewDto dto);
        Task<IEnumerable<MyReviewDto>> GetMyReviewsAsync(int userId);
        Task<ProductComment> ReplyToReviewAsync(int adminUserId, ReviewReplyDto dto);
        Task<PagedResult<ReviewListDto>> GetAllReviewsAsync(int pageIndex, int pageSize, int? productId, int? userId);
        Task<bool> DeleteReviewAsync(int reviewId);
        Task<bool> ToggleReviewVisibilityAsync(int reviewId);
    }

    public class ReviewService : IReviewService
    {
        private readonly IUnitOfWork _unitOfWork;

        public ReviewService(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

        public async Task<ProductComment> CreateReviewAsync(int userId, CreateReviewDto dto)
        {
            // Kiểm tra OrderItem thuộc về user này
            var orderItem = await _unitOfWork.Repository<OrderItem>().GetByIdAsync(dto.OrderItemId)
                ?? throw new InvalidOperationException("Không tìm thấy sản phẩm trong đơn hàng.");

            var order = await _unitOfWork.Repository<Order>().GetByIdAsync(orderItem.OrderId)
                ?? throw new InvalidOperationException("Không tìm thấy đơn hàng.");

            if (order.UserId != userId)
                throw new UnauthorizedAccessException("Bạn không có quyền đánh giá đơn hàng này.");

            if (order.Status != OrderStatus.Delivered)
                throw new InvalidOperationException("Chỉ có thể đánh giá sau khi đơn hàng đã giao thành công.");

            if (orderItem.ProductId != dto.ProductId)
                throw new InvalidOperationException("Sản phẩm không khớp với đơn hàng.");

            // Kiểm tra đã review chưa
            var existing = await _unitOfWork.Repository<ProductComment>()
                .FindAsync(c => c.OrderItemId == dto.OrderItemId);
            if (existing.Any())
                throw new InvalidOperationException("Bạn đã đánh giá sản phẩm này rồi.");

            if (dto.Rating < 1 || dto.Rating > 5)
                throw new InvalidOperationException("Điểm đánh giá phải từ 1 đến 5.");

            var comment = new ProductComment
            {
                ProductId = dto.ProductId,
                UserId = userId,
                OrderItemId = dto.OrderItemId,
                Rating = dto.Rating,
                Content = dto.Content.Trim(),
                CreatedDate = DateTime.Now
            };

            await _unitOfWork.Repository<ProductComment>().AddAsync(comment);
            await _unitOfWork.CompleteAsync();
            return comment;
        }

        public async Task<IEnumerable<MyReviewDto>> GetMyReviewsAsync(int userId)
        {
            var comments = await _unitOfWork.Repository<ProductComment>()
                .FindAsync(c => c.UserId == userId);

            if (!comments.Any()) return Enumerable.Empty<MyReviewDto>();

            var productIds = comments.Select(c => c.ProductId).Distinct().ToList();
            var products = (await _unitOfWork.Repository<Product>().FindAsync(p => productIds.Contains(p.Id)))
                .ToDictionary(p => p.Id);

            return comments.OrderByDescending(c => c.CreatedDate).Select(c =>
            {
                products.TryGetValue(c.ProductId, out var product);
                return new MyReviewDto
                {
                    Id = c.Id,
                    Content = c.Content,
                    Rating = c.Rating,
                    CreatedDate = c.CreatedDate,
                    Reply = c.Reply,
                    ReplyDate = c.ReplyDate,
                    ProductId = c.ProductId,
                    ProductName = product?.Name ?? "Sản phẩm không tồn tại",
                    ProductImageUrl = product?.Images?.FirstOrDefault(i => i.IsDefault)?.ImageUrl
                        ?? product?.Images?.FirstOrDefault()?.ImageUrl ?? ""
                };
            });
        }

        public async Task<ProductComment> ReplyToReviewAsync(int adminUserId, ReviewReplyDto dto)
        {
            var comment = await _unitOfWork.Repository<ProductComment>().GetByIdAsync(dto.ReviewId)
                ?? throw new InvalidOperationException("Không tìm thấy đánh giá.");

            comment.Reply = dto.Reply.Trim();
            comment.ReplyDate = DateTime.Now;
            comment.ReplyByUserId = adminUserId;

            _unitOfWork.Repository<ProductComment>().Update(comment);
            await _unitOfWork.CompleteAsync();
            return comment;
        }

        public async Task<PagedResult<ReviewListDto>> GetAllReviewsAsync(int pageIndex, int pageSize, int? productId, int? userId)
        {
            var query = await _unitOfWork.Repository<ProductComment>().ListAllAsync();

            if (productId.HasValue)
                query = query.Where(c => c.ProductId == productId.Value);
            if (userId.HasValue)
                query = query.Where(c => c.UserId == userId.Value);

            var totalCount = query.Count();
            var comments = query.OrderByDescending(c => c.CreatedDate)
                .Skip((pageIndex - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            if (!comments.Any())
                return new PagedResult<ReviewListDto> { Items = new List<ReviewListDto>(), TotalCount = 0, PageIndex = pageIndex, PageSize = pageSize };

            var userIds = comments.Select(c => c.UserId).Distinct().ToList();
            var users = (await _unitOfWork.Repository<AppUser>().FindAsync(u => userIds.Contains(u.Id)))
                .ToDictionary(u => u.Id);

            var productIds = comments.Select(c => c.ProductId).Distinct().ToList();
            var products = (await _unitOfWork.Repository<Product>().FindAsync(p => productIds.Contains(p.Id)))
                .ToDictionary(p => p.Id);

            var items = comments.Select(c =>
            {
                users.TryGetValue(c.UserId, out var user);
                products.TryGetValue(c.ProductId, out var product);
                return new ReviewListDto
                {
                    Id = c.Id,
                    Content = c.Content,
                    Rating = c.Rating,
                    CreatedDate = c.CreatedDate,
                    Reply = c.Reply,
                    ReplyDate = c.ReplyDate,
                    UserId = c.UserId,
                    UserName = user?.FullName ?? $"User #{c.UserId}",
                    ProductId = c.ProductId,
                    ProductName = product?.Name ?? "Sản phẩm không tồn tại",
                    ProductImageUrl = product?.Images?.FirstOrDefault(i => i.IsDefault)?.ImageUrl
                        ?? product?.Images?.FirstOrDefault()?.ImageUrl ?? "",
                    IsHidden = false
                };
            }).ToList();

            return new PagedResult<ReviewListDto>
            {
                Items = items,
                TotalCount = totalCount,
                PageIndex = pageIndex,
                PageSize = pageSize
            };
        }

        public async Task<bool> DeleteReviewAsync(int reviewId)
        {
            var comment = await _unitOfWork.Repository<ProductComment>().GetByIdAsync(reviewId);
            if (comment == null) return false;

            _unitOfWork.Repository<ProductComment>().Delete(comment);
            await _unitOfWork.CompleteAsync();
            return true;
        }

        public async Task<bool> ToggleReviewVisibilityAsync(int reviewId)
        {
            // Tạm thời xóa review thay vì ẩn (vì chưa có field IsHidden)
            return await DeleteReviewAsync(reviewId);
        }
    }
}
