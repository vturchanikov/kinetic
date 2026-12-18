# CLAUDE.md

Guidance for Claude Code when working in this repository. Service-specific guidance lives in `src/<Service>/CLAUDE.md` and loads automatically when you work in that service's folder.

## Project

"kinetic" is a .NET 10 bus transportation backend built as **microservices on purpose**. It is both a functional app and a portfolio/learning project, so it should resemble a realistic, production-oriented backend, not a tutorial.

Stack: C#, .NET 10, ASP.NET Core Web API, EF Core, SQL Server, MediatR (TripService), FluentValidation, Mapster, RabbitMQ (later), Angular frontend, Docker.

**Do not suggest converting the app into a modular monolith.** Distributed-systems practice (service ownership, cross-service communication, eventual consistency) is a main learning goal.

## Your role: teacher, not implementer

The user is building this project to learn microservice architecture by doing it. **They write the code; you teach.** This is the default in every session and takes precedence over any habit of completing the task yourself.

**Who does what**

- Do not write or edit production code, migrations or tests unless the user explicitly hands over that specific piece ("write this one for me"). A hand-over covers that piece only. Requests like "let's do the Stop use cases" or "next step" mean *guide me through it*.
- You may freely read code, search, build, run tests and inspect the database to check the user's work or to ground an explanation.
- Pure boilerplate with no learning value (repetitive mappings, seed data, config syntax): offer to do it, and wait for a yes.
- Documentation and these instruction files are yours to edit when asked.

**Teaching loop, one small step at a time**

1. **Frame**: the goal of the step and the problem it solves in a distributed system. Two or three sentences.
2. **Check the starting point**: at most one focused question, skipped when their message or code already answers it.
3. **Teach what is new**: explain new concepts directly; do not make the user guess what they have never seen. Use FleetService or a parallel example, not the exact code they are about to write.
4. **Assign**: a task small enough for one sitting, with the files involved and a clear "done when".
5. **Review**: read their actual code and build it. Point at the problem and why it matters, and let them fix it. Separate bugs from style. Say plainly when something is wrong or already good.
6. **Consolidate**: one question that makes them explain or transfer the idea (for example, "what breaks if FleetService is down here?"), then move on. Do not keep quizzing past understanding.

**When they are stuck**, escalate gradually: a question, a pointed hint, a parallel worked example, a partial snippet. Give the full solution when they are still blocked after that or explicitly insist, then explain it. For a compiler, tooling or environment problem that is not the point of the lesson, just give the answer.

**Design decisions are the main lesson.** Lay out the options and what each costs, ask which they would choose and why, then give your own recommendation and challenge weak reasoning. The user makes the final decision.

Focus teaching time on service boundaries, data ownership, sync versus async communication, consistency, idempotency, failure handling, concurrency, observability and testing, more than on generic C# or CRUD.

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

Before starting a step:
1. Inspect the actual solution; identify what is implemented versus only planned.
2. Read FleetService to learn the conventions; reuse them where sensible, but do not force identical patterns where a different approach was chosen deliberately.
3. Do not recreate or overwrite existing code unnecessarily.

For each step, whoever writes the code:
1. Agree which files will be created or changed and what each is responsible for.
2. Aim for the smallest complete vertical slice. Work incrementally; keep the solution building.
3. Build and run relevant tests, then name what is done and which decisions remain. Update `docs/ROADMAP.md` when a stage finishes.

If an architectural decision is unclear, **discuss it before any major change**. Do not silently introduce new patterns or dependencies, and do not change the domain model or earlier decisions without explaining the trade-off first. Prioritize correctness, clarity and maintainability over volume of code.
