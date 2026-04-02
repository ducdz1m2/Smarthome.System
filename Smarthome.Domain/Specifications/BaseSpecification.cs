using System.Linq.Expressions;

namespace Smarthome.Domain.Specifications
{
    public class BaseSpecification<T> : ISpecification<T>
    {
        public int? Skip { get; private set; }
        public int? Take { get; private set; }
        // Constructor dùng khi lấy tất cả (không truyền criteria)
        public BaseSpecification()
        {
        }

        // Constructor dùng khi có điều kiện lọc (ví dụ: p => p.Id == id)
        public BaseSpecification(Expression<Func<T, bool>>? criteria)
        {
            Criteria = criteria;
        }

        // Thực thi các thuộc tính từ Interface (nhớ có dấu ? để khớp kiểu)
        public Expression<Func<T, bool>>? Criteria { get; }

        public List<Expression<Func<T, object>>> Includes { get; } = new List<Expression<Func<T, object>>>();

        public List<string> IncludeStrings { get; } = new List<string>();

        public Expression<Func<T, object>>? OrderBy { get; private set; }

        public Expression<Func<T, object>>? OrderByDescending { get; private set; }

        // Hàm hỗ trợ để nạp thêm bảng liên quan (Category, Brand...)
        protected void AddInclude(Expression<Func<T, object>> includeExpression)
        {
            Includes.Add(includeExpression);
        }

        // Hàm hỗ trợ để nạp nested include dùng string
        protected void AddInclude(string includeString)
        {
            IncludeStrings.Add(includeString);
        }

        // Hàm hỗ trợ để sắp xếp tăng dần
        protected void ApplyOrderBy(Expression<Func<T, object>> orderByExpression)
        {
            OrderBy = orderByExpression;
        }

        // Hàm hỗ trợ để sắp xếp giảm dần
        protected void ApplyOrderByDescending(Expression<Func<T, object>> orderByDescExpression)
        {
            OrderByDescending = orderByDescExpression;
        }

        protected void ApplyPaging(int skip, int take)
        {
            Skip = skip;
            Take = take;
        }
    }
}