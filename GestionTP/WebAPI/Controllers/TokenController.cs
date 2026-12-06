using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebAPI.Services;

namespace WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TokenController(ITokenService _tokenService, WebAPIContext _context) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> Get (string email, string password)
        {
            if (email == "user@gmail.com" && password=="123") { 
                var userToken =  _tokenService.GenerateTokenAsync(email, password);
                return Ok(new { token = userToken });
            }
          

            return Unauthorized();//401
        }
    }
}
