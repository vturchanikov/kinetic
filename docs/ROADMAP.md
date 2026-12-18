# Roadmap and current status

Not auto-loaded. Read it when planning work, and update it as stages finish. Work incrementally, verify each stage, keep the solution buildable. Do not implement everything in one large change.

## Status

- FleetService: implemented; the architectural reference.
- TripService: domain model done (encapsulated entities, `StateCode`, `TimeZoneId` and `StopTime` value objects, Route and Trip rules, timetable validation), EF configurations, `TripDbContext`, migrations, development seeding (`SeedTripDb`). Application layer, API and integrations not started.
- BookingService: not started.

## TripService order of work

1. Inspect the repo; confirm what exists versus what is planned.
2. Verify project references and DI.
3. Verify the initial migration and database state (applied? `Persistance` folder fixed?).
4. Settle the handler-persistence decision (see `src/TripService/CLAUDE.md`).
5. Finalize domain encapsulation (private setters, domain methods). Done.
6. Stop use cases: create, get by id, list, optional filter/search by locality.
7. Route use cases: create, add/remove/reorder RouteStops, activate, deactivate, get details with ordered stops.
8. Trip use cases: create from an active Route (copy RouteStops into new TripStops), assign a bus via FleetService validation, get trip with timetable, cancel, complete.
9. Local time to instant conversion in the Application layer (the timetable rules themselves are done in `Trip`).
10. FleetService integration (HTTP client in `Infrastructure/FleetIntegration`).
11. Unit and integration tests.
12. RabbitMQ integration events where justified.
13. BookingService.

## Open items

- Handler persistence approach (Option A vs B).
- Time zone conversion library: `TimeZoneInfo` or NodaTime (the strategy itself is decided, see the TripService domain doc).
- Bus assignment workflow and its consistency rules.
- Check constraints for positive sequence numbers (add if missing).
- Auth/authorization strategy (not yet discussed).
- TripService domain exceptions: Route and Trip currently throw `InvalidOperationException` for invalid state transitions. Replace with a domain exception and map it to 409 when the exception handler is built.
