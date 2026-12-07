using Microsoft.EntityFrameworkCore;
using System.Data;
using System.Security.Claims;
using WebAPI.DTOs;
using WebAPI.Models;
using Task = WebAPI.Models.Task;

namespace WebAPI.Services
{
    public class TaskService : ITaskService
    {
        private readonly WebAPIContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public TaskService(WebAPIContext context, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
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

        public async Task<List<GetTasksDto>> GetTasksAsync()
        {
            var user = _httpContextAccessor.HttpContext!.User;

            int userId = int.Parse(
                user.FindFirst(ClaimTypes.NameIdentifier)!.Value
            );

            string? role = user.FindFirst(ClaimTypes.Role)?.Value;

            bool isAdmin = role == "Administrador";

            return await _context.Tasks
                .Where(t => isAdmin || t.AssignedUserId == userId)
                .Select(t => new GetTasksDto(
                    t.Id,
                    t.Title,
                    t.Description,
                    t.CreatedAt,
                    t.DueDate,
                    t.Status.Name,
                    t.AssignedUser.Name,
                    t.Project.Name,
                    t.Priority.Name,
                    t.AssignedUserId,
                    t.ProjectId,
                    t.PriorityId,
                    t.StatusId
                ))
                .ToListAsync();
        }
        public async Task<GetTasksDto?> GetTaskByIdAsync(int id)
        {
            return await _context.Tasks
                .Where(t => t.Id == id)
                .Select(t => new GetTasksDto(
                    t.Id,
                    t.Title,
                    t.Description,
                    t.CreatedAt,
                    t.DueDate,
                    t.Status.Name,
                    t.AssignedUser.Name,
                    t.Project.Name,
                    t.Priority.Name,
                    t.ProjectId,
                    t.AssignedUserId,
                    t.StatusId,
                    t.PriorityId
                ))
                .FirstOrDefaultAsync();
        }

        public async Task<bool> UpdateTaskAsync(int id, UpdateTaskDto dto)
        {
            var task = await _context.Tasks.FindAsync(id);

            if (task == null)
            {
                return false;
            }

           
        
            task.Title = dto.Title;
            task.Description = dto.Description;
            task.DueDate = dto.DueDate;


            var status = await _context.Statuses.FindAsync(dto.StatusId);
            task.Status = status;

            var user = await _context.Users.FindAsync(dto.AssignedUserId);
            task.AssignedUser = user;

            var priority = await _context.Priorities.FindAsync(dto.PriorityId);
            task.Priority = priority;


            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteTaskAsync(int? id)
        {
            var task = await _context.Tasks.FindAsync(id);
            if (task == null)
            {
                return false;
            }

            _context.Tasks.Remove(task);
            await _context.SaveChangesAsync();

            return true;
        }

        
    }
}
