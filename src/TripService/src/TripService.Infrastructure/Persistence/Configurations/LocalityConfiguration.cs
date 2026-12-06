using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TripService.Domain.Entities;

namespace TripService.Infrastructure.Persistence.Configurations;

public class LocalityConfiguration : IEntityTypeConfiguration<Locality>
{
    public void Configure(EntityTypeBuilder<Locality> builder)
    {
        builder.ToTable("Localities");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(80);

        builder.HasIndex(x => new { x.StateId, x.Name })
            .IsUnique();

        builder.HasOne(x => x.State)
            .WithMany(x => x.Localities)
            .HasForeignKey(x => x.StateId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);
    }
}
