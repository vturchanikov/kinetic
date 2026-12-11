# CLAUDE.md

Guidance for Claude Code when working in this repository. Service-specific guidance lives in `src/<Service>/CLAUDE.md` and loads automatically when you work in that service's folder.

## Project

"kinetic" is a .NET 10 bus transportation backend built as **microservices on purpose**. It is both a functional app and a portfolio/learning project, so it should resemble a realistic, production-oriented backend, not a tutorial.

Stack: C#, .NET 10, ASP.NET Core Web API, EF Core, SQL Server, MediatR (TripService), FluentValidation, Mapster, RabbitMQ (later), Angular frontend, Docker.

**Do not suggest converting the app into a modular monolith.** Distributed-systems practice (service ownership, cross-service communication, eventual consistency) is a main learning goal.

## Services

| Service | Owns | Status |
|---|---|---|
| FleetService | Buses, seats, capacity, bus status/eligibility | Done. Reference implementation. Uses `BusesService` application services (no MediatR). |
| TripService | States, localities, stops, routes, trips, timetables, bus assignment *references* | In progress. Uses lightweight CQRS with MediatR (intentionally different from Fleet). |
| BookingService | Passengers, bookings, seat reservations, booking lifecycle | Planned. Must prevent conflicting seat reservations. |

Detailed rules: `src/FleetService/CLAUDE.md`, `src/TripService/CLAUDE.md`. Roadmap and next steps: `docs/ROADMAP.md` (read it when planning work; it is not auto-loaded).

## Repository layout

```
kinetic.slnx                      # root solution, all projects registered
docker-compose.yml, .env          # SQL Server (MSSQL_SA_PASSWORD from .env)
src/<Service>/src/<Service>.Api
                 /<Service>.Application
                 /<Service>.Domain
                 /<Service>.Infrastructure
docs/                             # project docs (ROADMAP.md)
```

## Commands

```bash
docker compose up -d              # start SQL Server

dotnet build kinetic.slnx
dotnet run --project src/FleetService/src/FleetService.Api
dotnet run --project src/TripService/src/TripService.Api

# EF Core migrations (Infrastructure holds the DbContext, Api is the startup project)
dotnet ef migrations add <Name> \
  --project src/<Service>/src/<Service>.Infrastructure \
  --startup-project src/<Service>/src/<Service>.Api \
  --context <DbContextName> \
  --output-dir Persistence/Migrations
dotnet ef database update --project ... --startup-project ... --context ...
```

- `DefaultConnection` is in each Api's `appsettings.Development.json` (`localhost,1433`; databases `FleetServiceDb`, `TripServiceDb`, later `BookingServiceDb`). One SQL Server container, one database per service.
- Secrets belong in user-secrets, environment variables or a secret manager, never in committed config.
- There are no test projects yet.

## Architecture (all services)

Four projects per service. Dependency direction: `Api -> Infrastructure -> Application -> Domain` (Domain references nothing; Api references Application and Infrastructure). Keep it deliberate; never add an Application -> Infrastructure reference casually.

- **Api**: controllers, request/response contracts, DI/startup, HTTP exception handling, auth config, status-code mapping. No business logic in controllers. Never return domain/EF entities; use DTOs.
- **Application**: use cases, commands/queries, handlers or services, application validation, DTOs, application exceptions, interfaces needed by application logic (repositories, `IUnitOfWork`).
- **Domain**: entities, enums, behavior, invariants, domain exceptions. Private setters and a private parameterless ctor for EF where appropriate.
- **Infrastructure**: DbContext, `IEntityTypeConfiguration<T>` classes (auto-loaded via `ApplyConfigurationsFromAssembly`), migrations, persistence, RabbitMQ producers/consumers, external service clients.

Errors are not handled in controllers: exceptions propagate to a centralized exception handler that returns ProblemDetails. New exception types must be mapped there.

DI is composed with per-layer extension methods called from `Program.cs`. Service registration happens before `builder.Build()`; never move it after.

## Cross-service rules

- Each service owns its database, DbContext, migrations and persistence. **Never query another service's database.**
- No shared domain library, shared database or shared contracts library. Services communicate via HTTP APIs or RabbitMQ integration events.
- Cross-service references are by Id only: no FK, no EF navigation (for example `Trip.BusId` points at a FleetService bus).
- Do not add messaging for every interaction. Ask whether the use case needs an immediate answer (HTTP) or tolerates eventual consistency (events).
- No distributed transactions without a concrete reason. Design for failure, retries, idempotency and races.
- No API gateway for now. Keep the architecture incremental.

## Development standards

- Modern C# / .NET 10. async/await for I/O; pass `CancellationToken` through application and infrastructure.
- FluentValidation for request/application input. Domain enforces invariants and state transitions. Database enforces FKs, unique indexes, required columns, check constraints.
- Explicit numeric values for persisted enums. Explicit relationship configuration and delete behavior.
- Transactions where several changes must succeed or fail together. Consider concurrency and idempotency.
- Index based on real query patterns. Avoid silently changing existing database semantics.
- Avoid generic repositories, base classes, extra abstractions and extra projects unless there is a concrete reason. Prefer simple, understandable code.
- Add tests for meaningful business rules and use cases.
- Do not add technology just to look sophisticated.

## How to work here

Before changing anything:
1. Inspect the actual solution; identify what is implemented versus only planned.
2. Read FleetService to learn the conventions; reuse them where sensible, but do not force identical patterns where a different approach was chosen deliberately.
3. Do not recreate or overwrite existing code unnecessarily.

When implementing:
1. Say briefly which files you will create or change and what each is responsible for.
2. Build the smallest complete vertical slice. Work incrementally; keep the solution building.
3. Build, run relevant tests, then report what changed and what decisions remain.

If an architectural decision is unclear, **ask before making a major change**. Do not silently introduce new patterns or dependencies, and do not change the domain model or earlier decisions without explaining the trade-off first. Prioritize correctness, clarity and maintainability over volume of code.
