
using WebAPI.DTOs;

namespace WebAPI.Services
{
    public interface IAuthService
    {
        Task<RegisterDto> RegisterAsync(RegisterDto dto);
        Task<LoginDto> LoginAsync(LoginDto dto);
    }
}
