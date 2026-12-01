using WebAPI.DTOs;
using WebAPI.Models;

namespace WebAPI.Services
{
    public class UserService : IUserService
    {
        private readonly WebAPIContext _context;

        public UserService(WebAPIContext context)
        {
            _context = context;
        }
        public async Task<User> CreateUserAsync(CreateUserDto dto)
        {
            User user= new User();

            user.Name= dto.Name;
            user.Email= dto.Email;
            user.Password= dto.Password;
            user.CreatedDate= DateTime.Now;
            user.Enabled= true;
            user.RoleId = 1;

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return user;
        }
    }
}
