using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Smarthome.Application.DTOs.Identity;
using Smarthome.Application.Services.Identity;
using Smarthome.Domain.Entities.Identity;

namespace Smarthome.API.Controllers.Identity
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly IEmailService _emailService;
        private readonly UserManager<AppUser> _userManager;
        private readonly IConfiguration _config;

        public AuthController(IAuthService authService, IEmailService emailService,
            UserManager<AppUser> userManager, IConfiguration config)
        {
            _authService = authService;
            _emailService = emailService;
            _userManager = userManager;
            _config = config;
        }

        // POST /api/auth/register
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto dto)
        {
            try
            {
                var result = await _authService.RegisterAsync(dto);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }

        // POST /api/auth/login
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            try
            {
                var result = await _authService.LoginAsync(dto);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }

        // POST /api/auth/seed-admin
        [HttpPost("seed-admin")]
        public async Task<IActionResult> SeedAdmin()
        {
            try
            {
                var adminEmail = "admin@smarthome.com";
                var existingAdmin = await _userManager.FindByEmailAsync(adminEmail);
                if (existingAdmin != null)
                {
                    return Ok(new { Message = "Admin account already exists", Email = adminEmail, Password = "Admin@123" });
                }

                var admin = new AppUser
                {
                    FullName = "Administrator",
                    Email = adminEmail,
                    UserName = adminEmail,
                    PhoneNumber = "0123456789"
                };

                var result = await _userManager.CreateAsync(admin, "Admin@123");
                if (!result.Succeeded)
                {
                    return BadRequest(new { Message = string.Join(", ", result.Errors.Select(e => e.Description)) });
                }

                await _userManager.AddToRoleAsync(admin, "Admin");

                return Ok(new
                {
                    Message = "Admin account created successfully",
                    Email = adminEmail,
                    Password = "Admin@123"
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }

        // POST /api/auth/forgot-password
        [HttpPost("forgot-password")]
        public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordDto dto)
        {
            var user = await _userManager.FindByEmailAsync(dto.Email);
            // Luôn trả OK để tránh lộ thông tin email tồn tại hay không
            if (user == null)
                return Ok(new { message = "Nếu email tồn tại, chúng tôi đã gửi link đặt lại mật khẩu." });

            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            var encodedToken = Uri.EscapeDataString(token);
            var frontendUrl = _config["Email:FrontendUrl"] ?? "http://localhost:4200";
            var resetLink = $"{frontendUrl}/reset-password?email={Uri.EscapeDataString(user.Email!)}&token={encodedToken}";

            try
            {
                await _emailService.SendPasswordResetEmailAsync(user.Email!, user.FullName, resetLink);
            }
            catch
            {
                return StatusCode(500, new { message = "Không thể gửi email. Vui lòng thử lại sau." });
            }

            return Ok(new { message = "Nếu email tồn tại, chúng tôi đã gửi link đặt lại mật khẩu." });
        }

        // POST /api/auth/reset-password
        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordDto dto)
        {
            var user = await _userManager.FindByEmailAsync(dto.Email);
            if (user == null)
                return BadRequest(new { message = "Yêu cầu không hợp lệ." });

            var result = await _userManager.ResetPasswordAsync(user, dto.Token, dto.NewPassword);
            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                return BadRequest(new { message = $"Đặt lại mật khẩu thất bại: {errors}" });
            }

            return Ok(new { message = "Mật khẩu đã được đặt lại thành công." });
        }
    }
}
