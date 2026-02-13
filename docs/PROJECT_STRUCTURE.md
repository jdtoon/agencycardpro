# Project Structure (Generic)

This document is a **simple, generic** guide to how the application is organized inside `src/`. It intentionally avoids enumerating specific features.

## Stack (High Level)

- ASP.NET Core 9 (MVC)
- SQLite + EF Core
- HTMX + Swap.Htmx for server-driven UI orchestration
- QuestPDF for PDF generation

## Core Architecture

The app is a **modular monolith**:

- **Cross-cutting app infrastructure** lives at the `src/` root.
- **Feature work** lives under `src/Modules/<Feature>/` and is designed to be mostly self-contained.

UI is **server-driven**: controllers return views/partials, HTMX swaps HTML, and Swap.Htmx coordinates multi-target updates via events/handlers.

For Swap.Htmx patterns and APIs, use: [swap.htmx.llms.txt](./swap.htmx.llms.txt).

## What Lives Where (Inside `src/`)

Typical layout (names may vary):

```
src/
├── Program.cs                 # App startup: DI, middleware, routing
├── appsettings*.json          # Environment configs
│
├── Views/                     # Shared views/layouts
├── wwwroot/                   # Static assets (css/js/lib)
│
├── Data/                      # EF Core DbContext, configurations, seeders
├── Migrations/                # EF Core migrations (single canonical location)
├── Infrastructure/            # Cross-cutting helpers/middleware/filters
├── Services/                  # Shared services (cross-feature)
│
└── Modules/                   # Feature modules (preferred home for product work)
    └── <Feature>/
        ├── <Feature>Module.cs
        ├── Controllers/
        ├── Views/
        ├── Services/
        ├── Entities/
        └── Events/
```

## Feature Module Shape (Generic)

Each `src/Modules/<Feature>/` should typically include:

- `Entities/` — EF Core entities owned by the feature
- `Services/` — business logic + DTOs + any `SwapState` classes
- `Controllers/` — MVC controllers (inherit `SwapController`)
- `Views/` — Razor views/partials for the feature
- `Events/` — Swap.Htmx event keys + handlers/config
- `<Feature>Module.cs` — DI registration for the module

Goal: adding or changing a feature should usually not require edits across many unrelated folders.

## When To Use Shared vs Module Code

- Put code in a module when it has a clear single “owner feature”.
- Put code in shared `src/Services` / `src/Infrastructure` only when it is truly cross-cutting and reused.
- Put shared UI/layout in `src/Views/Shared`.

## Related Docs

- [MASTER.md](./MASTER.md) — LLM handoff + where to look next
- [ROADMAP.md](./ROADMAP.md) — current work + priorities
- [swap.htmx.llms.txt](./swap.htmx.llms.txt) — Swap.Htmx golden path
