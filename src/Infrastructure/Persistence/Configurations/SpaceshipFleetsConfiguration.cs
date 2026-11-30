using Domain.Spaceships;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class SpaceshipFleetsConfiguration : IEntityTypeConfiguration<SpaceshipFleet>
{
    public void Configure(EntityTypeBuilder<SpaceshipFleet> builder)
    {
        // Composite primary key, no surrogate id.
        builder.HasKey(x => new { x.FleetId, x.SpaceshipId });

        // Link -> Group: restrict (the Link -> Main cascade is configured on the Spaceship side).
        builder.HasOne(x => x.Fleet)
            .WithMany()
            .HasForeignKey(x => x.FleetId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
