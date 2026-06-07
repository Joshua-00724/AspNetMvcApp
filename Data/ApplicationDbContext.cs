using AspNetMvcApp.Models;
using Microsoft.EntityFrameworkCore;

namespace AspNetMvcApp.Data;

/// <summary>
/// Entity Framework Core DbContext for the Task Manager application
/// </summary>
public class ApplicationDbContext : DbContext
{
    /// <summary>
    /// Initializes a new instance of the ApplicationDbContext
    /// </summary>
    /// <param name="options">The DbContext options</param>
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    /// <summary>
    /// DbSet for Task entities
    /// </summary>
    public DbSet<Models.Task> Tasks { get; set; } = null!;

    /// <summary>
    /// Configures the model when building the context
    /// </summary>
    /// <param name="modelBuilder">The model builder</param>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure Task entity
        modelBuilder.Entity<Models.Task>()
            .HasKey(t => t.Id);

        // Add indexes for common queries
        modelBuilder.Entity<Models.Task>()
            .HasIndex(t => t.Status);

        modelBuilder.Entity<Models.Task>()
            .HasIndex(t => t.CreatedDate);

        modelBuilder.Entity<Models.Task>()
            .HasIndex(t => t.IsDeleted);

        // Configure string properties
        modelBuilder.Entity<Models.Task>()
            .Property(t => t.Title)
            .IsRequired()
            .HasMaxLength(200);

        modelBuilder.Entity<Models.Task>()
            .Property(t => t.Description)
            .HasMaxLength(2000);
    }
}
