using Smarthome.Domain.Entities.Sales;
using System.Linq.Expressions;

namespace Smarthome.Domain.Specifications;

public class WarrantyByUserSpecification : BaseSpecification<Warranty>
{
    public WarrantyByUserSpecification(int userId) : base(w => w.UserId == userId)
    {
        AddInclude(w => w.OrderItem);
        AddInclude(w => w.OrderItem.Product);
        AddInclude(w => w.OrderItem.Product.Images);
    }
}

public class WarrantyByIdSpecification : BaseSpecification<Warranty>
{
    public WarrantyByIdSpecification(int id, int userId) : base(w => w.Id == id && w.UserId == userId)
    {
        AddInclude(w => w.OrderItem);
        AddInclude(w => w.OrderItem.Product);
        AddInclude(w => w.OrderItem.Product.Images);
        AddInclude(w => w.Claims);
    }
}

public class WarrantyByIdAdminSpecification : BaseSpecification<Warranty>
{
    public WarrantyByIdAdminSpecification(int id) : base(w => w.Id == id)
    {
        AddInclude(w => w.OrderItem);
        AddInclude(w => w.OrderItem.Product);
        AddInclude(w => w.OrderItem.Product.Images);
        AddInclude(w => w.Claims);
    }
}

public class WarrantyClaimByUserSpecification : BaseSpecification<WarrantyClaim>
{
    public WarrantyClaimByUserSpecification(int userId) : base(c => c.Warranty.UserId == userId)
    {
        AddInclude(c => c.Warranty);
        AddInclude(c => c.Warranty.OrderItem);
        AddInclude(c => c.Warranty.OrderItem.Product);
    }
}

public class PendingWarrantyClaimsSpecification : BaseSpecification<WarrantyClaim>
{
    public PendingWarrantyClaimsSpecification() : base(c => c.Status == ClaimStatus.Pending)
    {
        AddInclude(c => c.Warranty);
        AddInclude(c => c.Warranty.OrderItem);
        AddInclude(c => c.Warranty.OrderItem.Product);
        AddInclude(c => c.Warranty.OrderItem.Order);
    }
}
