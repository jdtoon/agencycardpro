# Phase 2B — B2B Client Model (Company Accounts)

**Status:** ✅ Done (Jan 2026)

## Goal

Support tour-operator/company accounts with credit terms and multiple contacts.

## Codebase Reality

- Extended `Client` entity: `src/Modules/Clients/Entities/Client.cs`
  - Added `ClientType` enum (Individual/Company)
  - Added `ClientStatus` enum (Active/OnHold/Suspended/Archived)
  - Added `CreditTermDays`, `CreditLimit`, `PreferredCurrencyCode`
- Created `ClientContact` entity: `src/Modules/Clients/Entities/ClientContact.cs`
  - Supports multiple contacts per client with primary designation
  - Includes communication preferences (quotes/invoices/bookings)
- Updated DTOs: `src/Modules/Clients/Services/ClientDtos.cs`
  - Extended `ClientFormDto`, `ClientListDto`, `ClientDetailsDto` with B2B fields
  - Added `ClientContactDto`, `ClientContactFormDto`
- Updated service: `src/Modules/Clients/Services/ClientService.cs`
  - CRUD operations include B2B fields
  - Details query includes contacts list
- Migration: `src/Migrations/*_AddB2BClientFields.cs`
- Tests: `tests/ClientServiceTests.cs`
  - Covers B2B field creation, updates, and query projections
  - Covers contact list retrieval

## Scope

### In

- Extend client domain to support company accounts (and keep compatibility with existing client records).
- Store credit terms, account status, preferred currency.

### Out

- Full accounting ledger
- Payment gateway integrations

## Technical Plan (Testable Increments)

### 2B.1 Data model redesign (minimally breaking) ✅

- Introduced fields on `Client` to support company vs individual:
  - `ClientType` (Company/Individual)
  - `CompanyName` (existing `Company` field retained)
  - `Status` (Active/OnHold/Suspended/Archived)
  - `CreditTermDays`, `CreditLimit` (optional)
  - `PreferredCurrencyCode`
- DB: EF Core migration complete.

### 2B.2 UI/UX adjustments 🟡

- Client list shows company/account status + terms (backend ready, UI needs update).
- Client modal supports company fields (backend ready, UI needs update).

### 2B.3 Services + validation ✅

- Updated `ClientService` DTOs and query filters.
- Added server validation for terms and status changes.

### 2B.4 Tests ✅

- Added unit tests for query filters and B2B field handling.

## Swap.Htmx

- Reuse existing client created/updated/deleted triggers.
- Ensure any new partials have stable element IDs.

## Acceptance Criteria

- ✅ Can create a company client with credit terms.
- ✅ Existing clients continue to work without data loss.
- ✅ Bookings + quotes can still link to clients.
- 🟡 UI displays B2B fields (backend complete, UI update needed for visual display).
