# Phase 1A — Quote → Booking Conversion

**Status:** ✅ Done

## Goal

Convert an accepted quote into a tracked booking that becomes the operational source-of-truth.

## Codebase Reality

Implemented in:

- Conversion service: `src/Modules/Bookings/Services/BookingService.cs` (`ConvertFromQuoteAsync`)
- Controller action: `src/Modules/Bookings/Controllers/BookingController.cs` (`ConvertFromQuote`)
- Entity: `src/Modules/Bookings/Entities/Booking.cs`
- Tests: `tests/BookingServiceTests.cs`

## Scope (Done)

- Create a `Booking` linked to `Quote`.
- Create `BookingItem` rows from selected rate cards.
- Idempotent conversion (same quote won’t create duplicate bookings).

## Technical Notes

- Booking numbering via `IBookingNumberingService`.
- Totals estimated from rate cards; stored onto booking.

## Acceptance Criteria (Met)

- Converting a quote with a linked client creates exactly one booking.
- Re-converting same quote returns existing booking.
- Booking totals are populated and coherent.
