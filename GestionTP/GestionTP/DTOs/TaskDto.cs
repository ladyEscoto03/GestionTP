using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace GestionTP.DTOs
{



    public record CreateTask(
        [Display(Name="Título")]
    string Title,

        [Display(Name="Descripción")]
    string Description,

        [Display(Name="Fecha de vencimiento")]
    DateTime DueTime,

        [Display(Name="Proyecto")]
    int ProjectId,

        [Display(Name="Usuario asignado")]
    int AssignedUserId,

        [Display(Name="Estado")]
    int StatusId,

        [Display(Name="Prioridad")]
    int PriorityId
    );

    public record UpdateTaskDto(
        [Display(Name="Identificador")]
    int Id,

        [Display(Name="Título")]
    string Title,

        [Display(Name="Descripción")]
    string Description,

        [Display(Name="Fecha de vencimiento")]
    DateTime? DueDate,

        [Display(Name="Estado")]
    int StatusId,

        [Display(Name="Usuario asignado")]
    int AssignedUserId,

        [Display(Name="Prioridad")]
    int PriorityId
    );

    public record GetTasksDto(int Id, string Title, string Description, DateTime CreatedAt, DateTime? DueDate, string Status, string ResponsibleUserName, string Project, string Priority, int ProjectId, int AssignedUserId, int StatusId, int PriorityId);
   
}
