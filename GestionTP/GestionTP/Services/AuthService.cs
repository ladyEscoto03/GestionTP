using GestionTP.DTOs;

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
            if(!response.IsSuccessStatusCode)
            {
                return false;
            }
            var result = await response.Content.ReadFromJsonAsync<LoginResponseDto>();
            if (result == null || string.IsNullOrEmpty(result.Token)) { 
                return false;
            }
            _httpContextAccessor.HttpContext!.Session.SetString(
               "AccessToken",
               result.Token
           );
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
