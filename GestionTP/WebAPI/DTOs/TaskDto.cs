namespace WebAPI.DTOs
{
    public record CreateTask(string Title, string Description, DateTime DueTime, int ProjectId, int AssignedUserId, int StatusId, int PriorityId);
}
