using TripService.Domain.ValueObjects;

namespace TripService.Domain.Entities;

public class Locality
{
    private Locality() { }
    public int Id { get; private set; }
    public string Name { get; private set; } = null!;
    public TimeZoneId TimeZoneId { get; private set; } = null!;
    public int StateId { get; private set; }
    public State State { get; private set; } = null!;
    public ICollection<Stop> Stops { get; private set; } = [];

    public static Locality Create(string name, int stateId, TimeZoneId timeZoneId)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Name is required", nameof(name));
        }
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(stateId);
        ArgumentNullException.ThrowIfNull(timeZoneId);

        var locality = new Locality
        {
            Name = name,
            StateId = stateId,
            TimeZoneId = timeZoneId
        };

        return locality;
    }
}