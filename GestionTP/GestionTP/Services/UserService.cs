using GestionTP.DTOs;

namespace GestionTP.Services
{
    public class UserService : IUserService
    {
        private readonly HttpClient _httpClient;

        public UserService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }


        public Task<bool> CreateUser(CreateUserDto model)
        {
            throw new NotImplementedException();
        }

        public Task<GetUserDto> GetUser(int id)
        {
            throw new NotImplementedException();
        }

        public Task<List<GetUsersDto>> GetUsers()
        {
            throw new NotImplementedException();
        }

        public Task<bool> UpdateUser(int id, UpdateUserDto model)
        {
            throw new NotImplementedException();
        }
    }
}
