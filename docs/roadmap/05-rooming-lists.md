# Phase 5 — Rooming Lists

**Status:** ⬜ Planned

## Goal

Manage detailed guest lists and room allocations for group bookings.

## Plan

- Entities:
  - `RoomingListEntry` linked to `Booking`.
- UI:
  - Booking details gains “Rooming List” section.
  - Import/export decisions (CSV first).
- Swap.Htmx:
  - Events to refresh rooming list region on CRUD/import.
- Tests:
  - Import mapping validation (if implemented).

## Acceptance Criteria

- Add/edit guest entries.
- Export rooming list.
