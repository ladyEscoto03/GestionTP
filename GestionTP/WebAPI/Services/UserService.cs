using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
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
           

            var hashedPassword = new PasswordHasher<User>().HashPassword(user, dto.Password);
            user.Password = hashedPassword;
            user.CreatedDate= DateTime.Now;
            user.Enabled= true;

            var role = await _context.Roles.Where(r=>r.Name==dto.Role).FirstOrDefaultAsync();


            user.Role = role;

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return dto;
        }
        public async Task<List<GetUsersDto>> GetUsersAsync()
        {

            return await _context.Users .Where(u => u.Enabled) .Select(u => new GetUsersDto(
                u.Id,
                u.Name,
                u.Email,
                u.Role.Name,
                u.CreatedDate,
                u.Enabled
                )).ToListAsync();
        }
        public async Task<GetUserDto?> GetUserByIdAsync(int id)
        {
            var user = await _context.Users.Include(u => u.Role).FirstOrDefaultAsync(u => u.Id == id);

            if (user == null)
            {
                return null;
            }

            return new GetUserDto(
                user.Id,
                user.Name,
                user.Email,
                user.CreatedDate,
                user.Enabled,
                user.Role.Name
            );

        }
        public async Task<bool> UpdateUserAsync(int id, UpdateUserDto dto)
        {
            var user = await _context.Users.FindAsync(id);

            if (user == null)
            {
                return false;
            }

            user.Name = dto.Name;
            user.Email = dto.Email;
   




            var role = await _context.Roles.Where(r => r.Name == dto.Role).FirstOrDefaultAsync();


            user.Role = role;


            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DisableUserAsync(int id)
        {
            var user = await _context.Users.FindAsync(id);

            if (user == null)
            {
                return false;
            }

            user.Enabled = false;

            await _context.SaveChangesAsync();

            return true;
        }

    }
}
