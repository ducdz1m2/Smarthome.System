using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Smarthome.Application.DTOs.Identity;
using Smarthome.Domain.Entities.Identity;
using System.Security.Claims;

namespace Smarthome.API.Controllers.Identity
{
    [Route("api/users")]
    [ApiController]
    [Authorize]
    public class UsersController : ControllerBase
    {
        private readonly UserManager<AppUser> _userManager;

        public UsersController(UserManager<AppUser> userManager)
        {
            _userManager = userManager;
        }

        private int GetUserId() => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        // GET /api/users/me
        [HttpGet("me")]
        public async Task<IActionResult> GetProfile()
        {
            var user = await _userManager.FindByIdAsync(GetUserId().ToString());
            if (user == null) return NotFound();
            return Ok(MapToDto(user));
        }

        // PUT /api/users/me
        [HttpPut("me")]
        public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileDto dto)
        {
            var user = await _userManager.FindByIdAsync(GetUserId().ToString());
            if (user == null) return NotFound();

            user.FullName = dto.FullName;
            user.PhoneNumber = dto.PhoneNumber;
            user.DateOfBirth = dto.DateOfBirth;

            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
                return BadRequest(new { Message = string.Join(", ", result.Errors.Select(e => e.Description)) });

            return Ok(MapToDto(user));
        }

        // PUT /api/users/me/change-password
        [HttpPut("me/change-password")]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordDto dto)
        {
            var user = await _userManager.FindByIdAsync(GetUserId().ToString());
            if (user == null) return NotFound();

            var result = await _userManager.ChangePasswordAsync(user, dto.CurrentPassword, dto.NewPassword);
            if (!result.Succeeded)
                return BadRequest(new { Message = string.Join(", ", result.Errors.Select(e => e.Description)) });

            return Ok(new { Message = "Đổi mật khẩu thành công." });
        }

        private static UserProfileDto MapToDto(AppUser u) => new()
        {
            Id = u.Id,
            FullName = u.FullName,
            Email = u.Email!,
            PhoneNumber = u.PhoneNumber,
            Avatar = u.Avatar,
            DateOfBirth = u.DateOfBirth,
            CreatedDate = u.CreatedDate
        };
    }
}
