namespace TripService.Domain.Entities;

public class RouteStop
{
    private RouteStop() { }
    public int Id { get; private set; }
    public int RouteId { get; private set; }
    public int StopId { get; private set; }
    public int SequenceNumber { get; private set; }

    public Route Route { get; private set; } = null!;
    public Stop Stop { get; private set; } = null!;

    internal static RouteStop Create(int stopId, int sequenceNumber)
    {
        if(stopId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(stopId), stopId, "Stop Id must be greater than zero");
        }
        if(sequenceNumber <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(sequenceNumber), sequenceNumber, "Sequence Number must be greater than zero");
        }

        var routeStop = new RouteStop
        {
            StopId = stopId,
            SequenceNumber = sequenceNumber
        };

        return routeStop;
    }
}
