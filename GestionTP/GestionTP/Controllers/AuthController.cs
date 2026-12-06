using Microsoft.AspNetCore.Mvc;

namespace GestionTP.Controllers
{
    public class AuthController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
