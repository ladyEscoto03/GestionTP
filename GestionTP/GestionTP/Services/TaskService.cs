using GestionTP.DTOs;

namespace GestionTP.Services
{
    public class TaskService : ITaskService
    {
        public Task<CreateTask> CreateTaskAsync(CreateTask dto)
        {
            throw new NotImplementedException();
        }

        public Task<bool> DeleteTaskAsync(int? id)
        {
            throw new NotImplementedException();
        }

        public Task<GetTasksDto?> GetTaskByIdAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task<List<GetTasksDto>> GetTasksAsync()
        {
            throw new NotImplementedException();
        }

        public Task<List<GetTasksDto>> GetTasksByProjectIdAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task<bool> UpdateTaskAsync(int id, UpdateTaskDto dto)
        {
            throw new NotImplementedException();
        }
    }
}
