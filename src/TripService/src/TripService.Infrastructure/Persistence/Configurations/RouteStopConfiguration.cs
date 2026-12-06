using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TripService.Domain.Entities;

namespace TripService.Infrastructure.Persistence.Configurations;

public class RouteStopConfiguration : IEntityTypeConfiguration<RouteStop>
{
    public void Configure(EntityTypeBuilder<RouteStop> builder)
    {
        builder.ToTable("RouteStops");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.SequenceNumber)
            .IsRequired();

        builder.HasIndex(x => new { x.RouteId, x.SequenceNumber })
            .IsUnique();

        builder.HasOne(x => x.Route)
            .WithMany(x => x.RouteStops)
            .HasForeignKey(x => x.RouteId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.Stop)
            .WithMany()
            .HasForeignKey(x => x.StopId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);
    }
}
