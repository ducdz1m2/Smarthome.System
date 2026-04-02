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
            
            if (!string.IsNullOrEmpty(dto.Email) && dto.Email != user.Email)
            {
                var setEmailResult = await _userManager.SetEmailAsync(user, dto.Email);
                if (!setEmailResult.Succeeded)
                    return BadRequest(new { Message = string.Join(", ", setEmailResult.Errors.Select(e => e.Description)) });
                
                var setUserNameResult = await _userManager.SetUserNameAsync(user, dto.Email);
                if (!setUserNameResult.Succeeded)
                    return BadRequest(new { Message = string.Join(", ", setUserNameResult.Errors.Select(e => e.Description)) });
            }
            
            if (dto.Avatar != null)
                user.Avatar = dto.Avatar;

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

        // POST /api/users/me/avatar - Upload avatar image
        [HttpPost("me/avatar")]
        public async Task<IActionResult> UploadAvatar(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest(new { Message = "Không có file nào được chọn." });

            // Validate file type
            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!allowedExtensions.Contains(extension))
                return BadRequest(new { Message = "Chỉ chấp nhận file ảnh (JPG, PNG, GIF, WEBP)." });

            // Validate file size (max 2MB)
            if (file.Length > 2 * 1024 * 1024)
                return BadRequest(new { Message = "File ảnh không được vượt quá 2MB." });

            var storagePath = Path.Combine("C:", "Smarthome_Media", "Avatars");
            if (!Directory.Exists(storagePath))
                Directory.CreateDirectory(storagePath);

            // Generate unique filename with user ID prefix
            var userId = GetUserId();
            var fileName = $"user_{userId}_{Guid.NewGuid()}{extension}";
            var filePath = Path.Combine(storagePath, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
                await file.CopyToAsync(stream);

            // Delete old avatar if exists (optional cleanup)
            var user = await _userManager.FindByIdAsync(userId.ToString());
            if (user?.Avatar != null)
            {
                var oldFileName = Path.GetFileName(user.Avatar);
                if (!string.IsNullOrEmpty(oldFileName) && oldFileName.StartsWith($"user_{userId}_"))
                {
                    var oldFilePath = Path.Combine(storagePath, oldFileName);
                    if (System.IO.File.Exists(oldFilePath))
                        System.IO.File.Delete(oldFilePath);
                }
            }

            // Return the URL
            var avatarUrl = $"/avatars/{fileName}";
            return Ok(new { Message = "Upload ảnh thành công!", AvatarUrl = avatarUrl });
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
