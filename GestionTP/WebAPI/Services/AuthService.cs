using WebAPI.DTOs;

namespace WebAPI.Services
{
    public class AuthService : IAuthService
    {
        private readonly WebAPIContext _context;

        public AuthService(WebAPIContext context)
        {
            _context = context;
        }
        public Task<LoginDto> LoginAsync(LoginDto dto)
        {
            throw new NotImplementedException();
        }

        public Task<RegisterDto> RegisterAsync(RegisterDto dto)
        {
            throw new NotImplementedException();
        }
    }
}
