# Phase 1B — Booking List + Details UI

**Status:** ✅ Done

## Goal

Provide a bookings list and a booking detail screen where operations can manage supplier confirmations and vouchers.

## Codebase Reality

- Views:
  - `src/Modules/Bookings/Views/Index.cshtml`
  - `src/Modules/Bookings/Views/Details.cshtml`
  - Partials: `_BookingHeader.cshtml`, `_BookingItems.cshtml`, `_BookingItemRow.cshtml`
- Event-driven refresh:
  - `src/Modules/Bookings/Events/BookingEventConfig.cs`

## Swap.Htmx Orchestration (Current)

- Event key: `BookingEvents.Bookingitem.Status.Changed`
- Refreshes:
  - `BookingElements.BookingHeader`
  - `BookingElements.BookingItems`

## Known Issue (Observed) → Fix

### Symptom

Some booking-item actions (buttons) complete server-side (email sent / status updated) but the booking header/items UI does not always refresh.

### Root cause

The Bookings event handler needs the current `bookingId` to re-load the booking and re-render the refreshed partials.

Historically, `BookingEventConfig.GetBookingId(...)` only looked in `HttpContext.Items["bookingId"]` and route/query `id`. Booking item actions post `bookingId` as a **form field**, so the event handler could fail to resolve the booking id in some execution paths.

### Fix

`BookingEventConfig.GetBookingId(...)` now also checks posted form fields (`bookingId`, and `id` as a fallback), and query `bookingId`.

- Code: [src/Modules/Bookings/Events/BookingEventConfig.cs](../../../src/Modules/Bookings/Events/BookingEventConfig.cs)

## Acceptance Criteria (Met)

- Bookings index shows recent bookings.
- Booking details renders header + items and supports partial refresh.
