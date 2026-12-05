using GestionTP.DTOs;

namespace GestionTP.Services
{
    public interface ITaskService
    {
        Task<CreateTask> CreateTaskAsync(CreateTask dto);

        Task<List<GetTasksDto>> GetTasksAsync();

        Task<List<GetTasksDto>> GetTasksByProjectIdAsync(int id);
        Task<GetTasksDto?> GetTaskByIdAsync(int id);

        Task<bool> UpdateTaskAsync(int id, UpdateTaskDto dto);

        Task<bool> DeleteTaskAsync(int? id);
    }
}
