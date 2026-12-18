using TripService.Domain.ValueObjects;

namespace TripService.Domain.Entities;

public class State
{
    private State() { }
    public int Id { get; private set; }
    public string Name { get; private set; } = null!;
    public StateCode Code { get; private set; } = null!;

    public ICollection<Locality> Localities { get; private set; } = [];


    public static State Create(string name, StateCode code)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Name is required", nameof(name));
        }
        ArgumentNullException.ThrowIfNull(code);

        var state = new State
        {
            Name = name,
            Code = code,
        };

        return state;
    }
}
