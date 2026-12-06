using Azure.Core;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebAPI.DTOs;
using WebAPI.Models;
using WebAPI.Services;

namespace WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController (IAuthService authService) : ControllerBase
    {

        [HttpPost("Register")]
        public async Task<ActionResult<RegisterDto>> Register(RegisterDto dto)
        {
            var user = await authService.RegisterAsync(dto);

            if (user ==false)
            {
                return BadRequest("El correo ya está asociado a una cuenta");
            }
              
            
            return Ok(user);
        }



    }
}
