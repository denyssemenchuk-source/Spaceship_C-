using Domain.Spaceships;
using Infrastructure.Persistence.Converters;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class AttachmentsConfiguration : IEntityTypeConfiguration<Attachment>
{
    public void Configure(EntityTypeBuilder<Attachment> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedNever();

        builder.Property(x => x.OriginalName).HasColumnType("varchar(255)").IsRequired();
        builder.Property(x => x.CreatedAt).HasConversion(new DateTimeUtcConverter()).IsRequired();
        builder.Ignore(x => x.StoragePath);
    }
}
