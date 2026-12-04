using WebAPI.DTOs;

namespace WebAPI.Services
{
    public class ManagementService : IManagement
    {
        public Task<PriorityManagementDto> GetPriorityManagementDtoAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task<StatusManagementDto> GetStatusManagementDtoAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task<UserManagementDto> GetUserManagementDtoAsync(int id)
        {
            throw new NotImplementedException();
        }
    }
}
