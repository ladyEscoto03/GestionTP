using WebAPI.DTOs;

namespace WebAPI.Services
{
    public interface IManagement
    {
        Task<UserManagementDto> GetUserManagementDtoAsync(int id);
        Task<StatusManagementDto> GetStatusManagementDtoAsync(int id);
        Task<PriorityManagementDto> GetPriorityManagementDtoAsync(int id);
    }
}
