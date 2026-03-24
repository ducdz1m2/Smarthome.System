using Smarthome.Domain.Entities.Catalog;
using Smarthome.Domain.Entities.Sales;

namespace Smarthome.Domain.Interfaces;

public interface IUnitOfWork : IDisposable
{
    
    IGenericRepository<TEntity> Repository<TEntity>() where TEntity : class;

    //  Các phương thức chốt sổ và quản lý giao dịch (Transaction)
    Task<int> CompleteAsync(); // Lưu thay đổi
    Task RollbackAsync();      // Hủy bỏ nếu có lỗi (Dành cho xử lý nâng cao)

    // Kiểm tra xem có thay đổi nào chưa được lưu không
    bool HasChanges();
}