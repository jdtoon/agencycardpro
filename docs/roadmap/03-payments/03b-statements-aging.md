# Phase 3B — Statements & Aging

**Status:** ⬜ Planned

## Goal / user value

Give the DMC a reliable “what does this client owe us” view:

- Statement of account (transactions)
- Aging buckets (0–30 / 31–60 / 61–90 / 90+)

## Current codebase reality

- Clients exist, but there is no “client account” page yet (clients are mostly CRUD/list + modal flows).
- There is no invoicing or payments ledger yet.

This phase depends on Phase 3A (payments) and ideally Phase 8 (invoicing). We can still ship an **interim statement** based on bookings + payments.

## Scope

### In

- Generate statement on-demand “as of” a date.
- Export one format first (CSV recommended for MVP).
- Aging summary.

### Out

- Storing monthly statement snapshots (until needed for accounting/legal).
- Full accounting ledger.

## Data model

No new tables required if we generate on-demand.

DTOs (suggested):

- `ClientStatementRowDto` (Date, Ref, Description, Debit, Credit)
- `ClientAgingDto` (Current, Days31To60, Days61To90, Over90)

## Services

- `IClientStatementService`
  - `GetStatementAsync(clientId, asOfDate)`
  - `GetAgingAsync(clientId, asOfDate, bucketDays = [30,60,90])`

Interim rules (until invoices exist):

- Debit: booking selling total at “booking confirmed” time (decide: confirmed vs created)
- Credit: payments received

Once invoices exist:

- Debit: invoice totals
- Credit: payments allocated to invoices (or booking)

## Endpoints (controllers/actions)

Recommend adding a dedicated client account page (server-driven):

- `GET /Client/Account?id=...` (full view)
- `GET /Client/Statement?clientId=...&asOf=...` (partial)
- `GET /Client/AgingSummary?clientId=...&asOf=...` (partial)
- `GET /Client/StatementCsv?clientId=...&asOf=...` (download)

## UI/UX

- A “Statement” tab/section on the client account page:
  - date picker (as-of)
  - statement table
  - aging summary
  - export CSV

## Swap.Htmx

- Changing the as-of date triggers a refresh of:
  - statement table
  - aging summary

Use stable ids:

- `client-statement`
- `client-aging`

## Tests

- Aging bucket allocation
- As-of behavior (transactions after as-of date excluded)

## Acceptance criteria

- Statement renders for a client as-of a date.
- Aging buckets match the defined rules.
- CSV export matches the visible statement.
