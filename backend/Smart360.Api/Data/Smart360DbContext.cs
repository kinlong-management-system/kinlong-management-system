using Microsoft.EntityFrameworkCore;
using Smart360.Api.Models;

namespace Smart360.Api.Data;

public class Smart360DbContext : DbContext
{
    public Smart360DbContext(DbContextOptions<Smart360DbContext> options) : base(options) { }

    public DbSet<AppUser> Users => Set<AppUser>();
    public DbSet<Client> Clients => Set<Client>();
    public DbSet<Meeting> Meetings => Set<Meeting>();
    public DbSet<FollowUpTask> Tasks => Set<FollowUpTask>();
    public DbSet<Product> Products => Set<Product>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Table names match database/01_schema.sql
        modelBuilder.Entity<AppUser>().ToTable("users");
        modelBuilder.Entity<Client>().ToTable("clients");
        modelBuilder.Entity<Meeting>().ToTable("meetings");
        modelBuilder.Entity<FollowUpTask>().ToTable("follow_up_tasks");
        modelBuilder.Entity<Product>().ToTable("products");

        // A task points to users in two ways, so we say which one is the assignee
        modelBuilder.Entity<FollowUpTask>()
            .HasOne(t => t.Assignee).WithMany().HasForeignKey(t => t.AssigneeId);
    }
}
