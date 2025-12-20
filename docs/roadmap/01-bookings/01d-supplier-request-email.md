# Phase 1D — Booking Request Email to Supplier

**Status:** ✅ Done

## Goal

Send a booking request email (and reminder) to the supplier contact.

## Codebase Reality

- Service: `BookingService.SendBookingRequestAsync`
- Controller:
  - `BookingController.RequestSupplier`
  - `BookingController.SendSupplierReminder`
- Dependency: `IEmailService`
- Tests exist for email behavior in `tests/BookingServiceTests.cs`.

## Acceptance Criteria (Met)

- Can send request email when supplier contact email exists.
- Reminder path works.
- Failures show toast and do not update state.
