namespace TripService.Domain.Entities;

public class Stop
{
    private Stop() { }
    public int Id { get; private set; }
    public string Name { get; private set; } = null!;
    public int LocalityId { get; private set; }
    public string Address { get; private set; } = null!;

    public Locality Locality { get; private set; } = null!;
    public ICollection<TripStop> TripStops { get; private set; } = [];

    public static Stop Create(string name, int localityId, string address)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Name is required", nameof(name));
        }
        if (localityId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(localityId), "Locality id must be greater than zero");
        }
        if (string.IsNullOrWhiteSpace(address))
        {
            throw new ArgumentException("Address is required", nameof(address));
        }

        var stop = new Stop
        {
            Name = name,
            LocalityId = localityId,
            Address = address
        };

        return stop;
    }
}
