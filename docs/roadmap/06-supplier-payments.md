# Phase 6 — Supplier Payment Tracking

**Status:** ✅ Complete (Jan 2026)

## Goal / user value

Give ops/finance a reliable “what do we owe suppliers” view and a way to record payments against booking items.

## Current codebase reality

- Booking items already carry a coarse paid flag and timestamp: [src/Modules/Bookings/Entities/Booking.cs](../../src/Modules/Bookings/Entities/Booking.cs)
  - `PaidToSupplier`, `PaidToSupplierAt`
- There is no supplier payment ledger (no payment references, partial allocations, or per-supplier totals).

## Scope

### In

- Supplier payables list (per supplier + per booking item)
- Record supplier payments and allocate to booking items

### Out

- Full supplier invoicing workflow
- Multi-currency payables settlement (MVP can require same currency per supplier payment)

## Data model

Keep existing flags for display, but make them **derived** from allocations.

Decision:

- Supplier payments can be **partial** and can be allocated across multiple booking items.
- Booking item “paid” status is **derived** from allocations (do not treat `PaidToSupplier` as an editable source of truth).

### Entity: `SupplierPayment`

- `Id`
- `SupplierId`
- `PaymentDate`
- `Amount`
- `CurrencyCode`
- `Reference`
- `Notes`
- `CreatedAt`, `CreatedByUserId`

### Entity: `SupplierPaymentAllocation`

- `Id`
- `SupplierPaymentId`
- `BookingItemId`
- `Amount`

Indexes:

- `SupplierPayment(SupplierId, PaymentDate)`
- `SupplierPaymentAllocation(BookingItemId)`

## Services

- `ISupplierPaymentsService`
  - List outstanding booking items by supplier (what’s owed)
  - Create supplier payment
  - Allocate payment to items
  - Compute supplier balance (owed vs paid)

## Endpoints

Recommend a new controller in a new module (clean separation):

- `GET /SupplierPayments` (ledger view)
- `GET /SupplierPayments/Supplier?id=...` (detail)
- `POST /SupplierPayments/RecordPayment`
- `POST /SupplierPayments/AllocatePayment`

## UI/UX

Start with a list view (server-driven):

- Supplier list with total outstanding
- Supplier detail shows booking items (date/service/cost) + paid status
- “Record payment” flow that lets you allocate to items (simple checklist + amount per item)

## Swap.Htmx

Event: `supplierpayment.changed` refreshes:

- supplier totals list
- current supplier detail panel

## Tests

- Outstanding totals per supplier
- Allocation rules (cannot allocate more than owed)
- Paid flag derivation (item becomes paid when allocations cover it)

## Acceptance criteria

- User can see total outstanding per supplier.
- User can record allocations and booking items update to “paid” when covered.
