using System.Linq.Expressions;

namespace Smarthome.Domain.Specifications
{
    public interface ISpecification<T>
    {
        int? Skip { get; }
        int? Take { get; }
        // Điều kiện lọc (Where) - có thể null nếu lấy tất cả
        Expression<Func<T, bool>>? Criteria { get; }

        // Danh sách các bảng cần Include - khởi tạo sẵn nên không cần null
        List<Expression<Func<T, object>>> Includes { get; }

        // Danh sách các include dạng string để hỗ trợ nested include
        List<string> IncludeStrings { get; }

        // Sắp xếp xuôi - có thể null
        Expression<Func<T, object>>? OrderBy { get; }

        // Sắp xếp ngược - có thể null
        Expression<Func<T, object>>? OrderByDescending { get; }
    }
}