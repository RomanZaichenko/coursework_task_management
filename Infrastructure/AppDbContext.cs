using Microsoft.EntityFrameworkCore;
using Core.Models;

namespace Infrastructure
{
  public class AppDbContext : DbContext
  {
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Project> Projects => Set<Project>();
    public DbSet<TaskItem> Tasks => Set<TaskItem>();
    public DbSet<Comment> Comments => Set<Comment>();
    public DbSet<ProjectMember> ProjectMembers => Set<ProjectMember>();


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
      modelBuilder.Entity<ProjectMember>()
        .HasKey(pm => new {pm.ProjectId, pm.UserId});

      modelBuilder.Entity<Project>()
        .HasMany(project => project.Tasks)
        .WithOne()
        .HasForeignKey(task => task.ProjectId)
        .OnDelete(DeleteBehavior.Cascade);

      base.OnModelCreating(modelBuilder);

    }
  }
}
