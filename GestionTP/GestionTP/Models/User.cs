using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace GestionTP.Models
{
    public class User
    {
        public int Id { get; set; }

        [DisplayName("Nombre")]
        [Required(ErrorMessage = "El nombre es obligatorio.")]
        public string Name { get; set; }
        [DisplayName("Correo")]
        [EmailAddress(ErrorMessage = "Ingrese un correo electrónico válido.")]
        [Required(ErrorMessage = "El correo es obligatorio.")]
        public string Email { get; set; }

        [DisplayName("Rol")]
        public string Role { get; set; }

        [Display(Name = "Contraseña")]
        [Required(ErrorMessage = "La contraseña es obligatoria.")]
        [StringLength(12, MinimumLength = 6,ErrorMessage = "La contraseña debe tener entre 6 y 12 caracteres.")]
        public string Password { get; set; }
        [DisplayName("Creación")]
        public DateTime CreatedAt { get; set; }
        [DisplayName("Activo")]
        public bool Enabled { get; set; }

    }
}
