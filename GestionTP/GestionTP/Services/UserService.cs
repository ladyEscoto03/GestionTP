using GestionTP.DTOs;
using GestionTP.Models;

namespace GestionTP.Services
{
    public class UserService : IUserService
    {
        private readonly HttpClient _httpClient;

        public UserService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }


        public async Task<bool> CreateUser(CreateUserDto user)
        {
            var response = await _httpClient
                .PostAsJsonAsync("/api/User/PostUser", user);

            return response.IsSuccessStatusCode;
        }

        public Task<GetUserDto> GetUser(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<List<GetUsersDto>> GetUsers()
        {
            var response = await _httpClient
        .GetFromJsonAsync<List<GetUsersDto>>("/api/User/GetUsers");

            return response;
        }

        public Task<bool> UpdateUser(int id, UpdateUserDto model)
        {
            throw new NotImplementedException();
        }
    }
}
