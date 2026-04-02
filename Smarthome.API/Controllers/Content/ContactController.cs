using Microsoft.AspNetCore.Mvc;
using Smarthome.Application.DTOs.Content;
using Smarthome.Application.Services.Identity;
using Smarthome.Domain.Entities.Content;
using Smarthome.Domain.Interfaces;

namespace Smarthome.API.Controllers.Content
{
    [ApiController]
    [Route("api/[controller]")]
    public class ContactController : ControllerBase
    {
        private readonly IEmailService _emailService;
        private readonly IUnitOfWork _unitOfWork;

        public ContactController(IEmailService emailService, IUnitOfWork unitOfWork)
        {
            _emailService = emailService;
            _unitOfWork = unitOfWork;
        }

        [HttpPost]
        public async Task<IActionResult> SendContact([FromBody] ContactDto contact)
        {
            if (contact == null) return BadRequest();

            try
            {
                // Lưu vào Database
                var message = new ContactMessage
                {
                    Name = contact.Name,
                    Email = contact.Email,
                    Phone = contact.Phone,
                    Subject = contact.Subject,
                    Message = contact.Message,
                    CreatedDate = DateTime.Now
                };

                await _unitOfWork.Repository<ContactMessage>().AddAsync(message);
                await _unitOfWork.CompleteAsync();

                // Gửi Email thông báo
                await _emailService.SendContactEmailAsync(contact);

                return Ok(new { message = "Gửi tin nhắn thành công!" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Đã xảy ra lỗi khi gửi tin nhắn.", error = ex.Message });
            }
        }
    }
}
