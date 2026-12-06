using GestionTP.DTOs;
using GestionTP.Services;
using Microsoft.AspNetCore.Mvc;

namespace GestionTP.Controllers
{
    public class AuthController : Controller
    {

        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }


        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            if (!ModelState.IsValid)
                return View(dto);

            var result = await _authService.LoginAsync(dto);

            if (!result)
            {
                ModelState.AddModelError(
                    "","Correo y/o contraseña incorrecta"
                );

                return View(dto);
            }

            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterDto dto)
        {
            if (!ModelState.IsValid)
            {
                return View(dto);
            }
                

            var result = await _authService.RegisterAsync(dto);

            if (!result)
            {
                ModelState.AddModelError(
                    "",
                    "No se pudo registrar el usuario. Comprueba si el correo ya existe."
                );

                return View(dto);
            }
            return RedirectToAction("Login");
        }


        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await _authService.LogoutAsync();

            return RedirectToAction("Login");
        }
    }
}
