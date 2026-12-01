using System.ComponentModel.DataAnnotations;

namespace WebAPI.Models
{
    public class Status
    {
        [Key]
        public int Id { get; set; }

        public string Name { get; set; }

        public string ApplicationEntity { get; set; }

        public ICollection<Project> Projects { get; set; } = new List<Project>();
        public ICollection<Task> Tasks { get; set; } = new List<Task>();
    }
}
