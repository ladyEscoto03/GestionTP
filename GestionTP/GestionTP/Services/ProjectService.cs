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


        Task<CreatedProjectDto> IProjectService.CreateProjectAsync(CreatedProjectDto dto)
        {
            throw new NotImplementedException();
        }

        Task<bool> IProjectService.DisableProjectAsync(int id)
        {
            throw new NotImplementedException();
        }

        Task<GetProjectsDto?> IProjectService.GetProjectByIdAsync(int id)
        {
            throw new NotImplementedException();
        }

        Task<List<GetProjectsDto>> IProjectService.GetProjectsAsync()
        {
            throw new NotImplementedException();
        }

        Task<bool> IProjectService.UpdateProjectAsync(int id, UpdateProjectDto dto)
        {
            throw new NotImplementedException();
        }
    }
}
