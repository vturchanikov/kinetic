using TripService.Domain.Enums;
using TripService.Domain.ValueObjects;

namespace TripService.Domain.Entities;

public class Trip
{
    private Trip() { }
    private readonly List<TripStop> _tripStops = [];
    public Guid Id { get; private set; }
    public Guid BusId { get; private set; }
    public Guid RouteId { get; private set; }
    public TripStatus Status { get; private set; }

    public IReadOnlyCollection<TripStop> TripStops => _tripStops;

    public static Trip Create(Route route, Guid busId, IReadOnlyCollection<StopTime> timetable)
    {
        ArgumentNullException.ThrowIfNull(route);
        ArgumentNullException.ThrowIfNull(timetable);
        
        if(busId == Guid.Empty)
        {
            throw new ArgumentException("Bus id cannot be empty GUID");
        }
        if (route.Id == Guid.Empty)
        {
            throw new ArgumentException("Route id cannot be empty GUID");
        }

        if (route.Status != RouteStatus.Active)
        {
            throw new InvalidOperationException("Cannot create a trip from an inactive route");
        }

        var routeSequence = route.RouteStops.Select(s => s.SequenceNumber).Order();
        var timetableSequence = timetable.Select(t => t.SequenceNumber).Order();

        if (!routeSequence.SequenceEqual(timetableSequence))
        {
            throw new ArgumentException("Timetable must have exactly one entry for each route stop", nameof(timetable));
        }

        var trip = new Trip
        {
            Id = Guid.NewGuid(),
            RouteId = route.Id,
            BusId = busId,
            Status = TripStatus.Scheduled
        };

        var timesBySequence = timetable.ToDictionary(t => t.SequenceNumber);

        foreach (var routeStop in route.RouteStops.OrderBy(s => s.SequenceNumber))
        {
            var times = timesBySequence[routeStop.SequenceNumber];

            trip._tripStops.Add(TripStop.Create(
                routeStop.StopId, routeStop.SequenceNumber, times.ArrivalTime, times.DepartureTime));
        }

        ValidateTimetable(trip._tripStops);

        return trip;
    }

    public void Cancel()
    {
        if (Status != TripStatus.Scheduled)
        {
            throw new InvalidOperationException("Only a scheduled trip can be cancelled");
        }

        Status = TripStatus.Cancelled;
    }

    public void Complete()
    {
        if (Status != TripStatus.Scheduled)
        {
            throw new InvalidOperationException("Only a scheduled trip can be completed");
        }

        Status = TripStatus.Completed;
    }

    // Expects stops ordered by sequence number. DateTimeOffset compares instants,
    // so stops in different time zones are compared correctly.
    private static void ValidateTimetable(List<TripStop> stops)
    {
        if (stops.Count < 2)
        {
            throw new ArgumentException("A trip needs at least 2 stops");
        }

        for (var i = 0; i < stops.Count; i++)
        {
            var stop = stops[i];
            var isFirst = i == 0;
            var isLast = i == stops.Count - 1;

            if (stop.ArrivalTime.HasValue == isFirst)
            {
                throw new ArgumentException(isFirst
                    ? "The first stop cannot have an arrival time"
                    : $"Stop {stop.SequenceNumber} must have an arrival time");
            }
            if (stop.DepartureTime.HasValue == isLast)
            {
                throw new ArgumentException(isLast
                    ? "The last stop cannot have a departure time"
                    : $"Stop {stop.SequenceNumber} must have a departure time");
            }
            if (stop.DepartureTime < stop.ArrivalTime)
            {
                throw new ArgumentException($"Stop {stop.SequenceNumber}: departure cannot be earlier than arrival");
            }
            if (!isFirst && stop.ArrivalTime < stops[i - 1].DepartureTime)
            {
                throw new ArgumentException(
                    $"Stop {stop.SequenceNumber}: arrival cannot be earlier than departure from the previous stop");
            }
        }
    }
}
