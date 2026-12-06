using Microsoft.AspNetCore.Mvc;

namespace GestionTP.Controllers
{
    public class DashboardController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
