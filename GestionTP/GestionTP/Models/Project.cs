using System.Net.NetworkInformation;
using ProjectTask = GestionTP.Models.Task;
namespace GestionTP.Models
{
    public class Project
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime? EstimatedCompletionDate { get; set; }

        public DateTime CreatedAt { get; set; }
        public bool IsDeleted { get; set; }

        public string Status;

        public string ResponsibleUserName { get; set; }

        public List<ProjectTask> TasksList= new List<ProjectTask>();

    }
}
