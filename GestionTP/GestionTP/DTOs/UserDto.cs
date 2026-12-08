using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace GestionTP.DTOs
{
    
    public record GetUsersDto(int Id, string Name, string Email, string Role,DateTime CreatedAt, bool Enabled);

    public record GetUserDto(int Id, string Name, string Email, DateTime CreatedAt, bool Enabled,string Role);



    public record UpdateUserDto(
        [Display(Name="Nombre")]
    string Name,

        [Display(Name="Correo electrónico")]
    string Email,

        [Display(Name="Rol")]
    string Role,

        [Display(Name="Identificador")]
    int Id
    );

    public record CreateUserDto(
        [Display(Name="Nombre")]
    string Name,

        [Display(Name="Correo electrónico")]
    string Email,

        [Display(Name="Rol")]
    string Role,

        [Display(Name="Contraseña")]
    string Password
    );


}
