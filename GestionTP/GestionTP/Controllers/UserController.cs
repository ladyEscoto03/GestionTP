using GestionTP.DTOs;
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
            var model = users.Select(u => new User
            {
                Id = u.Id,
                Name = u.Name,
                Email = u.Email,
                Role=u.Role,
                CreatedAt = u.CreatedAt,
                Enabled = u.Enabled
            }).ToList();

            return View(model);
        }


        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateUserDto model)
        {
            var result = await _userService.CreateUser(model);

            if (result)
            {
                return RedirectToAction("Index");
            }
            return View(model);
        }

    }
}
