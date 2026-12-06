using GestionTP.DTOs;

namespace GestionTP.Services
{
    public interface IAuthService
    {
        Task<bool> LoginAsync(LoginDto dto);
        Task LogoutAsync();
        Task<bool> RegisterAsync(RegisterDto dto);
    }
}
