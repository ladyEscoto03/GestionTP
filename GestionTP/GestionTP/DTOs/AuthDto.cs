using System.ComponentModel;

using System.ComponentModel.DataAnnotations;

namespace GestionTP.DTOs
{
    public record LoginDto(
    [Display(Name="Correo electrónico")]
    string Email,

    [Display(Name ="Contraseña")]
    string Password
        );

    public record RegisterDto(
        [Display(Name ="Nombre")]
    string Name,

        [Display(Name ="Correo electrónico")]
    string Email,

        [Display(Name ="Contraseña")]
    string Password
    );
    public record LoginResponseDto(string Token);
}
