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

## Acceptance Criteria (Met)

- Bookings index shows recent bookings.
- Booking details renders header + items and supports partial refresh.
