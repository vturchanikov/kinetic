# TripService domain model

Imported by `src/TripService/CLAUDE.md`, so it loads whenever Claude works in TripService.

## Entities

Location hierarchy: `State 1 -> N Locality 1 -> N Stop`.

- **State**: Id, Name, Code (two-character USPS abbreviation, unique), Localities.
- **Locality**: Id, Name, TimeZoneId (IANA name), StateId, State, Stops. "Locality" rather than "City" (cities, towns, villages). No settlement-type enum. Names are not globally unique; unique composite index on `(StateId, Name)`.
- **Stop**: Id, Name, LocalityId, Address, Locality, TripStops. A real physical bus stop/station. Names not globally unique. A Stop must already exist before it is added to a Route or Trip. No coordinates for now (address + locality only).
- **Route**: Id, Name, Status, RouteStops. A reusable template: a predefined sequence of physical stops, with no date or time. Names need not be unique. No route code until a real requirement appears.
- **RouteStop**: Id, RouteId, StopId, SequenceNumber, Route, Stop. One occurrence of a Stop in a Route. The same Stop may appear more than once in a route, so **no** unique index on `(RouteId, StopId)`. Unique `(RouteId, SequenceNumber)`; sequence numbers are positive.
- **Trip**: Id, BusId, RouteId, Status, Route, TripStops. An actual scheduled journey based on a Route.
- **TripStop**: Id, TripId, StopId, SequenceNumber, ArrivalTime, DepartureTime, Trip, Stop. One occurrence of a Stop in a specific Trip. Separate from RouteStop because a trip may differ from its route in sequence and timetable.

## Statuses (explicit numeric values)

```csharp
public enum RouteStatus { Inactive = 0, Active = 1 }
public enum TripStatus  { Cancelled = 0, Scheduled = 1, Completed = 2 }
```

- No Draft and no InProgress status; no live operational tracking. Do not add statuses without a concrete requirement.
- A route is created inactive, gets its stops, then is activated. It needs **at least two stops** to be activated. Only active routes can be used to create Trips.
- Stops can be added only while the route is inactive; adding a stop to an active route is rejected. Decided for now; revisit if routes need editing while in use (existing Trips are unaffected either way, because they copy their stops).
- Trip creation produces a complete scheduled trip atomically, not a partial one. Only a scheduled trip can be cancelled or completed (exact rules later).
- Status transitions are domain methods, not arbitrary property mutation.

## Route versus Trip (important)

Route is a template; Trip is an independent journey. Creating a Trip from a Route:

1. The handler loads the Route with its RouteStops and passes the `Route` object, the bus id and a timetable to `Trip.Create`. The timetable has one `StopTime` per route stop, matched by sequence number because a stop can appear twice.
2. `Trip.Create` verifies the Route is active.
3. `Trip.Create` copies each RouteStop's `StopId` and `SequenceNumber`, in order, into a NEW TripStop in its own collection.
4. The handler persists the Trip and all TripStops together (one transaction).

Decided: `Trip.Create` takes the `Route`, so the active check and the copying live in the Trip aggregate and no handler can skip them. Alternatives considered: a factory method on Route, or the handler copying the stops.

Reason: editing a Route later must not silently change existing Trips. `Trip.RouteId` stays as provenance only; TripStops are the real stop sequence. A Trip may later omit stops or add other registered stops as long as the sequence and timetable stay valid.

## Timetable rules

`ArrivalTime` and `DepartureTime` are nullable on TripStop.

- First stop: Arrival = null, Departure required.
- Intermediate stops: both required.
- Last stop: Arrival required, Departure = null.
- At one stop: Departure must not be earlier than Arrival.
- Between consecutive stops: next Arrival must not be earlier than previous Departure.
- Sequence numbers are positive and unique within a Trip.

The **Trip aggregate** validates the whole timetable, because a single TripStop does not know whether it is first, intermediate or last. Do not add redundant Trip-level departure/arrival fields; the first and last TripStops provide them unless a real query needs more.

