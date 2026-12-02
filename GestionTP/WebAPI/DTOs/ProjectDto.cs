namespace WebAPI.DTOs
{
    public record CreatedProjectDto(string Name, string Description, DateTime StartDate, DateTime? EstimatedCompletionDate, int StatusId,int ResponsibleUserId);

}
