namespace TripService.Domain.Entities;

public class TripStop
{
    private TripStop() { }
    public int Id { get; private set; }
    public int TripId { get; private set; }
    public int StopId { get; private set; }
    public int SequenceNumber { get; private set; }

    public DateTimeOffset? ArrivalTime { get; private set; }
    public DateTimeOffset? DepartureTime { get; private set; }

    public Trip Trip { get; private set; } = null!;
    public Stop Stop { get; private set; } = null!;

    internal static TripStop Create(
        int stopId, int sequenceNumber, DateTimeOffset? arrivalTime, DateTimeOffset? departureTime)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(stopId);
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
