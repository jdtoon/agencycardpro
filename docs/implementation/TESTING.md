# Testing (Actual)

## What exists today

There is a dedicated test project:

- [tests/AgencyCardPro.Tests.csproj](../../tests/AgencyCardPro.Tests.csproj)

Tests focus on service-layer behavior using EF Core InMemory.

Example:

- Booking conversion + voucher sending tests: [tests/BookingServiceTests.cs](../../tests/BookingServiceTests.cs)

## Pattern: service tests with InMemory DbContext

- Construct `AppDbContext` with `.UseInMemoryDatabase(Guid.NewGuid().ToString())`.
- Instantiate the service under test with real collaborators where cheap (e.g. numbering service, pricing service) and fakes where external (email).

See: [tests/BookingServiceTests.cs](../../tests/BookingServiceTests.cs)

## Guidance for new modules

Prefer:

- Unit tests for domain rules (totals, status transitions, statement aging buckets).
- Service tests for orchestration across entities.

Only add controller/integration tests when:

- you need to validate anti-forgery + authorization + Swap responses
- or you need to validate HTMX request branching
