using Azure.Core;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using WebAPI.DTOs;
using WebAPI.Models;

namespace WebAPI.Services
{
    public class AuthService : IAuthService
    {
        private readonly WebAPIContext _context;

        public AuthService(WebAPIContext context)
        {
            _context = context;
        }
        public async Task<bool> LoginAsync(LoginDto dto)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == dto.Email);

            if (user is null)
            {
                return false;
            }

            if (new PasswordHasher<User>().VerifyHashedPassword( user,user.Password,
                dto.Password) == PasswordVerificationResult.Failed)
            {
                return false;
            }

            return true;
        }

        public async Task<bool> RegisterAsync(RegisterDto dto)
        {
         
            if (await _context.Users.AnyAsync(u => u.Email == dto.Email))
            {
                return false;
            }

            User user = new User();

            user.Name = dto.Name;
            user.Email = dto.Email;
            var hashedPassword = new PasswordHasher<User>().HashPassword(user, dto.Password);
            user.Password = hashedPassword;

            user.CreatedDate = DateTime.Now;
            user.Enabled = true;

            var role = await _context.Roles.Where(r => r.Name == "Cliente").FirstOrDefaultAsync();

            user.Role = role;

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return true;


        }
    }
}
