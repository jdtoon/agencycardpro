# UI Patterns (Actual)

## Interaction model

- First load is a normal full-page MVC render.
- Most interactions are HTMX posts/gets that swap **partials** into stable targets.
- For multi-region updates, controllers trigger a Swap event and the event bus refreshes the relevant partials.

Concrete examples:

- Settings CRUD refreshes list partials like `room-types-list`: [src/Modules/Settings/Events/SettingsEventConfig.cs](../../src/Modules/Settings/Events/SettingsEventConfig.cs)
- Booking item operations trigger a status-changed event and refresh header/items: [src/Modules/Bookings/Controllers/BookingController.cs](../../src/Modules/Bookings/Controllers/BookingController.cs)

## “Stable target id” rule

- Any region intended to be refreshed should have a stable element id.
- Treat those ids as API: don’t rename lightly.

## Refresh strategy (decision)

Use either approach depending on context:

- **Event-driven multi-region refresh** when one action affects multiple areas of the screen.
	- Example: booking item actions should refresh both booking header and booking items.
- **Inline swap** when the impact is truly local (e.g., replace a single row/card) and you can keep the rest of the UI consistent.

## Optional: booking activity log (direction)

For key operational actions (supplier request/confirm/decline, voucher generated/sent), we want a booking activity log region in the future.

- It should be server-rendered and have a stable element id.
- It should refresh via the same booking-item change event(s).

## Toasts

- Prefer toasts for immediate feedback on HTMX actions.
- Use success/warning/error to match the business meaning.

## Navigation

- For flows that should land the user somewhere else (e.g. convert quote → booking details), use server-driven navigation via Swap response.

See: Convert-from-quote flow in [src/Modules/Bookings/Controllers/BookingController.cs](../../src/Modules/Bookings/Controllers/BookingController.cs)

## Forms + validation

- CSRF is enforced globally (AutoValidateAntiforgeryToken).
- Prefer server validation returning SwapResponse with `.WithErrorToast(...)` and leaving the user on the same screen.

See: settings validation style in [src/Modules/Settings/Controllers/SettingsController.cs](../../src/Modules/Settings/Controllers/SettingsController.cs)
