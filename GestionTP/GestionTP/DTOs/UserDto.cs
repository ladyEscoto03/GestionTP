namespace GestionTP.DTOs
{
    public record CreateUserDto(string Name, string Email, string Role, string Password);

    public record GetUsersDto(int Id, string Name, string Email, string Role,DateTime CreatedAt, bool Enabled);

    public record GetUserDto(int Id, string Name, string Email, DateTime CreatedAt, bool Enabled,string Role);


    public record UpdateUserDto(string Name, string Email, bool Enabled, string Role, int Id);

}
