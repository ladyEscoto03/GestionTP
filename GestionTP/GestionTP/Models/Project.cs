using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Net.NetworkInformation;
using ProjectTask = GestionTP.Models.Task;
namespace GestionTP.Models
{
    public class Project
    {
        public int Id { get; set; }

        [DisplayName("Nombre")]
        [Required(ErrorMessage = "El nombre del proyecto es obligatorio.")]
        public string Name { get; set; } = string.Empty;

        [DisplayName("Descripción")]
        public string? Description { get; set; }

        [DisplayName("Fecha inicio")]
        [Required(ErrorMessage = "Fecha de inicio es obligatoria.")]
        public DateTime StartDate { get; set; }

        [DisplayName("Fecha estimada de finalización")]
        [Required(ErrorMessage = "Fecha aproximada de finalización es obligatoria.")]
        public DateTime? EstimatedCompletionDate { get; set; }

        [DisplayName("Creación")]
        public DateTime CreatedAt { get; set; }

        [DisplayName("Nombre del usuario")]
        public bool IsDeleted { get; set; }

        [Display(Name = "Estado")]
        [Required(ErrorMessage = "El estado es obligatorio.")]
        public string Status;

        [DisplayName("Encargado")]
        [Required(ErrorMessage = "Asignar tarea a un usuario es obligatorio")]
        public string ResponsibleUserName { get; set; }

        public List<ProjectTask> TasksList= new List<ProjectTask>();

    }
}
