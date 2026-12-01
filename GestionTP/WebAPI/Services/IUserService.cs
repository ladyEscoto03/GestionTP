using WebAPI.DTOs;
using WebAPI.Models;

namespace WebAPI.Services
{
    public interface IUserService
    {
        Task<CreateUserDto> CreateUserAsync(CreateUserDto dto);

        Task<List<GetUsersDto>> GetUsersAsync();

        Task<GetUsersDto?> GetUserByIdAsync(int id);

        Task<bool> UpdateUserAsync(int id, UpdateUserDto dto);

        Task<bool> DisableUserAsync(int id);
    }
}
