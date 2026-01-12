# Data & Migrations (Actual)

## Stack

- EF Core + SQLite
- Migrations are stored in `src/Migrations/`

## Startup behavior

On startup:

- Applies pending migrations (except InMemory test DB)
- Enables SQLite WAL mode

See: [src/Infrastructure/ApplicationBuilderExtensions.cs](../../src/Infrastructure/ApplicationBuilderExtensions.cs)

## Conventions

- Modules own their EF entities (e.g. Bookings owns `Booking` and `BookingItem`).
- `AppDbContext` aggregates module entities.

## Planning guidance for new tables

When adding a new entity/table:

- Add entity in the owning module.
- Add DbSet + configuration in `AppDbContext` / configurations.
- Add migration.
- Add indexes for:
  - foreign keys
  - “list views” filters
  - unique references (if applicable)

## Audit

The Audit module registers an EF Core save-changes interceptor and also maintains a separate audit database.

- Audit module registration order matters (Audit before `AppDbContext`).
- See [src/Program.cs](../../src/Program.cs).
