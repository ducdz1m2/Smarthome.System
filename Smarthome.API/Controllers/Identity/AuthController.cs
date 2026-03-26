using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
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
        private readonly UserManager<AppUser> _userManager;

        public AuthController(IAuthService authService, UserManager<AppUser> userManager)
        {
            _authService = authService;
            _userManager = userManager;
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

        // POST /api/auth/seed-admin - Tạo tài khoản admin mặc định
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
    }
}
