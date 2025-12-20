# Phase 3B — Statements & Aging

**Status:** ⬜ Planned

## Goal

Provide client account statements and aging summaries for outstanding balances.

## Plan

- Decide whether to store statements or generate on demand.
- Define “as of date” behavior.
- UI:
  - Client details includes statement tab.
  - Export PDF/CSV (optional, choose one).
- Tests:
  - Aging bucket logic.

## Acceptance Criteria

- Statement shows invoices/payments (once invoicing exists) or bookings/payments interim.
- Aging summary matches defined buckets.
