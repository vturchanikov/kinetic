namespace TripService.Domain.Entities;

public class RouteStop
{
    private RouteStop() { }
    public int Id { get; private set; }
    public Guid RouteId { get; private set; }
    public Guid StopId { get; private set; }
    public int SequenceNumber { get; private set; }

    internal static RouteStop Create(Guid stopId, int sequenceNumber)
    {
        if(stopId == Guid.Empty)
        {
            throw new ArgumentException("Stop Id cannot be empty GUID");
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
