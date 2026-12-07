using Microsoft.EntityFrameworkCore;
using WebAPI.DTOs;

namespace WebAPI.Services
{
    public class ManagementService : IManagementService
    {
        private readonly WebAPIContext _context;

        public ManagementService(WebAPIContext context)
        {
            _context = context;
        }
        public async Task<List<PriorityManagementDto>> GetPrioritiesManagementDtoAsync()
        {
            var priorities = await _context.Priorities
                .Select(priority => new PriorityManagementDto(
                    priority.Id,
                    priority.Name
                ))
                .ToListAsync();

            return priorities;
        }

        public async Task<List<StatusManagementDto>> GetStatusesManagementDtoAsync()
        {
            var statuses = await _context.Statuses
                .Select(status => new StatusManagementDto(
                    status.Id,
                    status.Name + " - "+ status.ApplicationEntity
                ))
                .ToListAsync();

            return statuses;
        }

        public async Task<List<UserManagementDto>> GetUsersManagementDtoAsync()
        {
            var users = await _context.Users.Where(user => user.Enabled==true &&(user.Role.Name=="Administrador"|| user.Role.Name=="Tecnico") )
                .Select(user => new UserManagementDto(
                    user.Id,
                    user.Name,
                    user.Email
                )).ToListAsync();

            return users;
        }
    }
}
