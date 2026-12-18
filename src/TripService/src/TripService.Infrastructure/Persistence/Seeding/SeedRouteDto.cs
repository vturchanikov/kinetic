using TripService.Domain.Enums;

namespace TripService.Infrastructure.Persistence.Seeding;

public class SeedRouteDto
{
    public required string Name { get; init; }
    public RouteStatus Status { get; init; }
    public List<SeedRouteStopDto> Stops { get; init; } = [];
    public List<SeedTripDto> Trips { get; init; } = [];
}
