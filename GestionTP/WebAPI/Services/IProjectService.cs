using WebAPI.DTOs;

namespace WebAPI.Services
{
    public interface IProjectService
    {
        Task<CreatedProjectDto> CreateProjectAsync(CreatedProjectDto dto);
        Task<List<GetProjectsDto>> GetProjectsAsync();
        Task<GetProjectsDto?> GetProjectByIdAsync(int id);
        Task<bool> UpdateProjectAsync(int id, UpdateProjectDto dto);
        Task<List<GetTasksDto>> GetTasksByProjectIdAsync(int id);
        Task<bool> DisableProjectAsync(int id);

    }
}
