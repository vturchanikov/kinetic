using TripService.Domain.Enums;

namespace TripService.Domain.Entities;

public class Route
{
    private Route() { }
    private readonly List<RouteStop> _routeStops = [];
    public Guid Id { get; private set; }
    public string Name { get; private set; } = null!;
    public RouteStatus Status { get; private set; }

    public IReadOnlyCollection<RouteStop> RouteStops => _routeStops;

    public static Route Create(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Name is empty", nameof(name));
        }

        Route route = new Route
        {
            Id = Guid.NewGuid(),
            Name = name,
            Status = RouteStatus.Inactive,
        };

        return route;
    }

    public void AddStop(Guid stopId, int sequenceNumber)
    {
        if(stopId == Guid.Empty)
        {
            throw new ArgumentException("Stop id cannot be an empty GUID");
        }
        if(Status  == RouteStatus.Active)
        {
            throw new InvalidOperationException("Cannot add new stops to an active route");
        }
        if(RouteStops.Any(s => s.SequenceNumber == sequenceNumber))
        {
            throw new InvalidOperationException("There is already a stop with this sequence number");
        }

        var stop = RouteStop.Create(stopId, sequenceNumber);

        _routeStops.Add(stop);
    }

    public void Activate()
    {
        if(Status == RouteStatus.Active)
        {
            throw new InvalidOperationException("Cannot activate a route that is already active");
        }
        if(RouteStops.Count < 2)
        {
            throw new InvalidOperationException("Cannot activate a route with less than 2 stops");
        }

        Status = RouteStatus.Active;
    }

    public void Deactivate()
    {
        if (Status == RouteStatus.Inactive)
        {
            throw new InvalidOperationException("Cannot deactivate a route that is already inactive");
        }

        Status = RouteStatus.Inactive;
    }
}
