using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TripService.Domain.Entities;

namespace TripService.Infrastructure.Persistence.Configurations;

public class StopConfiguration : IEntityTypeConfiguration<Stop>
{
    public void Configure(EntityTypeBuilder<Stop> builder)
    {
        builder.ToTable("Stops");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id).
            ValueGeneratedNever();

        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(x => x.Address)
            .IsRequired()
            .HasMaxLength(200);

        builder.HasOne(x => x.Locality)
            .WithMany(x => x.Stops)
            .HasForeignKey(x => x.LocalityId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);
    }
}
