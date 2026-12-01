using WebAPI.DTOs;
using WebAPI.Models;

namespace WebAPI.Services
{
    public interface IUserService
    {
        Task<User> CreateUserAsync(CreateUserDto dto);
    }
}
