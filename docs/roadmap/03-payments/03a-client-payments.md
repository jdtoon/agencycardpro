# Phase 3A — Client Payment Tracking

**Status:** ⬜ Planned

## Goal / user value

Record money received from a client (deposit/part/balance/full/refund) against a booking and surface:

- Total paid
- Outstanding balance
- Payment history

## Current codebase reality

- Bookings exist and are the natural anchor for payments: [src/Modules/Bookings/Entities/Booking.cs](../../../src/Modules/Bookings/Entities/Booking.cs)
- No `BookingPayment` entity exists yet (no AR module).
- Swap.Htmx event refresh is the established pattern for multi-region UI updates.

## Scope

### In

- Payments recorded against a booking (not a full accounting ledger)
- Support deposits, partials, refunds
- UI on booking details to record and view payments

### Out

- Payment gateways / card processing
- Multi-booking allocations (one payment paying multiple bookings)
- Full double-entry ledger

## Data model

Add a booking-anchored payments table.

### Entity: `BookingPayment`

Recommended fields (minimal, auditable):

- `Id`
- `BookingId` (FK)
- `Type` (`Deposit`, `PartPayment`, `Balance`, `Full`, `Refund`)
- `Method` (`BankTransfer`, `Card`, `Cash`, `Other`)
- `Amount` (decimal, stored in booking selling currency)
- `CurrencyCode` (string; should match booking selling currency for MVP)
- `PaymentDate` (date of receipt)
- `Reference` (bank ref / receipt id)
- `Notes`
- `CreatedAt`, `CreatedByUserId`
- Optional (recommended): `IsVoided`, `VoidedAt`, `VoidedReason` (prefer void over delete)

Indexes:

- `(BookingId, PaymentDate)`

## Services

Place in Bookings first (simplest; avoids a new module until needed).

- `IBookingPaymentsService`
  - `AddAsync(bookingId, dto)`
  - `VoidAsync(paymentId, reason)` (or `DeleteAsync` if you explicitly choose hard delete)
  - `ListForBookingAsync(bookingId)`
  - `ComputeTotalsAsync(bookingId)`

## Endpoints (controllers/actions)

Add to booking flow (mirrors existing booking-item actions).

- `POST /Booking/AddPayment` (form submit)
- `POST /Booking/VoidPayment` (form submit)
- `GET /Booking/PaymentsList?bookingId=...` (partial)

## UI/UX

Booking details adds a Payments region:

- Partial: `BookingsViews.Partials.BookingPayments` (new)
- Stable target id: `booking-payments`

Interaction:

- “Record payment” opens a modal (server-rendered) or inline form (simpler).
- On submit success:
  - show success toast
  - refresh payments list
  - refresh booking header totals (paid/outstanding)

## Swap.Htmx orchestration

Add a new event:

- `booking.payment.changed`

Event bus config should refresh:

- `booking-header` (or whatever header id exists)
- `booking-payments`

Pattern reference:

- Settings refresh pattern: [src/Modules/Settings/Events/SettingsEventConfig.cs](../../../src/Modules/Settings/Events/SettingsEventConfig.cs)

## DB/migrations

- EF migration to add `BookingPayments` table

## Tests

- Unit/service tests for:
  - totals (paid/outstanding)
  - refund behavior (does it reduce total paid?)
  - void behavior (excluded from totals)

Pattern reference:

- Booking service tests: [tests/BookingServiceTests.cs](../../../tests/BookingServiceTests.cs)

## Acceptance criteria

- Can record a payment against a booking.
- Booking shows paid total and outstanding amount.
- Payment history is visible and voiding a payment does not erase audit trail.
