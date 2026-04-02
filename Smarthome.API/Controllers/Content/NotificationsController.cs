using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Smarthome.Domain.Entities.Content;
using Smarthome.Domain.Interfaces;
using Smarthome.Domain.Specifications;
using System.Security.Claims;

namespace Smarthome.API.Controllers.Content
{
    [Route("api/notifications")]
    [ApiController]
    [Authorize]
    public class NotificationsController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;

        public NotificationsController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        private int GetUserId() => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        private bool IsAdmin() => User.IsInRole("Admin");

        [HttpGet]
        public async Task<IActionResult> GetMyNotifications([FromQuery] int page = 1, [FromQuery] int pageSize = 20)
        {
            var userId = GetUserId();
            var isAdmin = IsAdmin();

            if (page < 1) page = 1;
            if (pageSize < 1 || pageSize > 100) pageSize = 20;

            var notifications = await _unitOfWork.Repository<Notification>().FindAsync(n => 
                (n.UserId == userId) || 
                (n.UserId == null && !n.IsAdmin) || 
                (isAdmin && n.IsAdmin)
            );

            var totalCount = notifications.Count();
            var items = notifications
                .OrderByDescending(n => n.CreatedDate)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            return Ok(new 
            {
                items,
                totalCount,
                page,
                pageSize,
                totalPages = (int)Math.Ceiling((double)totalCount / pageSize)
            });
        }

        [HttpPut("{id}/read")]
        public async Task<IActionResult> MarkAsRead(int id)
        {
            var notif = await _unitOfWork.Repository<Notification>().GetByIdAsync(id);
            if (notif == null) return NotFound();

            // Kiểm tra quyền sở hữu
            if (notif.UserId != null && notif.UserId != GetUserId())
                return Forbid();
            
            if (notif.IsAdmin && !IsAdmin())
                return Forbid();

            notif.IsRead = true;
            _unitOfWork.Repository<Notification>().Update(notif);
            await _unitOfWork.CompleteAsync();

            return Ok();
        }

        [HttpPut("read-all")]
        public async Task<IActionResult> MarkAllAsRead()
        {
            var userId = GetUserId();
            var isAdmin = IsAdmin();

            var notifications = await _unitOfWork.Repository<Notification>().FindAsync(n => 
                ((n.UserId == userId) || (n.UserId == null && !n.IsAdmin) || (isAdmin && n.IsAdmin)) && !n.IsRead
            );

            foreach (var n in notifications)
            {
                n.IsRead = true;
                _unitOfWork.Repository<Notification>().Update(n);
            }

            await _unitOfWork.CompleteAsync();
            return Ok();
        }
    }
}
