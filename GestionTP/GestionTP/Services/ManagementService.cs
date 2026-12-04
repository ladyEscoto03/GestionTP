using GestionTP.DTOs;

namespace GestionTP.Services
{
    public class ManagementService : IManagementService
    {
        private readonly HttpClient _httpClient;

        public ManagementService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }
        public Task<List<PriorityManagementDto>> GetPrioritiesManagementAsync()
        {
            throw new NotImplementedException();
        }

        public Task<List<StatusManagementDto>> GetStatusesManagementAsync()
        {
            throw new NotImplementedException();
        }

        public Task<List<UserManagementDto>> GetUsersManagementAsync()
        {
            throw new NotImplementedException();
        }
    }
}
