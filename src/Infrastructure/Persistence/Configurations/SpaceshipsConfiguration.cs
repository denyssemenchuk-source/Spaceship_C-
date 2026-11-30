using Domain.Spaceships;
using Infrastructure.Persistence.Converters;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class SpaceshipsConfiguration : IEntityTypeConfiguration<Spaceship>
{
    public void Configure(EntityTypeBuilder<Spaceship> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedNever();

        builder.Property(x => x.Title).HasColumnType("varchar(255)").IsRequired();
        builder.HasIndex(x => x.Title).IsUnique();
        builder.Property(x => x.Description).HasColumnType("varchar(500)").IsRequired();

        builder.Property(x => x.CreatedAt).HasConversion(new DateTimeUtcConverter()).IsRequired();
        builder.Property(x => x.UpdatedAt).HasConversion(new DateTimeUtcConverter());

        // Attributes value object: owned by Spaceship and stored as a single jsonb column.
        builder.OwnsOne(x => x.Attributes, attributes => attributes.ToJson("attributes"));
        builder.Navigation(x => x.Attributes).IsRequired();

        // Link -> Main: cascade
        builder.HasMany(x => x.Fleets)
            .WithOne(x => x.Spaceship)
            .HasForeignKey(x => x.SpaceshipId)
            .OnDelete(DeleteBehavior.Cascade);

        // Attachment -> Main: cascade
        builder.HasMany(x => x.Attachments)
            .WithOne(x => x.Spaceship)
            .HasForeignKey(x => x.SpaceshipId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(x => x.Fleets).UsePropertyAccessMode(PropertyAccessMode.Field);
        builder.Navigation(x => x.Attachments).UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
