using WebAPI.DTOs;

namespace WebAPI.Services
{
    public interface ITaskService
    {
        Task<CreateTask> CreateTaskAsync(CreateTask dto);

        Task<List<GetTasksDto>> GetTasksAsync();

        Task<GetTasksDto?> GetTaskByIdAsync(int id);

        Task<bool> UpdateTaskAsync(int id, UpdateTaskDto dto);

        Task<bool> DeleteTaskAsync(int? id);
    }
}
