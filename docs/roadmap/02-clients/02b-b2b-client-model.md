# Phase 2B — B2B Client Model (Company Accounts)

**Status:** ⬜ Planned

## Goal

Support tour-operator/company accounts with credit terms and multiple contacts.

## Codebase Reality

- Existing client model is basic: `src/Modules/Clients/Entities/Client.cs`.
- Bookings already reference `ClientId` and expect B2B workflows.

## Scope

### In

- Extend client domain to support company accounts (and keep compatibility with existing client records).
- Store credit terms, account status, preferred currency.

### Out

- Full accounting ledger
- Payment gateway integrations

## Technical Plan (Testable Increments)

### 2B.1 Data model redesign (minimally breaking)

- Introduce fields on `Client` to support company vs individual:
  - `ClientType` (Company/Individual)
  - `CompanyName` (or rename existing `Company` field carefully)
  - `Status` (Active/OnHold/Suspended/Archived)
  - `CreditTermDays`, `CreditLimit` (optional)
  - `PreferredCurrencyCode`
- DB: EF Core migration + data migration strategy for existing rows.

### 2B.2 UI/UX adjustments

- Client list shows company/account status + terms.
- Client modal supports company fields (progressive disclosure).

### 2B.3 Services + validation

- Update `ClientService` DTOs and query filters.
- Add server validation for terms and status changes.

### 2B.4 Tests

- Add unit tests for query filters and migrations/transform assumptions.

## Swap.Htmx

- Reuse existing client created/updated/deleted triggers.
- Ensure any new partials have stable element IDs.

## Acceptance Criteria

- Can create a company client with credit terms.
- Existing clients continue to work without data loss.
- Bookings + quotes can still link to clients.
