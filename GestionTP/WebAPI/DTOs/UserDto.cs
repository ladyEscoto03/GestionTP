namespace WebAPI.DTOs
{
    public record CreateUserDto(string Name, string Email, string Password);

    public record GetUsersDto(string Name, string Email, DateTime CreatedAt, bool Enabled);

    public record GetUserDto( string Name, string Email,  DateTime CreatedAt, bool Enabled);



}
