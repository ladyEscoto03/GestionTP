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
        public async Task<CreateUserDto> CreateUserAsync(CreateUserDto dto)
        {
            User user= new User();

            user.Name= dto.Name;
            user.Email= dto.Email;
            user.Password= dto.Password;
            user.CreatedDate= DateTime.Now;
            user.Enabled= true;

            var role = await _context.Roles.FindAsync(1);


            user.Role = role;

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return dto;
        }
    }
}
