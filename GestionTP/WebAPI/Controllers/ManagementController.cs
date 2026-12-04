using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebAPI.Services;

namespace WebAPI.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class ManagementController(IManagementService _managementService, WebAPIContext _context) : ControllerBase
    {
        [HttpGet("managementUsers")]
        public async Task<IActionResult> GetUsersManagement()
        {
            var users = await _managementService.GetUsersManagementDtoAsync();

            return Ok(users);
        }
        [HttpGet("managementStatuses")]
        public async Task<IActionResult> GetStatusesManagement()
        {
            var statuses = await _managementService.GetStatusesManagementDtoAsync();

            return Ok(statuses);
        }
        [HttpGet("managementPriority")]
        public async Task<IActionResult> GetPrioritiesManagement()
        {
            var priorities = await _managementService.GetPrioritiesManagementDtoAsync();

            return Ok(priorities);
        }
    }
}
