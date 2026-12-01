using Microsoft.EntityFrameworkCore;

public class WebAPIContext(DbContextOptions<WebAPIContext> options) : DbContext(options)
{
    public DbSet<WebAPI.Models.User> Users { get; set; } = default!;
    public DbSet<WebAPI.Models.Task> Tasks { get; set; } = default!;
    public DbSet<WebAPI.Models.Status> Statuses { get; set; } = default!;
    public DbSet<WebAPI.Models.Role> Roles { get; set; } = default!;
    public DbSet<WebAPI.Models.Project> Projects { get; set; } = default!;
    public DbSet<WebAPI.Models.Priority> Priorities { get; set; } = default!;
}
