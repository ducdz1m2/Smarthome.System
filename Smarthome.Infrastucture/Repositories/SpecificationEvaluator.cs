using Microsoft.EntityFrameworkCore;
using Smarthome.Domain.Specifications;

namespace Smarthome.Infrastucture.Repositories
{
    public class SpecificationEvaluator<TEntity> where TEntity : class
    {
        public static IQueryable<TEntity> GetQuery(IQueryable<TEntity> inputQuery, ISpecification<TEntity> spec)
        {
            var query = inputQuery;

            // 1. Nếu có điều kiện lọc (Where)
            if (spec.Criteria != null)
            {
                query = query.Where(spec.Criteria);
            }

            // 2. Nếu có sắp xếp xuôi (OrderBy)
            if (spec.OrderBy != null)
            {
                query = query.OrderBy(spec.OrderBy);
            }

            // 3. Nếu có sắp xếp ngược (OrderByDescending)
            if (spec.OrderByDescending != null)
            {
                query = query.OrderByDescending(spec.OrderByDescending);
            }

            // 4. Quan trọng nhất: Lặp qua danh sách Includes để lôi các bảng liên quan về
            // Kỹ thuật Aggregate giúp nối chuỗi các lệnh .Include() lại với nhau
            query = spec.Includes.Aggregate(query, (current, include) => current.Include(include));

            // 5. Xử lý string includes cho nested navigation properties
            query = spec.IncludeStrings.Aggregate(query, (current, include) => current.Include(include));

            return query;
        }
    }
}