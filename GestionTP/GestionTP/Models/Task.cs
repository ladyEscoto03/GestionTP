using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Net.NetworkInformation;

namespace GestionTP.Models
{
    public class Task
    {
        public int Id { get; set; }

        [DisplayName("Título")]
        [Required(ErrorMessage = "El título es obligatorio.")]
        public string Title { get; set; } = string.Empty;
        [DisplayName("Descripción")]
        public string? Description { get; set; }

        [DisplayName("Creación")]
        public DateTime CreatedAt { get; set; }

        [DisplayName("Fecha final")]
        [Required(ErrorMessage = "Fecha aproximada de finalización es obligatoria.")]
        public DateTime? DueDate { get; set; }

        [DisplayName("Nombre del proyecto")]
        [Required(ErrorMessage = "El nombre de la tarea es obligatoria")]
        public string ProjectName { get; set; }

        [DisplayName("Encargado")]
        [Required(ErrorMessage = "Asignar tarea a un usuario es obligatorio")]
        public string AssignedUserName { get; set; }

        [DisplayName("Estado")]
        [Required(ErrorMessage = "El estado es obligatorio.")]
        public string Status { get; set; }

        [DisplayName("Prioridad")]
        [Required(ErrorMessage = "La prioridad es obligatoria.")]
        public string PriorityName { get; set; }

    }
}
