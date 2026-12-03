using Microsoft.AspNetCore.Mvc;

namespace GestionTP.Controllers
{
    public class UserController : Controller
    {


        public IActionResult Index()
        {
            return View();
        }
    }
}
