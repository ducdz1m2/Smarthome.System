using Smarthome.Domain.Specifications;
using System.Linq.Expressions;

namespace Smarthome.Domain.Interfaces;

public interface IGenericRepository<T> where T : class
{
    // Lấy theo ID
    Task<T?> GetByIdAsync(int id);

    // Lấy tất cả
    Task<IEnumerable<T>> GetAllAsync();
    Task<IEnumerable<T>> GetAllAsync(params Expression<Func<T, object>>[] includes);
    // Tìm kiếm linh hoạt (Dùng cho lọc sản phẩm, tìm kiếm...)
    Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate);

    // Thêm mới
    Task AddAsync(T entity);

    // Cập nhật
    void Update(T entity);

    // Xóa
    void Delete(T entity);

    // Đếm số lượng
    Task<int> CountAsync(Expression<Func<T, bool>> predicate);
    Task<int> CountAsync(ISpecification<T> spec);
    Task<T?> GetEntityWithSpecAsync(ISpecification<T> spec);
    Task<IEnumerable<T>> ListAsync(ISpecification<T> spec);
    Task<IEnumerable<T>> ListAllAsync();
    Task<T?> FirstOrDefaultAsync(ISpecification<T> spec);
}