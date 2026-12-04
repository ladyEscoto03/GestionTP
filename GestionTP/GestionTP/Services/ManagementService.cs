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
        public async Task<List<PriorityManagementDto>> GetPrioritiesManagementAsync()
        {
            return await _httpClient.GetFromJsonAsync<List<PriorityManagementDto>>("api/management/managementPriority") ?? new List<PriorityManagementDto>();
        }

        public async Task<List<StatusManagementDto>> GetStatusesManagementAsync()
        {
            return await _httpClient.GetFromJsonAsync<List<StatusManagementDto>>("api/management/managementStatuses") ?? new List<StatusManagementDto>();
        }

        public async Task<List<UserManagementDto>> GetUsersManagementAsync()
        {
            return await _httpClient.GetFromJsonAsync<List<UserManagementDto>>("api/management/managementUsers") ?? new List<UserManagementDto>();
        }

    }
}
