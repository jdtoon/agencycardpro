# Module Conventions (Actual)

## Canonical module layout

Most modules follow this shape:

- `Entities/` — EF Core entities owned by the module
- `Services/` — business logic + orchestration
- `Controllers/` — MVC endpoints (often `SwapController`)
- `Views/` — Razor views + partials
- `Events/` — `[SwapEventSource]` + `ISwapEventConfiguration`

Examples:

- Settings module: [src/Modules/Settings](../../src/Modules/Settings)
- Bookings module: [src/Modules/Bookings](../../src/Modules/Bookings)

## Registration

Modules are registered from `Program.cs` via `AddXxxModule()` calls:

- [src/Program.cs](../../src/Program.cs)

Implications for new modules:

- Add `Add<Module>Module()` call.
- Add event config registration in `AddSwapHtmxConfig()` (see [src/Infrastructure/MvcExtensions.cs](../../src/Infrastructure/MvcExtensions.cs)).
- Add controller→module mapping for view discovery in [src/Infrastructure/ModuleViewLocationExpander.cs](../../src/Infrastructure/ModuleViewLocationExpander.cs).

## Typed view paths

The project uses `[SwapViewSource(...)]` to generate type-safe view path constants.

Example: root shared views in [src/Views/ViewSources.cs](../../src/Views/ViewSources.cs).

Each module typically has its own `Views/ViewSources.cs` as well.

## Service design

Common patterns observed:

- A service interface (e.g. `IBookingService`) with a concrete service implementation.
- Result objects that carry `Success`, `ErrorMessage`, and sometimes status flags (e.g. `AlreadyExisted`).
- Services handle data access + domain rules; controllers translate to SwapResponse/toasts/navigation.

## “Stable IDs” rule

When building HTMX partial refresh:

- Decide the element id in the view and treat it as API.
- Refresh that element via Swap event configs.

See patterns in [src/Modules/Settings/Events/SettingsEventConfig.cs](../../src/Modules/Settings/Events/SettingsEventConfig.cs).
