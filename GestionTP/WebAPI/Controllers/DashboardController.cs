using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebAPI.Services;

namespace WebAPI.Controllers
{

    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class DashboardController(IDashboardService _dashboardService, WebAPIContext _context) : ControllerBase
    {

        [HttpGet]
        public async Task<IActionResult> GetIndicators()
        {
            var result = await _dashboardService.GetDashboardIndicatorsAsync();

            return Ok(result);
        }

    }
}
