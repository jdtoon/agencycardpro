# Phase 2C — Multiple Contacts per Client

**Status:** ⬜ Planned

## Goal

Allow multiple contacts per company account, with flags for quote/invoice recipients.

## Technical Plan

- Entities:
  - Add `ClientContact` entity with FK to `Client`.
  - Add `IsPrimary`, and communication preference flags.
- Data access:
  - Update client details view-model to include contacts.
- UI:
  - Client details modal shows contact list.
  - Add “Add/Edit contact” modal.
- Swap.Htmx:
  - New events for contact created/updated/deleted that refresh contacts list region.
- Tests:
  - Service tests for CRUD + primary contact enforcement.

## Acceptance Criteria

- A client can have multiple contacts.
- Exactly one primary contact (or clearly defined rule).
