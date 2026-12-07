using GestionTP.DTOs;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using static System.Collections.Specialized.BitVector32;

namespace GestionTP.Services
{
    public class AuthService :IAuthService
    {
        private readonly HttpClient _httpClient;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public AuthService(HttpClient httpClient, IHttpContextAccessor httpContextAccessor)
        {
            _httpClient = httpClient;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<bool> LoginAsync(LoginDto dto)
        {
            var response = await _httpClient.PostAsJsonAsync("api/Auth/login", dto);

            if (!response.IsSuccessStatusCode)
                return false;

            var result = await response.Content.ReadFromJsonAsync<LoginResponseDto>();

            if (result == null || string.IsNullOrEmpty(result.Token))
                return false;

            var session = _httpContextAccessor.HttpContext!.Session;

            session.SetString("AccessToken", result.Token);

          
            var handler = new JwtSecurityTokenHandler();
            var jwt = handler.ReadJwtToken(result.Token);

            var role = jwt.Claims.FirstOrDefault(c =>
                c.Type == ClaimTypes.Role ||
                c.Type == "role" ||
                c.Type == "roles")?.Value;

            if (!string.IsNullOrEmpty(role))
            {
                session.SetString("Role", role);
            }

            return true;
        }
        public async Task<bool> RegisterAsync(RegisterDto dto)
        {
            var response = await _httpClient.PostAsJsonAsync("api/auth/register",dto);

            return response.IsSuccessStatusCode;
        }

        public Task LogoutAsync()
        {
            _httpContextAccessor.HttpContext!.Session.Remove("AccessToken");

            return Task.CompletedTask;
        }
    }
}
