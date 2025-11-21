using AttendanceReport.Backend.Infrastructure.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace AttendanceReport.Backend.Infrastructure.Data;

/// <summary>
/// Entity Framework Core DbContext for the PoC Designer application.
/// Manages data access to Users and PoC designs with SQLite.
/// </summary>
public sealed class AppDbContext : DbContext
{
    /// <summary>
    /// Initializes a new instance of the AppDbContext.
    /// </summary>
    /// <param name="options">DbContext configuration options.</param>
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    /// <summary>
    /// DbSet for User entities.
    /// </summary>
    public DbSet<User> Users { get; set; }

    /// <summary>
    /// DbSet for PoC entities.
    /// </summary>
    public DbSet<PoC> PoCs { get; set; }

    /// <summary>
    /// Configures entity relationships, constraints, and indexes.
    /// </summary>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        ConfigureUserEntity(modelBuilder);
        ConfigurePoCEntity(modelBuilder);
    }

    /// <summary>
    /// Configures the User entity: constraints, indexes, and properties.
    /// </summary>
    private static void ConfigureUserEntity(ModelBuilder modelBuilder)
    {
        var userBuilder = modelBuilder.Entity<User>();

        // Primary key
        userBuilder.HasKey(u => u.Id);

        // Username: unique constraint, required, max length
        userBuilder.Property(u => u.Username)
            .IsRequired()
            .HasMaxLength(50);
        userBuilder.HasIndex(u => u.Username)
            .IsUnique()
            .HasDatabaseName("IX_Users_Username");

        // Email: required, max length
        userBuilder.Property(u => u.Email)
            .IsRequired()
            .HasMaxLength(255);

        // PasswordHash: required
        userBuilder.Property(u => u.PasswordHash)
            .IsRequired();

        // CreatedAt and UpdatedAt: required, with default factory
        userBuilder.Property(u => u.CreatedAt)
            .IsRequired()
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        userBuilder.Property(u => u.UpdatedAt)
            .IsRequired()
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        // Navigation property relationship
        userBuilder.HasMany(u => u.PoCs)
            .WithOne(p => p.User)
            .HasForeignKey(p => p.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }

    /// <summary>
    /// Configures the PoC entity: constraints, indexes, and properties.
    /// </summary>
    private static void ConfigurePoCEntity(ModelBuilder modelBuilder)
    {
        var pocBuilder = modelBuilder.Entity<PoC>();

        // Primary key
        pocBuilder.HasKey(p => p.Id);

        // Foreign key
        pocBuilder.Property(p => p.UserId)
            .IsRequired();

        // Title: required, max length
        pocBuilder.Property(p => p.Title)
            .IsRequired()
            .HasMaxLength(255);

        // Description: optional, max length
        pocBuilder.Property(p => p.Description)
            .HasMaxLength(1000);

        // Content: required (JSON serialized Puck design)
        pocBuilder.Property(p => p.Content)
            .IsRequired();

        // CreatedAt and UpdatedAt: required, with default factory
        pocBuilder.Property(p => p.CreatedAt)
            .IsRequired()
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        pocBuilder.Property(p => p.UpdatedAt)
            .IsRequired()
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        // Index for efficient queries: List PoCs by user, ordered by creation date
        pocBuilder.HasIndex(p => new { p.UserId, p.CreatedAt })
            .HasDatabaseName("IX_PoCs_UserId_CreatedAt");
    }
}
