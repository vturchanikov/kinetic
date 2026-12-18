# TripService

Owns transportation locations and scheduled journeys: states, localities, stops, reusable routes, route stops, trips, trip stops/timetable, and bus assignment *references*. It does **not** own the bus or its seats (FleetService does).

Full domain rules, timetable rules and EF configuration decisions: @docs/domain-model.md

## Current state

Exists: encapsulated Domain entities with `Create` factories and rules, value objects (`StateCode`, `TimeZoneId`, `StopTime`), status enums, EF configurations for all 7 entities, `TripDbContext`, SQL Server registration in the Api, migrations (`InitialCreate`, `AddLocalityTimeZoneId`), and `SeedTripDb`, which migrates and seeds in Development. Seed trips use bus Ids 1 to 3, assumed to match the FleetService seed; nothing checks this.

Not done: `TripService.Application` is empty; `Program.cs` registers only the DbContext and runs the seeder; no controllers, MediatR, validation, exception handling, FleetService integration or tests.

Check the repo and the database before assuming anything, in particular whether `InitialCreate` was applied. Migrations live in `Infrastructure/Persistence/Migrations` (the earlier `Persistance` typo is fixed).

## Architecture

TripService uses **lightweight application-level CQRS with MediatR**, on purpose (FleetService uses `BusesService` instead, to practice both).

- Commands change state, queries read data; one handler each. Same DbContext and database. No read database, no event sourcing, no extra CQRS infrastructure.
- Flow: Controller -> request mapped to Command/Query -> `ISender.Send` -> Handler -> Domain/persistence -> response DTO. Queries return DTOs, never entities.
- Example: `CreateStopRequest` (Api contract) -> `CreateStopCommand : IRequest<int>` -> `CreateStopCommandHandler : IRequestHandler<CreateStopCommand, int>`; controller returns `CreatedAtAction`.
- Register MediatR with `cfg.RegisterServicesFromAssembly(typeof(CreateStopCommand).Assembly)`.
- FluentValidation runs through a MediatR pipeline behavior; registering validators alone does not run them.

Intended folders:

```
TripService.Api/            Controllers/, Contracts/, ExceptionHandling/, Program.cs
TripService.Application/    Stops|Routes|Trips/{Commands,Queries}/, DTOs/, Exceptions/, DependencyInjection.cs
TripService.Domain/         Entities/, Enums/, Exceptions/
TripService.Infrastructure/ Persistence/{TripDbContext.cs,Configurations/,Migrations/}, FleetIntegration/, DependencyInjection.cs
```

This is a suggestion; inspect the repo and do not move existing files unnecessarily.

## Open decision: how handlers reach persistence

Must be settled before writing handlers. Do not just add an Application -> Infrastructure reference.

- **A**: inject `TripDbContext` into handlers (simple, but Application would reference Infrastructure).
- **B**: Application defines the interfaces it needs, Infrastructure implements them (keeps dependency direction, adds abstractions; FleetService already does this with repositories + `IUnitOfWork`).

Evaluate the real use cases, avoid a generic repository framework, and **explain the trade-offs and ask** before making the structural change.

## Rules specific to this service

- `Trip.BusId` is an external reference to FleetService: no EF relationship, no FK. Verify existence and eligibility through a FleetService integration, never FleetServiceDb. The bus-assignment workflow and its consistency requirements are not implemented yet.
- Creating a Trip from a Route copies RouteStops into **new** TripStops, atomically (details in the domain doc). Never reuse RouteStop entities as TripStops and never load RouteStops dynamically to show a Trip.
- Domain entities use private setters, a private parameterless ctor and domain methods; Route and Trip control their child collections and status transitions.
- Do not add statuses, route codes, coordinates or Trip-level departure/arrival fields without a concrete requirement.
- Do not silently use the server's local time zone (see domain doc).
- Add the new exception types to the centralized exception handler mapping.
- Migrations: run `dotnet ef` with `--context TripDbContext`, `--output-dir Persistence/Migrations`. If a migration is already applied, roll back the database before removing it.
