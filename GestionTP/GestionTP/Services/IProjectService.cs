using GestionTP.DTOs;

namespace GestionTP.Services
{
    public interface IProjectService
    {
        Task<bool> CreateProjectAsync(CreatedProjectDto dto);
        Task<List<GetProjectsDto>> GetProjectsAsync();
        Task<GetProjectsDto?> GetProjectByIdAsync(int id);
        Task<bool> UpdateProjectAsync(int id, UpdateProjectDto dto);

        Task<bool> DisableProjectAsync(int id);

        Task<List<GetTasksDto>> GetTasksByProjectIdAsync(int id);
    }
}
