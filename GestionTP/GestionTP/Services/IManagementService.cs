using GestionTP.DTOs;

namespace GestionTP.Services
{
    public interface IManagementService
    {
        Task<List<UserManagementDto>> GetUsersManagementAsync();
        Task<List<StatusManagementDto>> GetStatusesManagementAsync();
        Task<List<PriorityManagementDto>> GetPrioritiesManagementAsync();
    }
}
