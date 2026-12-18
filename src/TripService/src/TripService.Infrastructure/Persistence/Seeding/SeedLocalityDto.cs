namespace TripService.Infrastructure.Persistence.Seeding;

public class SeedLocalityDto
{
    public required string Name { get; init; }
    /// <summary>IANA time zone name, for example "America/Chicago".</summary>
    public required string TimeZoneId { get; init; }
    public List<SeedStopDto> Stops { get; init; } = [];
}
