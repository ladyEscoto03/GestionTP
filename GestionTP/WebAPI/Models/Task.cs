using System.ComponentModel.DataAnnotations;

namespace WebAPI.Models
{
    public class Task
    {
        [Key]
        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public string? Description { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? DueDate { get; set; }


        public int ProjectId { get; set; }
        public Project Project { get; set; } = null!;

        public int AssignedUserId { get; set; }
        public User AssignedUser { get; set; } = null!;

        public int StatusId { get; set; }
        public Status Status { get; set; } = null!;

        public int PriorityId { get; set; }
        public Priority Priority { get; set; } = null!;
    }
}
