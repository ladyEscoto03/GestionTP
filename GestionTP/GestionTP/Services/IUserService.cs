using GestionTP.DTOs;
using GestionTP.Models;

namespace GestionTP.Services
{
    public interface IUserService
    {
        Task<List<GetUsersDto>> GetUsers();

        Task<GetUserDto> GetUser(int id);

        Task<bool> CreateUser(CreateUserDto model);

        Task<bool> UpdateUser(int id, UpdateUserDto model);

        Task<bool> DisableUser(int id);
    }
}
