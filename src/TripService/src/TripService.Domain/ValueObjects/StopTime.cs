namespace TripService.Domain.ValueObjects;

// Times for one stop of a trip. Matched to the route by sequence number, not by stop id,
// because the same stop can appear more than once in a route.
public sealed record StopTime(int SequenceNumber, DateTimeOffset? ArrivalTime, DateTimeOffset? DepartureTime);
