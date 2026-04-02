using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Smarthome.Application.DTOs.Installation;
using Smarthome.Application.Services.Sales;
using Smarthome.Domain.Entities.Identity;
using Smarthome.Domain.Entities.Installation;
using Smarthome.Domain.Entities.Sales;
using Smarthome.Domain.Enums;
using Smarthome.Domain.Interfaces;
using Smarthome.Domain.Specifications;

namespace Smarthome.Application.Services.Installation;

public class InstallationService : IInstallationService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly UserManager<AppUser> _userManager;
    private readonly IWarrantyService _warrantyService;
    private readonly IInstallationNotificationService _notificationService;

    public InstallationService(IUnitOfWork unitOfWork, IHttpContextAccessor httpContextAccessor, UserManager<AppUser> userManager, IWarrantyService warrantyService, IInstallationNotificationService notificationService)
    {
        _unitOfWork = unitOfWork;
        _httpContextAccessor = httpContextAccessor;
        _userManager = userManager;
        _warrantyService = warrantyService;
        _notificationService = notificationService;
    }

    public async Task<IEnumerable<InstallationSlotDto>> GetAvailableSlotsAsync(string? district = null, DateTime? fromDate = null, int daysAhead = 7)
    {
        var from = fromDate ?? DateTime.Now;
        var toDate = from.AddDays(daysAhead);
        var spec = new AvailableSlotsSpecification(from, toDate);
        var slots = await _unitOfWork.Repository<InstallationSlot>().ListAsync(spec);

        return slots.Select(s => MapToSlotDto(s));
    }

    public async Task<InstallationSlotDto?> GetSlotByIdAsync(int id)
    {
        var spec = new SlotByIdSpecification(id);
        var slot = await _unitOfWork.Repository<InstallationSlot>().FirstOrDefaultAsync(spec);
        return slot == null ? null : MapToSlotDto(slot);
    }

    public async Task<InstallationSlotDto> CreateSlotAsync(CreateSlotDto dto)
    {
        var slot = new InstallationSlot
        {
            Date = dto.Date,
            TimeRange = dto.TimeRange,
            TechnicianId = dto.TechnicianId,
            MaxBookings = dto.MaxBookings,
            BaseFee = dto.BaseFee
        };
        await _unitOfWork.Repository<InstallationSlot>().AddAsync(slot);
        await _unitOfWork.CompleteAsync();
        return MapToSlotDto(slot);
    }

    public async Task<bool> DeleteSlotAsync(int id)
    {
        var slot = await _unitOfWork.Repository<InstallationSlot>().GetByIdAsync(id);
        if (slot == null || slot.CurrentBookings > 0) return false;
        _unitOfWork.Repository<InstallationSlot>().Delete(slot);
        await _unitOfWork.CompleteAsync();
        return true;
    }

    public async Task<InstallationBookingDto> CreateBookingAsync(CreateBookingDto dto, int userId)
    {
        var slot = await _unitOfWork.Repository<InstallationSlot>().GetByIdAsync(dto.SlotId);
        if (slot == null || !slot.IsAvailable)
            throw new InvalidOperationException("Slot is not available");

        var orderSpec = new OrderByIdWithItemsSpecification(dto.OrderId);
        var order = await _unitOfWork.Repository<Order>().FirstOrDefaultAsync(orderSpec);
        if (order == null)
            throw new InvalidOperationException("Order not found");

        // Only allow booking installation after order is delivered
        if (order.Status != OrderStatus.Delivered)
            throw new InvalidOperationException("Can only book installation after order is delivered");

        var fee = await CalculateInstallationFeeInternalAsync(order, slot);

        var booking = new InstallationBooking
        {
            OrderId = dto.OrderId,
            SlotId = dto.SlotId,
            TechnicianId = slot.TechnicianId,
            Fee = fee,
            CustomerNote = dto.CustomerNote,
            Status = "Scheduled"
        };

        await _unitOfWork.Repository<InstallationBooking>().AddAsync(booking);
        slot.CurrentBookings++;
        await _unitOfWork.CompleteAsync();

        return await GetBookingDetailAsync(booking.Id);
    }

    public async Task<InstallationBookingDto?> GetBookingByIdAsync(int id)
    {
        return await GetBookingDetailAsync(id);
    }

    public async Task<IEnumerable<InstallationBookingDto>> GetBookingsByOrderIdAsync(int orderId)
    {
        var spec = new BookingsByOrderIdSpecification(orderId);
        var bookings = await _unitOfWork.Repository<InstallationBooking>().ListAsync(spec);

        var results = new List<InstallationBookingDto>();
        foreach (var booking in bookings)
        {
            results.Add(await GetBookingDetailAsync(booking.Id));
        }
        return results;
    }

    public async Task<bool> CancelBookingAsync(int bookingId, int userId, string reason)
    {
        var spec = new BookingWithSlotSpecification(bookingId);
        var booking = await _unitOfWork.Repository<InstallationBooking>().FirstOrDefaultAsync(spec);
        if (booking == null || booking.Status == "Completed" || booking.Status == "Cancelled")
            return false;

        booking.Status = "Cancelled";
        booking.CancellationReason = reason;
        booking.ModifiedDate = DateTime.Now;

        if (booking.Slot != null)
        {
            booking.Slot.CurrentBookings = Math.Max(0, booking.Slot.CurrentBookings - 1);
        }

        await _unitOfWork.CompleteAsync();
        return true;
    }

    public async Task<bool> RescheduleBookingAsync(int bookingId, RescheduleBookingDto dto, int userId)
    {
        var spec = new BookingWithSlotSpecification(bookingId);
        var booking = await _unitOfWork.Repository<InstallationBooking>().FirstOrDefaultAsync(spec);
        if (booking == null || booking.Status == "Completed" || booking.Status == "Cancelled")
            return false;

        var newSlot = await _unitOfWork.Repository<InstallationSlot>().GetByIdAsync(dto.NewSlotId);
        if (newSlot == null || !newSlot.IsAvailable)
            return false;

        if (booking.Slot != null)
        {
            booking.Slot.CurrentBookings = Math.Max(0, booking.Slot.CurrentBookings - 1);
        }

        booking.SlotId = dto.NewSlotId;
        booking.TechnicianId = newSlot.TechnicianId;
        booking.ModifiedDate = DateTime.Now;

        newSlot.CurrentBookings++;
        await _unitOfWork.CompleteAsync();
        return true;
    }

    public async Task<IEnumerable<BookingBriefDto>> GetTechnicianBookingsAsync(int technicianId, DateTime? date = null)
    {
        var spec = new BookingsByTechnicianIdSpecification(technicianId, date);
        var bookings = await _unitOfWork.Repository<InstallationBooking>().ListAsync(spec);

        return bookings.Select(b => new BookingBriefDto
        {
            Id = b.Id,
            Status = b.Status,
            Date = b.Slot?.Date ?? b.CreatedDate.Date,
            TimeRange = b.Slot?.TimeRange ?? "Chưa hẹn",
            CustomerName = b.Order.ReceiverName,
            Address = b.Order.ShippingAddress,
            Fee = b.Fee
        });
    }

    public async Task<bool> CheckInAsync(int bookingId, int technicianId, double latitude, double longitude)
    {
        var booking = await _unitOfWork.Repository<InstallationBooking>().GetByIdAsync(bookingId);
        if (booking == null || booking.TechnicianId != technicianId)
            return false;

        booking.CheckedInAt = DateTime.Now;
        booking.CheckInLatitude = latitude;
        booking.CheckInLongitude = longitude;
        await _unitOfWork.CompleteAsync();
        return true;
    }

    public async Task<bool> StartJobAsync(int bookingId, int technicianId)
    {
        var booking = await _unitOfWork.Repository<InstallationBooking>().GetByIdAsync(bookingId);
        if (booking == null || booking.TechnicianId != technicianId)
            return false;

        booking.Status = "InProgress";
        booking.StartedAt = DateTime.Now;
        await _unitOfWork.CompleteAsync();
        return true;
    }

    public async Task<bool> CompleteJobAsync(int bookingId, int technicianId, CompleteBookingDto dto)
    {
        var booking = await _unitOfWork.Repository<InstallationBooking>().GetByIdAsync(bookingId);
        if (booking == null || booking.TechnicianId != technicianId)
            return false;

        booking.Status = "Completed";
        booking.CompletedAt = DateTime.Now;
        booking.TechnicianNote = dto.TechnicianNote;
        booking.CompletionPhotos = string.Join("|", dto.PhotoUrls);

        await _unitOfWork.CompleteAsync();

        var tech = await _unitOfWork.Repository<TechnicianProfile>().GetByIdAsync(technicianId);
        if (tech != null)
        {
            tech.CompletedJobs++;
            await _unitOfWork.CompleteAsync();
        }

        // Update order status to Installed
        var order = await _unitOfWork.Repository<Order>().GetByIdAsync(booking.OrderId);
        if (order != null && order.Status == OrderStatus.Delivered)
        {
            order.Status = OrderStatus.Installed;
            order.UpdatedDate = DateTime.Now;
            _unitOfWork.Repository<Order>().Update(order);

            // Add status history
            var statusHistory = new OrderStatusHistory
            {
                OrderId = order.Id,
                Status = OrderStatus.Installed,
                Note = "Kỹ thuật viên đã hoàn thành lắp đặt",
                CreatedDate = DateTime.Now
            };
            await _unitOfWork.Repository<OrderStatusHistory>().AddAsync(statusHistory);

            await _unitOfWork.CompleteAsync();

            // Create warranties for delivered items
            foreach (var item in order.OrderItems)
            {
                await _warrantyService.CreateWarrantyForOrderItemAsync(item.Id, order.UserId, item.ProductId, DateTime.Now);
            }
        }

        return true;
    }

    public async Task<TechnicianProfileDto?> GetTechnicianProfileAsync(int userId)
    {
        var spec = new TechnicianByUserIdSpecification(userId);
        var tech = await _unitOfWork.Repository<TechnicianProfile>().FirstOrDefaultAsync(spec);
        return tech == null ? null : MapToTechnicianProfileDto(tech);
    }

    public async Task<TechnicianProfileDto> CreateTechnicianProfileAsync(int userId, List<string> districts, string? phoneNumber)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString());
        if (user == null)
            throw new InvalidOperationException("User not found");

        var profile = new TechnicianProfile
        {
            UserId = userId,
            Districts = string.Join(",", districts),
            PhoneNumber = phoneNumber,
            IsAvailable = true
        };
        await _unitOfWork.Repository<TechnicianProfile>().AddAsync(profile);
        await _unitOfWork.CompleteAsync();

        // Attach user for mapping
        profile.User = user;
        return MapToTechnicianProfileDto(profile);
    }

    public async Task<IEnumerable<TechnicianBriefDto>> GetAvailableTechniciansAsync(string district)
    {
        var spec = new TechnicianByDistrictSpecification(district);
        var techs = await _unitOfWork.Repository<TechnicianProfile>().ListAsync(spec);

        return techs.Select(t => new TechnicianBriefDto
        {
            Id = t.Id,
            FullName = t.User.FullName,
            Rating = t.Rating
        });
    }

    public async Task<IEnumerable<TechnicianProfileDto>> GetAllTechniciansAsync()
    {
        var techs = await _unitOfWork.Repository<TechnicianProfile>().ListAsync(new TechnicianWithUserSpecification());
        return techs.Select(t => MapToTechnicianProfileDto(t));
    }

    public async Task<TechnicianProfileDto> CreateTechnicianWithUserAsync(CreateTechnicianWithUserDto dto)
    {
        // 1. Create user
        var user = new AppUser
        {
            UserName = dto.Email,
            Email = dto.Email,
            FullName = dto.FullName,
            PhoneNumber = dto.PhoneNumber,
            CreatedDate = DateTime.Now
        };

        var result = await _userManager.CreateAsync(user, dto.Password);
        if (!result.Succeeded)
            throw new InvalidOperationException(string.Join(", ", result.Errors.Select(e => e.Description)));

        // 2. Assign Technician role
        await _userManager.AddToRoleAsync(user, "Technician");

        // 3. Create technician profile
        var profile = new TechnicianProfile
        {
            UserId = user.Id,
            Districts = string.Join(",", dto.Districts),
            PhoneNumber = dto.PhoneNumber,
            IsAvailable = true
        };
        await _unitOfWork.Repository<TechnicianProfile>().AddAsync(profile);
        await _unitOfWork.CompleteAsync();

        // 4. Return DTO
        return new TechnicianProfileDto
        {
            Id = profile.Id,
            UserId = user.Id,
            FullName = user.FullName,
            PhoneNumber = profile.PhoneNumber,
            Avatar = user.Avatar,
            Rating = profile.Rating,
            CompletedJobs = profile.CompletedJobs,
            IsAvailable = profile.IsAvailable,
            Districts = dto.Districts
        };
    }

    public async Task<IEnumerable<InstallationBookingDto>> GetAllBookingsAsync(DateTime? fromDate = null, DateTime? toDate = null, string? status = null)
    {
        var spec = new AllBookingsSpecification(fromDate, toDate, status);
        var bookings = await _unitOfWork.Repository<InstallationBooking>().ListAsync(spec);

        var results = new List<InstallationBookingDto>();
        foreach (var booking in bookings)
        {
            results.Add(await GetBookingDetailAsync(booking.Id));
        }
        return results;
    }

    public async Task<bool> AssignTechnicianAsync(int bookingId, int technicianId)
    {
        var booking = await _unitOfWork.Repository<InstallationBooking>().GetByIdAsync(bookingId);
        var tech = await _unitOfWork.Repository<TechnicianProfile>().GetByIdAsync(technicianId);
        if (booking == null || tech == null)
            return false;

        booking.TechnicianId = technicianId;
        booking.Status = "Scheduled";
        booking.ModifiedDate = DateTime.Now;
        await _unitOfWork.CompleteAsync();

        // Send push notification to technician
        var bookingBrief = new BookingBriefDto
        {
            Id = booking.Id,
            Status = booking.Status,
            Date = booking.Slot?.Date ?? DateTime.Now,
            TimeRange = booking.Slot?.TimeRange ?? "Chưa hẹn",
            CustomerName = booking.Order?.ReceiverName ?? "Khách hàng",
            Address = booking.Order?.ShippingAddress ?? "",
            Fee = booking.Fee
        };

        await _notificationService.NotifyNewBookingToTechnician(technicianId, bookingBrief);

        // Notify all technicians about pool update (job was assigned, remove from pool)
        await _notificationService.NotifyBookingAssignedToTech(bookingId, technicianId);

        return true;
    }

    // Get pool of unassigned bookings for technicians to choose from
    public async Task<IEnumerable<BookingBriefDto>> GetPendingBookingsAsync(string? district = null)
    {
        var spec = new PendingBookingsSpecification(district);
        var bookings = await _unitOfWork.Repository<InstallationBooking>().ListAsync(spec);

        return bookings.Select(b => new BookingBriefDto
        {
            Id = b.Id,
            Status = b.Status,
            Date = b.Slot?.Date ?? DateTime.MinValue,
            TimeRange = b.Slot?.TimeRange ?? "Chưa hẹn",
            CustomerName = b.Order.ReceiverName,
            Address = b.Order.ShippingAddress,
            Fee = b.Fee
        });
    }

    // Technician accepts a booking from the pool - only assigns technician, no auto slot creation
    public async Task<bool> AcceptBookingAsync(int bookingId, int technicianId)
    {
        var booking = await _unitOfWork.Repository<InstallationBooking>().GetByIdAsync(bookingId);
        if (booking == null || booking.Status != "Pending" || booking.TechnicianId.HasValue)
            return false;

        var tech = await _unitOfWork.Repository<TechnicianProfile>().GetByIdAsync(technicianId);
        if (tech == null || !tech.IsAvailable)
            return false;

        // Check if order is delivered (can only accept installation job after delivery)
        var order = await _unitOfWork.Repository<Order>().GetByIdAsync(booking.OrderId);
        if (order == null || order.Status != OrderStatus.Delivered)
            return false;

        // Assign technician only, slot will be created/selected later
        booking.TechnicianId = technicianId;
        booking.Status = "Accepted"; // Now waiting for technician to propose schedule
        booking.Fee = 150000; // Default fee
        booking.ModifiedDate = DateTime.Now;

        await _unitOfWork.CompleteAsync();

        // Notify pool that booking was taken
        await _notificationService.NotifyBookingTakenFromPool(bookingId, technicianId);

        return true;
    }

    // Technician proposes available dates for installation (creates slots for customer to choose from)
    public async Task<bool> ProposeDatesAsync(int bookingId, int technicianId, List<ProposedDateDto> proposedDates)
    {
        var booking = await _unitOfWork.Repository<InstallationBooking>().GetByIdAsync(bookingId);
        if (booking == null || booking.TechnicianId != technicianId)
            return false;

        if (booking.Status != "Accepted")
            return false;

        // Create slots for each proposed date
        foreach (var dateDto in proposedDates)
        {
            var slot = new InstallationSlot
            {
                Date = dateDto.Date,
                TimeRange = dateDto.TimeRange,
                TechnicianId = technicianId,
                MaxBookings = 1, // Reserved for this booking
                BaseFee = dateDto.BaseFee,
                CurrentBookings = 0
            };
            await _unitOfWork.Repository<InstallationSlot>().AddAsync(slot);
        }

        booking.Status = "DateProposed";
        booking.ModifiedDate = DateTime.Now;

        await _unitOfWork.CompleteAsync();

        // Notify customer that dates are proposed
        await _notificationService.NotifyCustomerDatesProposed(booking.OrderId, bookingId);

        return true;
    }

    // Customer selects a date from proposed slots
    public async Task<bool> CustomerSelectDateAsync(int bookingId, int userId, int slotId)
    {
        var spec = new BookingByIdSpecification(bookingId);
        var booking = await _unitOfWork.Repository<InstallationBooking>().FirstOrDefaultAsync(spec);
        if (booking == null || booking.Status != "DateProposed")
            return false;

        // Verify order belongs to customer
        if (booking.Order?.UserId != userId)
            return false;

        var slot = await _unitOfWork.Repository<InstallationSlot>().GetByIdAsync(slotId);
        if (slot == null || slot.TechnicianId != booking.TechnicianId)
            return false;

        booking.SlotId = slotId;
        booking.Status = "Scheduled";
        booking.ModifiedDate = DateTime.Now;

        slot.CurrentBookings = 1;

        // Remove other proposed slots for this booking (cleanup)
        var proposedSlots = await _unitOfWork.Repository<InstallationSlot>().FindAsync(
            s => s.TechnicianId == booking.TechnicianId 
                && s.Date.Date == slot.Date.Date 
                && s.CurrentBookings == 0 
                && s.Id != slotId);

        foreach (var ps in proposedSlots)
        {
            _unitOfWork.Repository<InstallationSlot>().Delete(ps);
        }

        await _unitOfWork.CompleteAsync();

        // Notify technician that customer selected date
        await _notificationService.NotifyTechnicianDateSelected(booking.TechnicianId.Value, bookingId, slot.Date, slot.TimeRange);

        return true;
    }

    // Technician schedules slot after accepting
    public async Task<bool> ScheduleBookingAsync(int bookingId, int technicianId, int slotId)
    {
        var booking = await _unitOfWork.Repository<InstallationBooking>().GetByIdAsync(bookingId);
        if (booking == null || booking.TechnicianId != technicianId)
            return false;

        var slot = await _unitOfWork.Repository<InstallationSlot>().GetByIdAsync(slotId);
        if (slot == null || !slot.IsAvailable)
            return false;

        booking.SlotId = slotId;
        booking.Status = "Scheduled";
        booking.ModifiedDate = DateTime.Now;

        slot.CurrentBookings++;
        await _unitOfWork.CompleteAsync();
        return true;
    }

    // Auto-assign to first available technician in district
    public async Task<bool> AutoAssignTechnicianAsync(int bookingId)
    {
        var booking = await _unitOfWork.Repository<InstallationBooking>().GetByIdAsync(bookingId);
        if (booking == null || booking.TechnicianId.HasValue)
            return false;

        // Get order address to find district
        var order = await _unitOfWork.Repository<Order>().GetByIdAsync(booking.OrderId);
        if (order == null) return false;

        // Find available technician
        var availableTechs = await _unitOfWork.Repository<TechnicianProfile>().FindAsync(
            t => t.IsAvailable && t.Districts.Contains(order.ShippingAddress));

        var tech = availableTechs.FirstOrDefault();
        if (tech == null) return false;

        booking.TechnicianId = tech.Id;
        booking.Status = "Accepted";
        booking.ModifiedDate = DateTime.Now;

        await _unitOfWork.CompleteAsync();
        return true;
    }

    public async Task<decimal> CalculateInstallationFeeAsync(int orderId, int slotId)
    {
        var orderSpec = new OrderByIdWithItemsSpecification(orderId);
        var order = await _unitOfWork.Repository<Order>().FirstOrDefaultAsync(orderSpec);
        var slot = await _unitOfWork.Repository<InstallationSlot>().GetByIdAsync(slotId);

        if (order == null || slot == null)
            throw new InvalidOperationException("Order or slot not found");

        return await CalculateInstallationFeeInternalAsync(order, slot);
    }

    private async Task<decimal> CalculateInstallationFeeInternalAsync(Order order, InstallationSlot slot)
    {
        decimal baseFee = 100000;
        int installableItemCount = order.OrderItems.Count(i => i.Product?.RequiresInstallation ?? false);

        decimal itemFee = installableItemCount <= 3
            ? installableItemCount * 50000
            : 150000;

        decimal totalFee = baseFee + itemFee;
        if (slot.DistanceSurcharge.HasValue)
            totalFee += slot.DistanceSurcharge.Value;

        return Math.Min(totalFee, 400000);
    }

    private async Task<InstallationBookingDto> GetBookingDetailAsync(int bookingId)
    {
        var spec = new BookingByIdSpecification(bookingId);
        var booking = await _unitOfWork.Repository<InstallationBooking>().FirstOrDefaultAsync(spec);

        if (booking == null) return null!;

        // Load products for order items separately
        var productIds = booking.Order.OrderItems.Select(i => i.ProductId).ToList();
        var products = await _unitOfWork.Repository<Domain.Entities.Catalog.Product>().FindAsync(p => productIds.Contains(p.Id));
        var productNames = booking.Order.OrderItems
            .Select(i => products.FirstOrDefault(p => p.Id == i.ProductId)?.Name ?? "Unknown")
            .ToList();

        return new InstallationBookingDto
        {
            Id = booking.Id,
            OrderId = booking.OrderId,
            OrderNumber = booking.Order.OrderNumber,
            Status = booking.Status,
            Fee = booking.Fee,
            CustomerNote = booking.CustomerNote,
            TechnicianNote = booking.TechnicianNote,
            CheckedInAt = booking.CheckedInAt,
            StartedAt = booking.StartedAt,
            CompletedAt = booking.CompletedAt,
            Slot = booking.Slot == null ? null : new InstallationSlotDto
            {
                Id = booking.Slot.Id,
                Date = booking.Slot.Date,
                TimeRange = booking.Slot.TimeRange,
                IsAvailable = booking.Slot.IsAvailable,
                BaseFee = booking.Slot.BaseFee,
                DistanceSurcharge = booking.Slot.DistanceSurcharge,
                Technician = booking.Slot.Technician == null ? null : new TechnicianBriefDto
                {
                    Id = booking.Slot.Technician.Id,
                    FullName = booking.Slot.Technician.User.FullName,
                    Rating = booking.Slot.Technician.Rating
                }
            },
            Technician = booking.Technician == null ? null : new TechnicianBriefDto
            {
                Id = booking.Technician.Id,
                FullName = booking.Technician.User.FullName,
                Rating = booking.Technician.Rating
            },
            Order = new OrderBriefDto
            {
                Id = booking.Order.Id,
                OrderNumber = booking.Order.OrderNumber,
                CustomerName = booking.Order.ReceiverName,
                CustomerPhone = booking.Order.ReceiverPhone,
                Address = booking.Order.ShippingAddress,
                ProductNames = productNames,
                UserId = booking.Order.UserId
            },
            CompletionPhotos = booking.CompletionPhotos?.Split('|', StringSplitOptions.RemoveEmptyEntries).ToList()
        };
    }

    private static InstallationSlotDto MapToSlotDto(InstallationSlot slot)
    {
        return new InstallationSlotDto
        {
            Id = slot.Id,
            Date = slot.Date,
            TimeRange = slot.TimeRange,
            IsAvailable = slot.IsAvailable,
            BaseFee = slot.BaseFee,
            DistanceSurcharge = slot.DistanceSurcharge,
            Technician = slot.Technician == null ? null : new TechnicianBriefDto
            {
                Id = slot.Technician.Id,
                FullName = slot.Technician.User.FullName,
                Rating = slot.Technician.Rating
            }
        };
    }

    private static TechnicianProfileDto MapToTechnicianProfileDto(TechnicianProfile tech)
    {
        return new TechnicianProfileDto
        {
            Id = tech.Id,
            UserId = tech.UserId,
            FullName = tech.User.FullName,
            PhoneNumber = tech.PhoneNumber,
            Avatar = tech.User.Avatar,
            Rating = tech.Rating,
            CompletedJobs = tech.CompletedJobs,
            IsAvailable = tech.IsAvailable,
            Districts = tech.Districts.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList()
        };
    }
}
