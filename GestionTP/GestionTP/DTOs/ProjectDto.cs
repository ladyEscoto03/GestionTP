
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace GestionTP.DTOs
{
   
    public record GetProjectsDto(int Id, string Name, string Description, DateTime StartDate, DateTime? EstimatedCompletionDate, DateTime CreatedAt, string Status, int  StatusId, string ResponsibleUserName, int ResponsibleUserId, List<GetTasksDto>?ListTasks);


    public record CreatedProjectDto(
    [Display(Name="Nombre del proyecto")]
    string Name,

    [Display(Name="Descripción")]
    string Description,

    [Display(Name="Fecha de inicio")]
    DateTime StartDate,

    [Display(Name="Fecha estimada de finalización")]
    DateTime? EstimatedCompletionDate,

    [Display(Name="Estado")]
    int StatusId,

    [Display(Name="Responsable")]
    int ResponsibleUserId
);

    public record UpdateProjectDto(
        [Display(Name="Identificador")]
    int Id,

        [Display(Name="Nombre del proyecto")]
    string Name,

        [Display(Name="Descripción")]
    string Description,

        [Display(Name="Fecha de inicio")]
    DateTime StartDate,

        [Display(Name="Fecha estimada de finalización")]
    DateTime? EstimatedCompletionDate,

        [Display(Name="Estado")]
    int StatusId,

        [Display(Name="Responsable")]
    int ResponsibleUserId
    );
}
