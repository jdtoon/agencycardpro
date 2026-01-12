# Phase 1C — Supplier Confirmation Workflow

**Status:** ✅ Done

## Goal

Track per-service supplier status (requested/confirmed/declined/etc.) and derive booking-level status.

## Codebase Reality

- Enum + fields: `src/Modules/Bookings/Entities/Booking.cs` (`SupplierStatus`, timestamps)
- Service update logic: `BookingService.UpdateItemSupplierStatusAsync`
- Controller endpoints:
  - `BookingController.RequestSupplier`
  - `BookingController.ConfirmSupplier`
  - `BookingController.DeclineSupplier`

## Swap.Htmx

- Controller triggers `BookingEvents.Bookingitem.Status.Changed`.
- Event config refreshes booking header + items.

## Acceptance Criteria (Met)

- Marking all items confirmed sets booking status to Confirmed.
- Item timestamps update appropriately.
