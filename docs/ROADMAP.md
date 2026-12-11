# Roadmap and current status

Not auto-loaded. Read it when planning work, and update it as stages finish. Work incrementally, verify each stage, keep the solution buildable. Do not implement everything in one large change.

## Status

- FleetService: implemented; the architectural reference.
- TripService: domain entities, status enums, EF configurations, `TripDbContext`, SQL Server registration, initial migration (generated and reviewed). Application layer, API and integrations not started.
- BookingService: not started.

## TripService order of work

1. Inspect the repo; confirm what exists versus what is planned.
2. Verify project references and DI.
3. Verify the initial migration and database state (applied? `Persistance` folder fixed?).
4. Settle the handler-persistence decision (see `src/TripService/CLAUDE.md`).
5. Finalize domain encapsulation (private setters, domain methods).
6. Stop use cases: create, get by id, list, optional filter/search by locality.
7. Route use cases: create, add/remove/reorder RouteStops, activate, deactivate, get details with ordered stops.
8. Trip use cases: create from an active Route (copy RouteStops into new TripStops), assign a bus via FleetService validation, get trip with timetable, cancel, complete.
9. Timetable validation (decide the time zone approach first).
10. FleetService integration (HTTP client in `Infrastructure/FleetIntegration`).
11. Unit and integration tests.
12. RabbitMQ integration events where justified.
13. BookingService.

## Open items

- Handler persistence approach (Option A vs B).
- Time zone strategy for timetables.
- Bus assignment workflow and its consistency rules.
- Check constraints for positive sequence numbers (add if missing).
- Auth/authorization strategy (not yet discussed).
