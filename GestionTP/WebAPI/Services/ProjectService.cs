using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using WebAPI.DTOs;
using WebAPI.Models;

namespace WebAPI.Services
{
    public class ProjectService : IProjectService
    {

        private readonly WebAPIContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;
        public ProjectService(WebAPIContext context, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<CreatedProjectDto> CreateProjectAsync(CreatedProjectDto dto)
        {
           Project project = new Project();

            project.Name = dto.Name; 
            project.Description = dto.Description;
            project.CreatedAt= DateTime.Now;
            project.StartDate= dto.StartDate;
            project.EstimatedCompletionDate= dto.EstimatedCompletionDate;

            var status = await _context.Statuses.FirstOrDefaultAsync(e => e.Name == "Pendiente");

            project.Status = status;

            var ResponsibleUser = await _context.Users.FindAsync(dto.ResponsibleUserId);

            project.ResponsibleUser = ResponsibleUser;

            _context.Projects.Add(project);
            await _context.SaveChangesAsync();

            return dto;


        }

        public async Task<List<GetProjectsDto>> GetProjectsAsync()
        {
            var user = _httpContextAccessor.HttpContext!.User;

            int userId = int.Parse(
                user.FindFirst(ClaimTypes.NameIdentifier)!.Value
            );

            string? role = user.FindFirst(ClaimTypes.Role)?.Value;

            bool isAdmin = role == "Administrador";

            return await _context.Projects
                .Where(p => !p.IsDeleted)
                .Where(p => isAdmin ||
                    p.ResponsibleUserId == userId ||
                    p.Tasks.Any(t => t.AssignedUserId == userId)
                )
                .Select(p => new GetProjectsDto(
                    p.Id,
                    p.Name,
                    p.Description,
                    p.StartDate,
                    p.EstimatedCompletionDate,
                    p.CreatedAt,
                    p.Status.Name,
                    p.StatusId,
                    p.ResponsibleUser.Name,
                    p.ResponsibleUserId,
                    p.Tasks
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
                        )).ToList()
                ))
                .ToListAsync();
        }
        public async Task<GetProjectsDto?> GetProjectByIdAsync(int id)
        {
            return await _context.Projects.Where(p => p.IsDeleted == false&& p.Id==id).Select(p => new GetProjectsDto(
                     p.Id,
                     p.Name,
                     p.Description,
                     p.StartDate,
                     p.EstimatedCompletionDate,
                     p.CreatedAt,
                     p.Status.Name,
                     p.StatusId,
                     p.ResponsibleUser.Name,
                     p.ResponsibleUserId,
                     p.Tasks.Select(t => new GetTasksDto(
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
                    )).ToList()
                     )).FirstOrDefaultAsync();
        }

        public async Task<bool> UpdateProjectAsync(int id, UpdateProjectDto dto)
        {
            var project = await _context.Projects.FindAsync(id);

            if (project == null)
            {
                return false;
            }
            project.Name = dto.Name;
            project.Description= dto.Description;

            project.StartDate = dto.StartDate;

            project.EstimatedCompletionDate = dto.EstimatedCompletionDate;

            var status= await _context.Statuses.FindAsync(dto.StatusId);
            var user = await _context.Users.FindAsync(dto.ResponsibleUserId);

            project.Status = status;

            project.ResponsibleUser = user;

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DisableProjectAsync(int id)
        {
            var project = await _context.Projects.FindAsync(id);

            if (project == null)
            {
                return false;
            }

            project.IsDeleted = true;

            await _context.SaveChangesAsync();

            return true;
        }



        public async Task<List<GetTasksDto>> GetTasksByProjectIdAsync(int id)
        {
            return await _context.Tasks.Where(t => t.ProjectId == id).Select(t => new GetTasksDto(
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
               )).ToListAsync();
        }
    }
}
