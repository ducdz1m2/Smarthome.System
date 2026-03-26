using Smarthome.Application.DTOs.Identity;

namespace Smarthome.Application.Services.Identity
{
    public interface IAuthService
    {
        Task<AuthResultDto> RegisterAsync(RegisterDto dto);
        Task<AuthResultDto> LoginAsync(LoginDto dto);
    }
}
