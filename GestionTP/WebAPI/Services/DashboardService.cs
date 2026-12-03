using WebAPI.DTOs;
using Microsoft.EntityFrameworkCore;

namespace WebAPI.Services
{
    public class DashboardService : IDashboardService
    {


        private readonly WebAPIContext _context;

        public DashboardService(WebAPIContext context)
        {
            _context = context;
        }


        public async Task<IndicatorsDashboardDto> GetDashboardIndicatorsAsync()
        {
            var totalProjects = await _context.Projects.CountAsync();

            var totalTasks = await _context.Tasks.CountAsync();

            var pendingTasks = await _context.Tasks
                .CountAsync(t => t.Status.Name == "Pendiente");

            var inProgressTasks = await _context.Tasks
                .CountAsync(t => t.Status.Name == "En progreso");

            var completedTasks = await _context.Tasks
                .CountAsync(t => t.Status.Name == "Completada");

            return new IndicatorsDashboardDto(totalProjects, totalTasks, pendingTasks, inProgressTasks,completedTasks);
        }
    }
}
