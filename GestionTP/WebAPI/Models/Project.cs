using System.ComponentModel.DataAnnotations;

namespace WebAPI.Models
{
    public class Project
    {
        [Key]
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime? EstimatedCompletionDate { get; set; }

        public DateTime CreatedAt { get; set; }
        public bool IsDeleted { get; set; }

        public int StatusId { get; set; }
        public Status Status { get; set; } = null!;

        public int ResponsibleUserId { get; set; }
        public User ResponsibleUser { get; set; } = null!;

        public ICollection<Task> Tasks { get; set; } = new List<Task>();

    }
}
