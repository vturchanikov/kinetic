namespace TripService.Infrastructure.Persistence.Seeding;

/// <summary>
/// Times for one route stop of a seeded trip. Use explicit offsets in JSON
/// (for example "2027-01-11T08:00:00-05:00") so the server's local time zone is never used.
/// </summary>
public class SeedTripStopDto
{
    public required int SequenceNumber { get; init; }
    public DateTimeOffset? ArrivalTime { get; init; }
    public DateTimeOffset? DepartureTime { get; init; }
}
