using EventHubApp.Data.Configurations;
using EventHubApp.Models;
using Microsoft.EntityFrameworkCore;

namespace EventHubApp.Data;

public class EventHubContext : DbContext
{
    public DbSet<Organizer> Organizers { get; set; }
    public DbSet<OrganizerProfile> OrganizerProfiles { get; set; }
    public DbSet<Event> Events { get; set; }
    public DbSet<Attendee> Attendees { get; set; }
    public DbSet<Badge> Badges { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlServer(
                "Server=(localdb)\\mssqllocaldb;Database=EventHubDb;Trusted_Connection=True;TrustServerCertificate=True;");
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // 1. Separate configuration class for Event
        modelBuilder.ApplyConfiguration(new EventConfiguration());

        // 2. Direct Fluent API for OrganizerProfile (One-to-One with Organizer)
        modelBuilder.Entity<OrganizerProfile>(entity =>
        {
            entity.HasKey(p => p.OrganizerProfileId);

            entity.Property(p => p.Biography)
                  .HasMaxLength(1000);

            entity.Property(p => p.WebsiteUrl)
                  .HasMaxLength(300);

            entity.Property(p => p.LogoUrl)
                  .HasMaxLength(300);

            entity.HasOne(p => p.Organizer)
                  .WithOne(o => o.Profile)
                  .HasForeignKey<OrganizerProfile>(p => p.OrganizerId)
                  .IsRequired()
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // 3. Direct Fluent API for Badge (One-to-One with Attendee)
        modelBuilder.Entity<Badge>(entity =>
        {
            entity.HasKey(b => b.BadgeId);

            entity.Property(b => b.BadgeNumber)
                  .IsRequired()
                  .HasMaxLength(50);

            entity.Property(b => b.IssuedDate)
                  .IsRequired();

            entity.Property(b => b.Tier)
                  .IsRequired();

            entity.HasOne(b => b.Attendee)
                  .WithOne(a => a.Badge)
                  .HasForeignKey<Badge>(b => b.AttendeeId)
                  .IsRequired()
                  .OnDelete(DeleteBehavior.Cascade);

            // Unique credential number per attendee
            entity.HasIndex(b => new { b.AttendeeId, b.BadgeNumber })
                  .IsUnique();
        });
    }
}
