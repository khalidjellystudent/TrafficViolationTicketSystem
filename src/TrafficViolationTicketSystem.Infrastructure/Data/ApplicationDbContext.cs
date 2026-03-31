using Microsoft.EntityFrameworkCore;
using TrafficViolationTicketSystem.Domain.Entities;

namespace TrafficViolationTicketSystem.Infrastructure.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<Driver> Drivers => Set<Driver>();
    public DbSet<Vehicle> Vehicles => Set<Vehicle>();
    public DbSet<Ticket> Tickets => Set<Ticket>();
    public DbSet<ViolationType> ViolationTypes => Set<ViolationType>();
    public DbSet<Officer> Officers => Set<Officer>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Driver>(entity =>
        {
            entity.HasIndex(d => d.LicenseNumber).IsUnique();
            entity.HasIndex(d => d.NationalId).IsUnique();
        });

        modelBuilder.Entity<Vehicle>(entity =>
        {
            entity.HasIndex(v => v.LicensePlate).IsUnique();
            entity.HasOne(v => v.Owner)
                  .WithMany(d => d.Vehicles)
                  .HasForeignKey(v => v.OwnerId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Officer>(entity =>
        {
            entity.HasIndex(o => o.BadgeNumber).IsUnique();
        });

        modelBuilder.Entity<Ticket>(entity =>
        {
            entity.HasIndex(t => t.TicketNumber).IsUnique();
            entity.HasOne(t => t.Driver)
                  .WithMany(d => d.Tickets)
                  .HasForeignKey(t => t.DriverId)
                  .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(t => t.Vehicle)
                  .WithMany(v => v.Tickets)
                  .HasForeignKey(t => t.VehicleId)
                  .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(t => t.ViolationType)
                  .WithMany(vt => vt.Tickets)
                  .HasForeignKey(t => t.ViolationTypeId)
                  .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(t => t.Officer)
                  .WithMany(o => o.Tickets)
                  .HasForeignKey(t => t.OfficerId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        SeedData(modelBuilder);
    }

    private static void SeedData(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ViolationType>().HasData(
            new ViolationType { Id = 1, Name = "Speeding", Description = "Exceeding the speed limit", FineAmount = 500, DemeritPoints = 3, Severity = ViolationSeverity.Moderate },
            new ViolationType { Id = 2, Name = "Running Red Light", Description = "Failing to stop at a red traffic light", FineAmount = 700, DemeritPoints = 4, Severity = ViolationSeverity.Serious },
            new ViolationType { Id = 3, Name = "Illegal Parking", Description = "Parking in a restricted or no-parking zone", FineAmount = 200, DemeritPoints = 1, Severity = ViolationSeverity.Minor },
            new ViolationType { Id = 4, Name = "Driving Without Seatbelt", Description = "Not wearing a seatbelt while driving", FineAmount = 300, DemeritPoints = 2, Severity = ViolationSeverity.Minor },
            new ViolationType { Id = 5, Name = "Reckless Driving", Description = "Driving in a reckless manner endangering others", FineAmount = 1500, DemeritPoints = 6, Severity = ViolationSeverity.Critical },
            new ViolationType { Id = 6, Name = "Using Mobile Phone While Driving", Description = "Using a handheld mobile phone while driving", FineAmount = 400, DemeritPoints = 2, Severity = ViolationSeverity.Moderate },
            new ViolationType { Id = 7, Name = "Driving Under Influence", Description = "Driving while under the influence of alcohol or drugs", FineAmount = 2000, DemeritPoints = 8, Severity = ViolationSeverity.Critical },
            new ViolationType { Id = 8, Name = "Expired Registration", Description = "Driving with expired vehicle registration", FineAmount = 350, DemeritPoints = 2, Severity = ViolationSeverity.Moderate },
            new ViolationType { Id = 9, Name = "No Valid License", Description = "Driving without a valid driver's license", FineAmount = 1000, DemeritPoints = 5, Severity = ViolationSeverity.Serious },
            new ViolationType { Id = 10, Name = "Illegal U-Turn", Description = "Making a U-turn where prohibited", FineAmount = 250, DemeritPoints = 2, Severity = ViolationSeverity.Minor }
        );

        modelBuilder.Entity<Officer>().HasData(
            new Officer { Id = 1, FullName = "Ahmed Al-Rashid", BadgeNumber = "OFF-001", Department = "Traffic Division", PhoneNumber = "0501234567" },
            new Officer { Id = 2, FullName = "Mohammed Al-Sayed", BadgeNumber = "OFF-002", Department = "Traffic Division", PhoneNumber = "0507654321" },
            new Officer { Id = 3, FullName = "Khalid Al-Omar", BadgeNumber = "OFF-003", Department = "Highway Patrol", PhoneNumber = "0509876543" }
        );
    }
}
