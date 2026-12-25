using TripService.Domain.Enums;

namespace TripService.Infrastructure.Persistence.Seeding;

/// <summary>
/// A trip seeded from its parent route. Its stops are copied from the route's
/// stops; the timetable only adds times to them, by sequence number.
/// </summary>
public class SeedTripDto
{
    /// <summary>Id of a bus in FleetService. Not validated here: no FK, no cross-service call.</summary>
    public required Guid BusId { get; init; }
    public TripStatus Status { get; init; }
    public required List<SeedTripStopDto> Timetable { get; init; }
}
