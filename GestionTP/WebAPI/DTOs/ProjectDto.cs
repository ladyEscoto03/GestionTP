using WebAPI.Models;


namespace WebAPI.DTOs
{
    public record CreatedProjectDto(string Name, string Description, DateTime StartDate, DateTime? EstimatedCompletionDate, int StatusId,int ResponsibleUserId);
    public record GetProjectsDto(int Id, string Name, string Description, DateTime StartDate, DateTime? EstimatedCompletionDate, DateTime CreatedAt, string Status, string ResponsibleUserName, List<GetTasksDto>? ListTasks);
    public record UpdateProjectDto(int Id, string Name, string Description, DateTime StartDate, DateTime? EstimatedCompletionDate, int StatusId, int ResponsibleUserId);

}
