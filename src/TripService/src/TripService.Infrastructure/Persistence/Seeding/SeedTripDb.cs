using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using TripService.Domain.Entities;
using TripService.Domain.Enums;
using TripService.Domain.Models;
using TripService.Domain.ValueObjects;

namespace TripService.Infrastructure.Persistence.Seeding;

/// <summary>
/// Seeds in stages. Each stage is saved before the next one, because the entities
/// reference their parents by database Id. One transaction covers all stages,
/// so a failure leaves the database empty instead of half seeded.
/// </summary>
public class SeedTripDb
{
    private const string LocationsFile = "LocationSeedData.json";
    private const string RoutesFile = "RouteSeedData.json";

    public static async Task SeedAsync(TripDbContext context, CancellationToken cancellationToken)
    {
        // TODO: move this to a separate method
        await context.Database.MigrateAsync(cancellationToken);

        if (await context.States.AnyAsync(cancellationToken)) return;

        var stateDtos = await ReadAsync<SeedStateDto>(LocationsFile, cancellationToken);
        var routeDtos = await ReadAsync<SeedRouteDto>(RoutesFile, cancellationToken);

        if (stateDtos.Count == 0)
        {
            throw new InvalidOperationException("No states in seed data.");
        }

        await using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);

        var states = await AddStatesAsync(context, stateDtos, cancellationToken);
        var localities = await AddLocalitiesAsync(context, stateDtos, states, cancellationToken);
        var stops = await AddStopsAsync(context, stateDtos, localities, cancellationToken);

        await AddRoutesAndTripsAsync(context, routeDtos, stops, cancellationToken);

        await transaction.CommitAsync(cancellationToken);
    }

    private static async Task<List<T>> ReadAsync<T>(string fileName, CancellationToken cancellationToken)
    {
        var filePath = Path.Combine(AppContext.BaseDirectory, "Seeding", "Data", fileName);
        var json = await File.ReadAllTextAsync(filePath, cancellationToken);

        return JsonSerializer.Deserialize<List<T>>(json) ?? [];
    }

    private static async Task<Dictionary<string, State>> AddStatesAsync(
        TripDbContext context, List<SeedStateDto> stateDtos, CancellationToken cancellationToken)
    {
        var states = stateDtos.ToDictionary(
            dto => dto.Code,
            dto => State.Create(dto.Name, StateCode.Create(dto.Code)));

        context.States.AddRange(states.Values);
        await context.SaveChangesAsync(cancellationToken);

        return states;
    }

    private static async Task<Dictionary<LocalityKey, Locality>> AddLocalitiesAsync(
        TripDbContext context,
        List<SeedStateDto> stateDtos,
        Dictionary<string, State> states,
        CancellationToken cancellationToken)
    {
        var localities = new Dictionary<LocalityKey, Locality>();

        foreach (var stateDto in stateDtos)
        {
            foreach (var dto in stateDto.Localities)
            {
                localities.Add(
                    new LocalityKey(stateDto.Code, dto.Name),
                    Locality.Create(dto.Name, states[stateDto.Code].Id, TimeZoneId.Create(dto.TimeZoneId)));
            }
        }

        context.Localities.AddRange(localities.Values);
        await context.SaveChangesAsync(cancellationToken);

        return localities;
    }

    private static async Task<Dictionary<StopKey, Stop>> AddStopsAsync(
        TripDbContext context,
        List<SeedStateDto> stateDtos,
        Dictionary<LocalityKey, Locality> localities,
        CancellationToken cancellationToken)
    {
        // Routes reference stops by name, so a stop name must be unique within its locality here.
        // Dictionary.Add throws on a duplicate key.
        var stops = new Dictionary<StopKey, Stop>();

        foreach (var stateDto in stateDtos)
        {
            foreach (var localityDto in stateDto.Localities)
            {
                var locality = localities[new LocalityKey(stateDto.Code, localityDto.Name)];

                foreach (var dto in localityDto.Stops)
                {
                    stops.Add(
                        new StopKey(stateDto.Code, localityDto.Name, dto.Name),
                        Stop.Create(dto.Name, locality.Id, dto.Address));
                }
            }
        }

        context.Stops.AddRange(stops.Values);
        await context.SaveChangesAsync(cancellationToken);

        return stops;
    }

    private static async Task AddRoutesAndTripsAsync(
         TripDbContext context,
         List<SeedRouteDto> routeDtos,
         Dictionary<StopKey, Stop> stops,
         CancellationToken cancellationToken)
    {
        foreach (var routeDto in routeDtos)
        {
            var route = Route.Create(routeDto.Name);

            foreach (var dto in routeDto.Stops)
            {
                var key = new StopKey(dto.StateCode, dto.LocalityName, dto.StopName);
                if (!stops.TryGetValue(key, out var stop))
                {
                    throw new InvalidOperationException($"Route '{routeDto.Name}' references unknown stop '{key}'.");
                }

                route.AddStop(stop.Id, dto.SequenceNumber);
            }

            if (routeDto.Status == RouteStatus.Active)
            {
                route.Activate();
            }

            context.Routes.Add(route);
            await context.SaveChangesAsync(cancellationToken);

            context.Trips.AddRange(routeDto.Trips.Select(dto => CreateTrip(route, dto)));
            await context.SaveChangesAsync(cancellationToken);
        }
    }

    private static Trip CreateTrip(Route route, SeedTripDto dto)
    {
        var stops = route.RouteStops
            .Select(routeStop =>
            {
                var timetableEntry = dto.Timetable.SingleOrDefault(
                    t => t.SequenceNumber == routeStop.SequenceNumber);

                if (timetableEntry is null)
                {
                    throw new InvalidOperationException(
                        $"Missing timetable entry for sequence {routeStop.SequenceNumber}.");
                }

                return new CreateTripStopDefinition(
                    routeStop.StopId,
                    routeStop.SequenceNumber,
                    timetableEntry.ArrivalTime,
                    timetableEntry.DepartureTime);
            })
            .ToList();

        var trip = Trip.Create(stops, dto.BusId);

        switch (dto.Status)
        {
            case TripStatus.Scheduled:
                break;

            case TripStatus.Cancelled:
                trip.Cancel();
                break;

            case TripStatus.Completed:
                trip.Complete();
                break;

            default:
                throw new InvalidOperationException(
                    $"Unknown trip status '{dto.Status}' in seed data.");
        }

        return trip;
    }
    private readonly record struct LocalityKey(string StateCode, string LocalityName);

    private readonly record struct StopKey(string StateCode, string LocalityName, string StopName);
}
