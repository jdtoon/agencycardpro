# Phase 4 — Group Handling

**Status:** ✅ Complete (Jan 2026)

## Goal / user value

Enable group quotes (e.g. 25 pax) with:

- Pax breakdown
- FOC rules
- Group-specific presentation in quote output

## Current codebase reality

- Quote builder exists and persists quote configuration/state.
- Pricing logic exists (see `IPricingService` usage in quotes/bookings).
- There is no “group” concept beyond the booking `Pax` integer.

## Scope

### In

- Group fields on Quote
- Basic FOC policy support
- Quote builder UX for group mode

### Out

- Rooming list (that’s Phase 5)
- Complex allotment/series bookings

## Ownership

Recommendation: implement as an enhancement inside the Quotes module first (lowest friction).

## Data model

Extend `Quote` with minimally invasive fields:

- `IsGroup` (bool)
- `Pax` (int) and/or breakdown:
  - `Adults`, `Children`, `Infants`
- FOC:
  - `FocPax` (int)
  - `FocBasis` (string, e.g. `"1 per 15"`)

Migration:

- add nullable columns to avoid breaking existing quotes

## Services

- Extend quote pricing/building pipeline to:
  - compute totals based on paying pax (Pax - FOC)
  - carry group fields into preview and PDF viewmodels

Decision (MVP):

- FOC affects **selling** totals (paying pax) only.
- Supplier cost assumptions are unchanged by FOC unless explicitly modeled later.

## UI/UX

In quote builder:

- Toggle: FIT vs Group
- When Group:
  - show pax fields
  - show FOC configuration
- Preview reflects group pax

## Swap.Htmx

- Group toggle triggers refresh of the preview panel (existing live preview pattern).

## Tests

- FOC math (paying pax)
- Totals stable when toggling group mode

## Acceptance criteria

- Can create a quote marked as group with pax breakdown.
- Quote totals are computed using paying pax (respecting FOC).
