# Architecture (Actual)

## What this is

A modular monolith ASP.NET Core MVC app with a **server-driven UI**. HTMX is used for partial updates; Swap.Htmx provides typed view paths, typed event names, and a server-side event bus that refreshes partials and emits toasts.

## Runtime shape

- Entry point and module registration live in [src/Program.cs](../../src/Program.cs).
- Each domain area is a module registered via `builder.Services.AddXxxModule(...)` (e.g. Bookings, Quotes, Inventory).
- MVC + Swap.Htmx are configured centrally in [src/Infrastructure/MvcExtensions.cs](../../src/Infrastructure/MvcExtensions.cs).

## Server-driven UI model

- Controllers return full views for initial loads and partial views / Swap responses for HTMX interactions.
- Controllers typically inherit from `SwapController` (from Swap.Htmx) and use:
  - `SwapView(...)` for page renders
  - `SwapResponse()` for partial updates, navigation, toasts, and event triggers

Example: bookings convert flow in [src/Modules/Bookings/Controllers/BookingController.cs](../../src/Modules/Bookings/Controllers/BookingController.cs).

## View location strategy (modules)

Views are stored under module folders and discovered via a unified view location expander:

- [src/Infrastructure/ModuleViewLocationExpander.cs](../../src/Infrastructure/ModuleViewLocationExpander.cs)

This maps controller names (e.g. `BookingController`) to module view paths (e.g. `/Modules/Bookings/Views/...`).

Implication for new modules/controllers:

- Add the controller name→module mapping entry.
- Keep module views under `src/Modules/<Module>/Views/...`.

## Database + migrations

- EF Core with SQLite.
- Migrations are applied on startup in [src/Infrastructure/ApplicationBuilderExtensions.cs](../../src/Infrastructure/ApplicationBuilderExtensions.cs).
- WAL is enabled for better read concurrency.
- Tests use EF Core InMemory and skip migrations.

## Background/infra services

Examples of infrastructure services you can build on:

- Rate limiting, compression, forwarded headers in [src/Infrastructure/ServiceCollectionExtensions.cs](../../src/Infrastructure/ServiceCollectionExtensions.cs)
- Security headers + auth-cookie recovery in [src/Infrastructure/SecurityMiddleware.cs](../../src/Infrastructure/SecurityMiddleware.cs)
- Cloud backups (optional) via Cloudflare R2

## Pattern: “Module owns domain + UI”

As a rule of thumb:

- Entities/services/controllers/views/events should live in the module that owns the business behavior.
- Shared utilities go into `src/Services/`, `src/Infrastructure/`, or `src/Data/`.
