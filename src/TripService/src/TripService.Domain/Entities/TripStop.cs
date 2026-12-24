namespace TripService.Domain.Entities;

public class TripStop
{
    private TripStop() { }
    public int Id { get; private set; }
    public Guid TripId { get; private set; }
    public Guid StopId { get; private set; }
    public int SequenceNumber { get; private set; }

    public DateTimeOffset? ArrivalTime { get; private set; }
    public DateTimeOffset? DepartureTime { get; private set; }

    internal static TripStop Create(
        Guid stopId, int sequenceNumber, DateTimeOffset? arrivalTime, DateTimeOffset? departureTime)
    {
        if(stopId == Guid.Empty)
        {
            throw new ArgumentException("Stop id cannot be an empty GUID");
        }
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(sequenceNumber);

        var tripStop = new TripStop
        {
            StopId = stopId,
            SequenceNumber = sequenceNumber,
            ArrivalTime = arrivalTime,
            DepartureTime = departureTime
        };

        return tripStop;
    }
}
