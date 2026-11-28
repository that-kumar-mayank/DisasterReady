
using DisasterReady.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace DisasterReady.Data;

public class ApplicationDbContext
    : IdentityDbContext<IdentityUser>
{
    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    // Existing quiz history.
    public DbSet<QuizAttempt> QuizAttempts =>
        Set<QuizAttempt>();

    // Existing simulation history.
    public DbSet<ScenarioAttempt> ScenarioAttempts =>
        Set<ScenarioAttempt>();

    // New preparedness data.
    public DbSet<PreparednessRecord> PreparednessRecords =>
        Set<PreparednessRecord>();

    protected override void OnModelCreating(
        ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // =========================================
        // QUIZ ATTEMPTS
        // =========================================

        modelBuilder.Entity<QuizAttempt>()
            .HasIndex(a => a.UserId);

        modelBuilder.Entity<QuizAttempt>()
            .HasIndex(a => a.AttemptKey)
            .IsUnique();

        // =========================================
        // SCENARIO ATTEMPTS
        // =========================================

        modelBuilder.Entity<ScenarioAttempt>()
            .HasIndex(a => a.UserId);

        modelBuilder.Entity<ScenarioAttempt>()
            .HasIndex(a => a.AttemptKey)
            .IsUnique();

        // =========================================
        // PREPAREDNESS RECORDS
        // =========================================

        modelBuilder.Entity<PreparednessRecord>()
            .ToTable("PreparednessRecords");

        // Composite primary key.
        modelBuilder.Entity<PreparednessRecord>()
            .HasKey(r => new
            {
                r.UserId,
                r.Module
            });

        // Connect preparedness information to its owner.
        modelBuilder.Entity<PreparednessRecord>()
            .HasOne<IdentityUser>()
            .WithMany()
            .HasForeignKey(r => r.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
