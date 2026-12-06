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
        public IActionResult Get (string email, string password)
        {
            return Unauthorized();//401
        }
    }
}
