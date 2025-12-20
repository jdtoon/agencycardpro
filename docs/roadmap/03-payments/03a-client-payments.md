# Phase 3A — Client Payment Tracking

**Status:** ⬜ Planned

## Goal

Track payments received against bookings (deposit/part/balance/full/refund).

## Codebase Reality

- No payment entities/modules found yet.
- Bookings exist and are the natural anchor for payments.

## Technical Plan (Testable Increments)

### 3A.1 Data model

- Add `BookingPayment` entity linked to `Booking`.
- Add enums: `PaymentType`, `PaymentMethod`.
- Migration: new table + indexes.

### 3A.2 Service layer

- `IPaymentService` (or `IBookingPaymentsService`) with:
  - Add payment
  - List payments for booking
  - Delete/void payment (decide policy)
  - Compute paid total + outstanding

### 3A.3 UI

- Booking details adds a “Payments” section.
- Modal to record payment.

### 3A.4 Swap.Htmx

- Trigger event `booking.payment.changed` to refresh:
  - payments list region
  - booking header totals/outstanding

### 3A.5 Tests

- Payment totals, outstanding logic.

## Acceptance Criteria

- Record a payment against a booking.
- Booking shows paid total + outstanding.
