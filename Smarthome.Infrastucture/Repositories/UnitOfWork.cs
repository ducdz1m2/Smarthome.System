using Microsoft.EntityFrameworkCore;
using Smarthome.Domain.Entities.Catalog;
using Smarthome.Domain.Entities.Sales;
using Smarthome.Domain.Interfaces;
using Smarthome.Infrastucture.Data;
using System.Collections;

namespace Smarthome.Infrastucture.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;
        private Hashtable? _repositories;
        public UnitOfWork(AppDbContext context)
        {
            _context = context;
        }
        public IGenericRepository<TEntity> Repository<TEntity>() where TEntity : class
        {
            if (_repositories == null)
            {
                _repositories = new Hashtable();

            }
            var type = typeof(TEntity).Name;

            if (!_repositories.ContainsKey(type))
            {
                var repositoryType = typeof(GenericRepository<>);
                var repositoryInstance = Activator.CreateInstance(repositoryType.MakeGenericType(typeof(TEntity)), _context);
                _repositories.Add(type, repositoryInstance);
            }

            return (IGenericRepository<TEntity>)_repositories[type]!;
        }

        public async Task<int> CompleteAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public void Dispose()
        {
            _context.Dispose(); 
        }

        public bool HasChanges()
        {
            return _context.ChangeTracker.HasChanges();
        }

        

        public Task RollbackAsync()
        {
            foreach (var entry in _context.ChangeTracker.Entries())
            {
                switch (entry.State)
                {
                    case EntityState.Added:
                        entry.State = EntityState.Detached; // Xóa khỏi danh sách chờ thêm
                        break;
                    case EntityState.Modified:
                    case EntityState.Deleted:
                        entry.Reload(); // Tải lại dữ liệu gốc từ Database
                        break;
                }
            }
            return Task.CompletedTask;
        }
    }
}
