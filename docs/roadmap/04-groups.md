# Phase 4 — Group Handling

**Status:** ⬜ Planned

## Goal

Support group quotations (pax-based pricing, FOC rules) and operational group data.

## Plan (High Level)

- Decide ownership: Quotes module vs a dedicated Groups module.
- Data model changes:
  - Extend Quote with group fields (pax breakdown, FOC basis).
  - Pricing calculations updated for pax tiers.
- UI:
  - Quote builder adds group mode.
- Tests:
  - Pax-tier pricing + FOC calculations.

## Acceptance Criteria

- Can create a group quote with pax breakdown.
- Totals reflect pax tiers + FOC policy.
