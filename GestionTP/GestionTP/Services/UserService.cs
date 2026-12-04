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
            var response = await _httpClient.PostAsJsonAsync("/api/User/PostUser", user);

            return response.IsSuccessStatusCode;
        }

       

        public async Task<List<GetUsersDto>> GetUsers()
        {
            var response = await _httpClient.GetFromJsonAsync<List<GetUsersDto>>("/api/User/GetUsers");

            return response;
        }

        public async Task<bool> UpdateUser(int id, UpdateUserDto model)
        {
            var response = await _httpClient.PutAsJsonAsync($"/api/User/UpdateUser/{id}", model);

            return response.IsSuccessStatusCode;
        }

        public async Task<bool> DisableUser(int id)
        {
            var response = await _httpClient.DeleteAsync($"/api/User/DeleteUser/{id}");

            return response.IsSuccessStatusCode;
        }

        public async Task<GetUserDto> GetUser(int id)
        {
            var response = await _httpClient.GetAsync($"/api/User/GetUser/{id}");
            return await response.Content.ReadFromJsonAsync<GetUserDto>();
        }
    }
}
