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

## Follow-up (Direction)

Decision:

- Re-sending booking requests should be allowed and fully manageable from the booking UI (not limited to “Reminder only”).
- The UI should offer actions to re-send and to manage supplier request state transitions consistently.

This may require extending the current button/state logic in the booking item row UI to allow re-send in additional statuses.