### Time zones (decided; `Locality.TimeZoneId` and the Trip rules are in place, conversion is not)

Scope: the 48 contiguous states. Several states span two zones, so the zone belongs to the **Locality**, not the State.

- `Locality` gets a required `TimeZoneId` holding an IANA name (for example `America/Chicago`), never an offset or an abbreviation such as `CST`.
- TripStop keeps `DateTimeOffset` (SQL `datetimeoffset`) for arrival and departure: the exact instant.
- The API accepts local times. The Application layer converts each one using the zone of that stop's locality, and rejects local times that do not exist or occur twice because of DST.
- The Trip aggregate validates the timetable by comparing instants, never local clock times.
- Responses show local time together with the zone.
- Never silently use the server's local time zone.

Accepted trade-off: if US DST rules change, already stored future trips keep their instant, so their local time would shift and they would need correcting.

Open: `TimeZoneInfo` (built in) or NodaTime (new dependency) for the conversion.

## Where behavior and validation live

- **State, Locality, Stop**: reference entities, simple data, no behavior methods needed.
- **Route**: controls activation/deactivation, manages RouteStops, requires 2+ stops to activate, validates child sequence numbers, controls changes to its child collection (stops are added only while inactive).
- **RouteStop, TripStop**: mostly data-bearing children, positive sequence number, managed through their aggregate.
- **Trip**: checks the Route is active and copies its stops on creation, manages TripStops, controls status transitions, validates sequence and timetable as a whole.
- **FluentValidation**: request shape, required values, string lengths, positive IDs, basic constraints.
- **Domain**: state transitions, aggregate consistency, route activation rules, trip timetable/sequence invariants.
- **Application**: loading the Route for trip creation, local time to instant conversion, bus existence and eligibility, cross-service checks, orchestration, conflict/overlap checks.
- **Database**: FKs, unique indexes, required columns, check constraints.
- **Concurrency**: coordinate database and application for races and competing operations.

Use private setters and a private parameterless ctor where appropriate. The C# `required` modifier helps initialization but does not stop later mutation.

## EF Core configuration (decided and reviewed)

One `IEntityTypeConfiguration<T>` per entity, loaded with `ApplyConfigurationsFromAssembly(typeof(TripDbContext).Assembly)`.

| Entity | Decisions |
|---|---|
| State | PK Id; Name required max 50; Code required exactly 2 chars; unique index on Code |
| Locality | PK Id; Name required max 80; unique `(StateId, Name)`; required State relationship; Restrict delete |
| Stop | PK Id; Name required max 100; Address required max 200; required Locality; Restrict delete |
| Route | PK Id; Name required max 100; Status required; RouteStops cascade delete |
| RouteStop | PK Id; SequenceNumber required; unique `(RouteId, SequenceNumber)`; Route required, cascade; Stop required, Restrict |
| Trip | PK Id; BusId required, **no DB FK**; Status required; Route required, Restrict; TripStops cascade |
| TripStop | PK Id; SequenceNumber required; Arrival/Departure nullable; unique `(TripId, SequenceNumber)`; Trip required, cascade; Stop required, Restrict |

- Declare the State -> Locality relationship in one place only, preferably `LocalityConfiguration`.
- Planned (add if not yet present): check constraints `[SequenceNumber] > 0` on RouteStops and TripStops, for example:

```csharp
builder.ToTable("RouteStops", table =>
    table.HasCheckConstraint("CK_RouteStops_SequenceNumber", "[SequenceNumber] > 0"));
```

Generated schema: Routes, RouteStops, States, Localities, Stops, Trips, TripStops.

## Local connection string (development only)

`Server=localhost,1433;Database=TripServiceDb;User Id=sa;Password=<dev password from .env>;Encrypt=True;TrustServerCertificate=True;`. Do not commit real secrets.
