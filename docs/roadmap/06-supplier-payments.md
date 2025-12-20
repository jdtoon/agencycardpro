# Phase 6 — Supplier Payment Tracking

**Status:** ⬜ Planned

## Goal

Track what is owed to suppliers and what has been paid, per booking item.

## Codebase Reality

- Booking items already include `PaidToSupplier` flags.
- No supplier payment ledger entities yet.

## Plan (Testable Increments)

- Decide minimal viable approach:
  - Option A: Keep per-item `PaidToSupplier` + record payment reference on item.
  - Option B: Add `SupplierPayment` + allocation items.
- UI:
  - Supplier ledger page and/or per-supplier detail.
- Tests:
  - Owed totals by supplier.

## Acceptance Criteria

- See outstanding supplier amounts.
- Record supplier payment and reconcile items.
