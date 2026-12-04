using System.Net.NetworkInformation;

namespace GestionTP.Models
{
    public class Task
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? DueDate { get; set; }
        public string ProjectName { get; set; }
        public string AssignedUserName { get; set; }
        public string Status { get; set; }
        public string PriorityName { get; set; }

    }
}
