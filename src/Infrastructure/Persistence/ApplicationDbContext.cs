using System.Reflection;
using Domain.Fleets;
using Domain.Spaceships;
using Infrastructure.Persistence.Converters;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
    public DbSet<Spaceship> Spaceships { get; init; }
    public DbSet<Fleet> Fleets { get; init; }
    public DbSet<SpaceshipFleet> SpaceshipFleets { get; init; }
    public DbSet<Attachment> Attachments { get; init; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        base.OnModelCreating(modelBuilder);
    }

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        configurationBuilder.Properties<SpaceshipId>().HaveConversion<SpaceshipIdConverter>();
        configurationBuilder.Properties<FleetId>().HaveConversion<FleetIdConverter>();
        configurationBuilder.Properties<AttachmentId>().HaveConversion<AttachmentIdConverter>();
    }
}