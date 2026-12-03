using GestionTP.Models;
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
            var users = await _userService.GetUsers();
            var model = users.Select(u => new UserViewModel
            {
                Id = u.Id,
                Name = u.Name,
                Email = u.Email,
                CreatedAt = u.CreatedAt,
                Enabled = u.Enabled
            }).ToList();

            return View(model);

         
        }

    }
}
