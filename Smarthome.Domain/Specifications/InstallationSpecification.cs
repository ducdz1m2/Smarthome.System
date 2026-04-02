using System.Linq.Expressions;
using Smarthome.Domain.Entities.Installation;
using Smarthome.Domain.Entities.Sales;
using Smarthome.Domain.Enums;

namespace Smarthome.Domain.Specifications;

public class AvailableSlotsSpecification : BaseSpecification<InstallationSlot>
{
    public AvailableSlotsSpecification(DateTime fromDate, DateTime toDate)
        : base(s => s.Date >= fromDate && s.Date <= toDate 
                    && s.CurrentBookings < s.MaxBookings 
                    && s.Date > DateTime.Now)
    {
        AddInclude(s => s.Technician);
        AddInclude(s => s.Technician.User);
        ApplyOrderBy(s => s.Date);
    }
}

public class SlotByIdSpecification : BaseSpecification<InstallationSlot>
{
    public SlotByIdSpecification(int id) : base(s => s.Id == id)
    {
        AddInclude(s => s.Technician);
        AddInclude(s => s.Technician.User);
    }
}

public class TechnicianByUserIdSpecification : BaseSpecification<TechnicianProfile>
{
    public TechnicianByUserIdSpecification(int userId) : base(t => t.UserId == userId)
    {
        AddInclude(t => t.User);
    }
}

public class TechnicianByDistrictSpecification : BaseSpecification<TechnicianProfile>
{
    public TechnicianByDistrictSpecification(string district) 
        : base(t => t.IsAvailable && t.Districts.Contains(district))
    {
        AddInclude(t => t.User);
    }
}

public class TechnicianWithUserSpecification : BaseSpecification<TechnicianProfile>
{
    public TechnicianWithUserSpecification() : base(_ => true)
    {
        AddInclude(t => t.User);
    }
}

public class BookingByIdSpecification : BaseSpecification<InstallationBooking>
{
    public BookingByIdSpecification(int id) : base(b => b.Id == id)
    {
        AddInclude(b => b.Slot);
        AddInclude(b => b.Slot.Technician);
        AddInclude(b => b.Slot.Technician.User);
        AddInclude(b => b.Technician);
        AddInclude(b => b.Technician.User);
        AddInclude(b => b.Order);
        AddInclude(b => b.Order.OrderItems);
    }
}

public class BookingsByOrderIdSpecification : BaseSpecification<InstallationBooking>
{
    public BookingsByOrderIdSpecification(int orderId) : base(b => b.OrderId == orderId)
    {
        AddInclude(b => b.Slot);
        AddInclude(b => b.Technician);
        AddInclude(b => b.Technician.User);
        AddInclude(b => b.Order);
        AddInclude(b => b.Order.OrderItems);
    }
}

public class BookingsByTechnicianIdSpecification : BaseSpecification<InstallationBooking>
{
    public BookingsByTechnicianIdSpecification(int technicianId, DateTime? date = null, bool includeAllStatuses = false)
        : base(b => b.TechnicianId == technicianId)
    {
        AddInclude(b => b.Slot);
        AddInclude(b => b.Order);
        ApplyOrderByDescending(b => b.CreatedDate);
    }

    public BookingsByTechnicianIdSpecification(int technicianId, string[] statuses)
        : base(b => b.TechnicianId == technicianId && statuses.Contains(b.Status))
    {
        AddInclude(b => b.Slot);
        AddInclude(b => b.Order);
        ApplyOrderByDescending(b => b.CreatedDate);
    }
}

public class BookingWithSlotSpecification : BaseSpecification<InstallationBooking>
{
    public BookingWithSlotSpecification(int bookingId) : base(b => b.Id == bookingId)
    {
        AddInclude(b => b.Slot);
    }
}

public class AllBookingsSpecification : BaseSpecification<InstallationBooking>
{
    public AllBookingsSpecification(DateTime? fromDate, DateTime? toDate, string? status)
        : base(b => 
            (!fromDate.HasValue || (b.Slot != null && b.Slot.Date >= fromDate.Value)) &&
            (!toDate.HasValue || (b.Slot != null && b.Slot.Date <= toDate.Value)) &&
            (string.IsNullOrEmpty(status) || b.Status == status))
    {
        AddInclude(b => b.Slot!);
        AddInclude(b => b.Technician!);
        AddInclude(b => b.Technician.User);
        AddInclude(b => b.Order);
        AddInclude(b => b.Order.OrderItems);
    }
}

public class PendingBookingsSpecification : BaseSpecification<InstallationBooking>
{
    public PendingBookingsSpecification(string? district = null)
        : base(b => b.Status == "Pending" && b.TechnicianId == null &&
            b.Order.Status == OrderStatus.Delivered &&
            (string.IsNullOrEmpty(district) || b.Order.ShippingAddress.Contains(district)))
    {
        AddInclude(b => b.Order);
        AddInclude(b => b.Order.OrderItems);
    }
}

public class OrderByIdWithItemsSpecification : BaseSpecification<Order>
{
    public OrderByIdWithItemsSpecification(int orderId) : base(o => o.Id == orderId)
    {
        AddInclude(o => o.OrderItems);
    }
}
