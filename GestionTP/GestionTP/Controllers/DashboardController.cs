using GestionTP.Services;
using Microsoft.AspNetCore.Mvc;

namespace GestionTP.Controllers
{
    public class DashboardController : Controller
    {
        private readonly IDashboardService _dashboardService;


        public DashboardController(IDashboardService dashboardService)
        {
           _dashboardService= dashboardService;
        }
        public IActionResult Index()
        {
            return View();
        }
    }
}
