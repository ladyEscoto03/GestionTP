using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace WebAPI.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }

        public string Email { get; set; }
        public string Password { get; set; }

        public DateTime CreatedDate { get; set; }

        public bool Enabled { get; set; }

        public int RoleId { get; set; }

        public Role Role { get; set; }

        public ICollection<Project> ResponsibleProjects { get; set; } = new List<Project>();
        public ICollection<Task> AssignedTasks { get; set; } = new List<Task>();
    }
}
