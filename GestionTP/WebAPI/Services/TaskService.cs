using System.Data;
using WebAPI.DTOs;
using WebAPI.Models;
using Task = WebAPI.Models.Task;

namespace WebAPI.Services
{
    public class TaskService : ITaskService
    {
        private readonly WebAPIContext _context;

        public TaskService(WebAPIContext context)
        {
            _context = context;
        }
        public async Task<CreateTask> CreateTaskAsync(CreateTask dto)
        {
            Task task = new Task();


            task.Title = dto.Title;
            task.Description = dto.Description;
            task.CreatedAt = DateTime.Now;
            task.DueDate = dto.DueTime;
            
            var project = await _context.Projects.FindAsync(dto.ProjectId);
            task.Project = project;

            var ResponsibleUser = await _context.Users.FindAsync(dto.AssignedUserId);
            task.AssignedUser = ResponsibleUser;

            var status = await _context.Statuses.FindAsync(dto.StatusId);
            task.Status = status;

            var priority = await _context.Priorities.FindAsync(dto.PriorityId);
            task.Priority = priority;


            _context.Tasks.Add(task);
            await _context.SaveChangesAsync();

            return dto;
        }
    }
}
