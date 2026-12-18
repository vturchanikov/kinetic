namespace TripService.Infrastructure.Persistence.Seeding;

/// <summary>
/// A stop in a seeded route. The stop is referenced by its natural key
/// (state code, locality name, stop name) because database Ids are not known
/// until the data is inserted.
/// </summary>
public class SeedRouteStopDto
{
    public required int SequenceNumber { get; init; }
    public required string StateCode { get; init; }
    public required string LocalityName { get; init; }
    public required string StopName { get; init; }
}
