using WebAPI.DTOs;
using WebAPI.Models;

namespace WebAPI.Services
{
    public class ProjectService : IProjectService
    {

        private readonly WebAPIContext _context;

        public ProjectService(WebAPIContext context)
        {
            _context = context;
        }

        public async Task<CreatedProjectDto> CreateProjectAsync(CreatedProjectDto dto)
        {
           Project project = new Project();

            project.Name = dto.Name; 
            project.Description = dto.Description;
            project.CreatedAt= DateTime.Now;
            project.StartDate= dto.StartDate;
            project.EstimatedCompletionDate= dto.EstimatedCompletionDate;

            var Status = await _context.Statuses.FindAsync(dto.StatusId);

            project.Status = Status;

            var ResponsibleUser = await _context.Users.FindAsync(dto.ResponsibleUserId);

            project.ResponsibleUser = ResponsibleUser;

            _context.Projects.Add(project);
            await _context.SaveChangesAsync();

            return dto;


        }
       
    }
}
