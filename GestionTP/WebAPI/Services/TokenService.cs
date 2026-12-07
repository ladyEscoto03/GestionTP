using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using System.Text;
using WebAPI.Models;

namespace WebAPI.Services
{
    public class TokenService : ITokenService
    {
        private readonly IConfiguration configuration;
        
        public TokenService(IConfiguration configuration) { 
            this.configuration = configuration;
        }



        public string GenerateTokenAsync(string email, string role,int id,string name)
        {
            var key = configuration["Jwt:Secret"]!;

            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));

            var credentials = new SigningCredentials(
                securityKey,
                SecurityAlgorithms.HmacSha256
            );

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new System.Security.Claims.ClaimsIdentity([
                    new Claim(ClaimTypes.Email, email),
                    new Claim(ClaimTypes.Role, role),
                    new Claim(ClaimTypes.NameIdentifier,id.ToString()),
                     new Claim(ClaimTypes.Name, name),
                ]),

                Expires = DateTime.UtcNow.AddMinutes(
                    Convert.ToInt32(configuration["Jwt:TokenExpiryInMinutes"])
                ),

                SigningCredentials = credentials,
                Issuer = configuration["Jwt:Issuer"],
                Audience = configuration["Jwt:Audience"]
            };

            var tokenHandler = new JsonWebTokenHandler();
            var token = tokenHandler.CreateToken(tokenDescriptor); // jwt

            return token;
        }


    }
}
