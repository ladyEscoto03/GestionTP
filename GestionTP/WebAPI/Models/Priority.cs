using System.ComponentModel.DataAnnotations;

namespace WebAPI.Models
{
    public class Priority
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }

        public ICollection<Task> Tasks { get; set; } = new List<Task>();
    }
}
