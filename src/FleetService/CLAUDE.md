# FleetService

Owns the physical fleet and is the **reference implementation** for project structure and conventions. FleetService is the source of truth for buses and seats.

Owns: buses, seats, capacity, model/identification, operational status, eligibility for assignment.

## Layout

`src/FleetService/src/FleetService.{Api,Application,Domain,Infrastructure}`

## Domain

- Aggregate root `Bus` owns its `Seat` entities. `Bus` has Code, Model, Capacity, Status, Seats.
- Bus code format `AA###`, max 5 characters.
- Entities use private setters, a private parameterless ctor (EF) and a static `Create(...)` factory that validates input. `Bus.Create` generates the `Seat` children from capacity.
- State transitions are methods on the entity (`Activate`, `Deactivate`, `SendToRepair`, `Retire`) that throw `InvalidBusStateException` on invalid transitions.

```csharp
public enum BusStatus { Inactive = 0, Active = 1, InRepair = 2, Retired = 3 }
```

`Retired` is terminal: a retired bus cannot be activated, deactivated or sent for repair.

## Application

- Uses an application service, `BusesService` (no CQRS/MediatR; this is intentionally different from TripService). Use cases: `CreateAsync`, `GetByCodeAsync`, `ActivateAsync`, `DeactivateAsync`, `RetireAsync`, `SendToRepairAsync`.
- Services validate DTOs explicitly via injected `IValidator<T>` and throw `FluentValidation.ValidationException`. Entities are mapped to DTOs with Mapster `.Adapt<T>()`.
- Application defines repository interfaces and `IUnitOfWork`. `FleetDbContext` implements `IUnitOfWork`; repositories only stage changes and services call `unitOfWork.SaveChangesAsync`.
- Application exceptions, for example `BusNotFoundException`.

## Infrastructure and Api

- EF Core + SQL Server, one `IEntityTypeConfiguration<T>` per entity in `Persistence/Configurations`, migrations in `Persistence/Migrations`.
- Thin controllers delegate to services. Resources are addressed by business key: `GET /api/buses/{code}`, `POST /api/buses/{code}/retire`.
- `GlobalExceptionHandler` maps exceptions to ProblemDetails: validation/`ArgumentException` -> 400, `*NotFoundException` -> 404, invalid-state -> 409, otherwise 500. New exception types must be added to its switch.
- DI extension methods: `AddFleetInfrastructure(config)`, `AddFleetApplication()`, `AddFleetApi()`. Mapster mappings are registered into `TypeAdapterConfig.GlobalSettings` in `AddFleetApplication`.

## Startup and seeding

In Development, `Program.cs` calls `SeedFleetDb.SeedAsync`, which applies migrations (`MigrateAsync`) and seeds buses from `Persistence/Seeding/Data/BusSeedData.json` if the table is empty. That JSON is copied to output via a `<None ... CopyToOutputDirectory>` link in `FleetService.Infrastructure.csproj` and read from `AppContext.BaseDirectory/Seeding/Data/`.

## Integration

TripService will need to verify bus existence and eligibility (active bus) through a FleetService API, never through its database. Keep FleetService's API contract stable for that.
