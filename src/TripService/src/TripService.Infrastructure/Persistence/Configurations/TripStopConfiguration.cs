using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TripService.Domain.Entities;

namespace TripService.Infrastructure.Persistence.Configurations;

public class TripStopConfiguration : IEntityTypeConfiguration<TripStop>
{
    public void Configure(EntityTypeBuilder<TripStop> builder)
    {
        builder.ToTable("TripStops");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.SequenceNumber)
            .IsRequired();

        builder.HasIndex(x => new { x.TripId, x.SequenceNumber })
            .IsUnique();

        builder.HasOne<Trip>()
            .WithMany(x => x.TripStops)
            .HasForeignKey(x => x.TripId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne<Stop>()
            .WithMany()
            .HasForeignKey(x => x.StopId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);
    }
}