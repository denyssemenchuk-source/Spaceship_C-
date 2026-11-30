using Domain.Fleets;
using Infrastructure.Persistence.Converters;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class FleetsConfiguration : IEntityTypeConfiguration<Fleet>
{
    public void Configure(EntityTypeBuilder<Fleet> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedNever();

        builder.Property(x => x.Name).HasColumnType("varchar(255)").IsRequired();
        builder.HasIndex(x => x.Name).IsUnique();

        builder.Property(x => x.CreatedAt).HasConversion(new DateTimeUtcConverter()).IsRequired();
    }
}
