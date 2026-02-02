using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using JobMatchingPlatform.API.Models;

namespace JobMatchingPlatform.API.Data;

/// <summary>
/// Main database context for the application using Entity Framework Core
/// </summary>
public class ApplicationDbContext : IdentityDbContext<User>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Job> Jobs { get; set; }
    public DbSet<ApplicantProfile> ApplicantProfiles { get; set; }
    public DbSet<Education> Education { get; set; }
    public DbSet<WorkExperience> WorkExperience { get; set; }
    public DbSet<Application> Applications { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Configure User entity
        builder.Entity<User>(entity =>
        {
            entity.HasIndex(u => u.Email).IsUnique();
        });

        // Configure Job entity
        builder.Entity<Job>(entity =>
        {
            entity.HasKey(j => j.Id);
            entity.Property(j => j.Title).IsRequired().HasMaxLength(200);
            entity.Property(j => j.Description).IsRequired();
            entity.Property(j => j.Location).HasMaxLength(100);
            entity.HasOne(j => j.PostedByUser)
                  .WithMany(u => u.PostedJobs)
                  .HasForeignKey(j => j.PostedByUserId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // Configure ApplicantProfile entity
        builder.Entity<ApplicantProfile>(entity =>
        {
            entity.HasKey(ap => ap.Id);
            entity.HasIndex(ap => ap.UserId).IsUnique();
            entity.HasOne(ap => ap.User)
                  .WithOne(u => u.ApplicantProfile)
                  .HasForeignKey<ApplicantProfile>(ap => ap.UserId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // Configure Education entity
        builder.Entity<Education>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasOne(e => e.ApplicantProfile)
                  .WithMany(ap => ap.Education)
                  .HasForeignKey(e => e.ApplicantProfileId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // Configure WorkExperience entity
        builder.Entity<WorkExperience>(entity =>
        {
            entity.HasKey(we => we.Id);
            entity.HasOne(we => we.ApplicantProfile)
                  .WithMany(ap => ap.WorkExperience)
                  .HasForeignKey(we => we.ApplicantProfileId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // Configure Application entity
        builder.Entity<Application>(entity =>
        {
            entity.HasKey(a => a.Id);
            entity.HasIndex(a => new { a.JobId, a.ApplicantId }).IsUnique(); // Prevent duplicate applications
            entity.HasOne(a => a.Job)
                  .WithMany(j => j.Applications)
                  .HasForeignKey(a => a.JobId)
                  .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(a => a.Applicant)
                  .WithMany(u => u.Applications)
                  .HasForeignKey(a => a.ApplicantId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // Seed initial roles
        SeedRoles(builder);
    }

    /// <summary>
    /// Seeds the database with initial roles (Admin, Recruiter, Applicant)
    /// </summary>
    private void SeedRoles(ModelBuilder builder)
    {
        builder.Entity<IdentityRole>().HasData(
            new IdentityRole { Id = "1", Name = "Admin", NormalizedName = "ADMIN" },
            new IdentityRole { Id = "2", Name = "Recruiter", NormalizedName = "RECRUITER" },
            new IdentityRole { Id = "3", Name = "Applicant", NormalizedName = "APPLICANT" }
        );
    }
}




