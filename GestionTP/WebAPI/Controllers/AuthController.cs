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

        [HttpPost("register")]
        public async Task<ActionResult<RegisterDto>> Register(RegisterDto dto)
        {
            var user = await authService.RegisterAsync(dto);

            if (user ==false)
            {
                return BadRequest("El correo ya está asociado a una cuenta");
            }
               
            return Ok(user);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            var token = await authService.LoginAsync(dto);

            if (token is null)
                return Unauthorized("Correo y/o contraseña incorrecta");

            return Ok(new { token });
        }


    }
}
