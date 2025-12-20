# Phase 8 — Invoicing & Statements

**Status:** ⬜ Planned

## Goal

Generate invoices for bookings with credit terms, and produce statements.

## Plan

- Decide invoice anchor: Booking (recommended) vs Quote.
- Entities:
  - `Invoice` (types: proforma/deposit/balance/full/credit note)
- PDF:
  - QuestPDF template(s) aligned with branding.
- UI:
  - Booking screen: create invoice, list invoices, download PDF.
- Swap.Htmx:
  - Events to refresh invoice list and booking header.
- Tests:
  - Invoice totals and status transitions.

## Acceptance Criteria

- Create an invoice for a booking.
- Download invoice PDF.
