namespace TripService.Domain.Models;

public record CreateTripStopDefinition(Guid StopId, int SequenceNumber, DateTimeOffset? ArrivalTime, DateTimeOffset? DepartureTime);
