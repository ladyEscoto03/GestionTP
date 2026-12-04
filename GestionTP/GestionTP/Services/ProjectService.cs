using GestionTP.DTOs;

namespace GestionTP.Services
{
    public class ProjectService : IProjectService
    {
        private readonly HttpClient _httpClient;

        public ProjectService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public Task<CreatedProjectDto> CreateProjectAsync(CreatedProjectDto dto)
        {
            throw new NotImplementedException();
        }

        public Task<bool> DisableProjectAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task<GetProjectsDto?> GetProjectByIdAsync(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<List<GetProjectsDto>> GetProjectsAsync()
        {
            var response = await _httpClient
            .GetFromJsonAsync<List<GetProjectsDto>>("api/Projects");

            return response ?? new List<GetProjectsDto>();
        }

        public Task<bool> UpdateProjectAsync(int id, UpdateProjectDto dto)
        {
            throw new NotImplementedException();
        }
    }
}
