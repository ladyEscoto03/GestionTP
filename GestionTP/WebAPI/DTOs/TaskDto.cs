namespace WebAPI.DTOs
{
    public record CreateTask(string Title, string Description, DateTime DueTime, int ProjectId, int AssignedUserId, int StatusId, int PriorityId);

    public record GetTasksDto(int Id, string    Title, string Description, DateTime CreatedAt, DateTime? DueDate, string Status, string ResponsibleUserName,string Project,string Priority);
    public record UpdateTaskDto(int Id, string Title, string Description, DateTime CreatedAt, DateTime? DueDate, int StatusId, int ResponsibleUserId, int ProjectId, string PriorityId);
}
