namespace TripService.Infrastructure.Persistence.Seeding;

public class SeedStateDto
{
    public required string Code { get; init; }
    public required string Name { get; init; }
    public List<SeedLocalityDto> Localities { get; init; } = [];
}
