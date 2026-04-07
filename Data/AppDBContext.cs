using BugTracker.Models;
using Microsoft.EntityFrameworkCore;

namespace BugTracker.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Bug> Bugs { get; set; }
    public DbSet<Project> Projects { get; set; }
    public DbSet<User> Users { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Bug>()
            .HasOne(b => b.ReportedBy)
            .WithMany(u => u.ReportedBugs)
            .HasForeignKey(b => b.ReportedById)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<Bug>()
            .HasOne(b => b.AssignedTo)
            .WithMany(u => u.AssignedBugs)
            .HasForeignKey(b => b.AssignedToId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}