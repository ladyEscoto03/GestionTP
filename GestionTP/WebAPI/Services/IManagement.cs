using WebAPI.DTOs;

namespace WebAPI.Services
{
    public interface IManagement
    {
        Task<List<UserManagementDto>> GetUsersManagementDtoAsync();
        Task<List<StatusManagementDto>> GetStatusesManagementDtoAsync();
        Task<List<PriorityManagementDto>> GetPrioritiesManagementDtoAsync();
    }
}
