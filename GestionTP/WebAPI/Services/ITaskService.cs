using WebAPI.DTOs;

namespace WebAPI.Services
{
    public interface ITaskService
    {
        Task<CreateTask> CreateTaskAsync(CreateTask dto);
    }
}
