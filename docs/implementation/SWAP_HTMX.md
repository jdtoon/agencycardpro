# Swap.Htmx (Actual Conventions)

## Purpose

Swap.Htmx is used to keep server-driven UI fast and predictable:

- Type-safe view paths (generated via `[SwapViewSource]`)
- Type-safe element IDs (optional, via `[SwapElementSource]`)
- Type-safe event names (generated via `[SwapEventSource]`)
- A server-side event bus that can refresh partials and emit toasts

## Where it’s configured

- Swap.Htmx middleware is enabled in the pipeline: [src/Infrastructure/ApplicationBuilderExtensions.cs](../../src/Infrastructure/ApplicationBuilderExtensions.cs)
- Module event configurations are registered in: [src/Infrastructure/MvcExtensions.cs](../../src/Infrastructure/MvcExtensions.cs)

## Controller patterns

Controllers typically inherit `SwapController` and use:

- `SwapView(viewName?, model)` for full-page renders.
- `SwapResponse()` for HTMX flows:
  - `.WithView(viewPathConstant, model)` to swap a partial
  - `.WithTrigger(eventName, payload?)` to fire an event
  - `.WithSuccessToast(...)` / `.WithErrorToast(...)` / `.WithWarningToast(...)`
  - `.WithNavigation(url, target: ".main-content")` for server-driven navigation

Example: [src/Modules/Bookings/Controllers/BookingController.cs](../../src/Modules/Bookings/Controllers/BookingController.cs)

## Event names and configs

Events are declared as constants on a `[SwapEventSource]` class and used via generated nested properties.

Example:

- Event source: [src/Modules/Settings/Events/SettingsEvents.cs](../../src/Modules/Settings/Events/SettingsEvents.cs)
- Event bus config: [src/Modules/Settings/Events/SettingsEventConfig.cs](../../src/Modules/Settings/Events/SettingsEventConfig.cs)

Pattern in event configs:

- `events.When(SomeEvent)`
  - `.RefreshPartialAsync("element-id", SomeViews.Partials.SomePartial, async ctx => model)`
  - `.SuccessToast("...")`

## HTMX request branching

Some controllers return only the grid partial when the request targets a specific element.

Example pattern (quotes list):

- checks `Request.Headers["HX-Target"]` and returns a partial SwapResponse for `quote-list`.

See: [src/Modules/Quotes/Controllers/QuoteController.cs](../../src/Modules/Quotes/Controllers/QuoteController.cs)

## Naming conventions (observed)

- Element IDs are stable, kebab-case (e.g. `room-types-list`, `suppliers-list`).
- Event names are dot-separated, lower-case (e.g. `roomtype.created`).
- Partial refresh targets are explicit and narrow.
