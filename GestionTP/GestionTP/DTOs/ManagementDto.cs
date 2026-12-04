namespace GestionTP.DTOs
{
    public record StatusManagementDto(int Id, string Name);
    public record PriorityManagementDto(int Id, string Name);
    public record UserManagementDto(int Id, string Name,string Email);
}
