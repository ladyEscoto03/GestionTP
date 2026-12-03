namespace WebAPI.DTOs
{
    public record Indicators(int TotalProjects, int TotalTasks, int PendingTasks, int InProgressTasks, int CompletedTasks);
}
