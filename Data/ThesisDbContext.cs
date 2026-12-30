using Microsoft.EntityFrameworkCore;
using ThesisAdvisory.Api.Entities;

namespace ThesisAdvisory.Api.Data;

public sealed class ThesisDbContext(DbContextOptions<ThesisDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<ThesisProject> Projects => Set<ThesisProject>();
    public DbSet<Milestone> Milestones => Set<Milestone>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ThesisProject>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Title).HasMaxLength(200).IsRequired();
            entity.Property(x => x.Summary).HasMaxLength(2000).IsRequired();
            entity.Property(x => x.Status).HasMaxLength(50).IsRequired();
            entity.HasMany(x => x.Milestones)
                  .WithOne(m => m.Project)
                  .HasForeignKey(m => m.ProjectId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Milestone>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.StageName).HasMaxLength(150).IsRequired();
            entity.Property(x => x.ProgressNote).HasMaxLength(2000).IsRequired();
            entity.Property(x => x.AdvisorFeedback).HasMaxLength(2000);
            entity.Property(x => x.Status).HasMaxLength(50).IsRequired();
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.FullName).HasMaxLength(150).IsRequired();
            entity.Property(x => x.Email).HasMaxLength(200).IsRequired();
            entity.Property(x => x.PasswordHash).IsRequired();
            entity.Property(x => x.Role).HasMaxLength(50).IsRequired();
            entity.HasIndex(x => x.Email).IsUnique();
        });
    }
}