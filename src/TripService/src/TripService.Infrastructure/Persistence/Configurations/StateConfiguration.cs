using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TripService.Domain.Entities;
using TripService.Domain.ValueObjects;

namespace TripService.Infrastructure.Persistence.Configurations;

public class StateConfiguration : IEntityTypeConfiguration<State>
{
    public void Configure(EntityTypeBuilder<State> builder)
    {
        builder.ToTable("States");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(x => x.Code)
            .HasConversion(
                code => code.Value,
                value => StateCode.Create(value))
            .IsRequired()
            .HasMaxLength(2)
            .IsFixedLength();

        builder.HasIndex(x => x.Code)
            .IsUnique();
    }
}