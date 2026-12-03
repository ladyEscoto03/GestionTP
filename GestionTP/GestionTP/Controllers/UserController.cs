using GestionTP.Services;
using Microsoft.AspNetCore.Mvc;

namespace GestionTP.Controllers
{
    public class UserController : Controller
    {

        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        public async Task<IActionResult> Index()
        {
            var usuarios = await _userService.GetUsers();

            return View(usuarios);
        }

    }
}
