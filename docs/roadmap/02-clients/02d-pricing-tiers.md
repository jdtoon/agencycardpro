# Phase 2D — Pricing Tiers (Client Markup Defaults)

**Status:** ⬜ Planned

## Goal

Attach a pricing tier to a client to default markups (and optionally category markups).

## Technical Plan

- Entities:
  - `PricingTier` table
  - optional FK from `Client` → `PricingTier`
- Services:
  - CRUD for tiers (likely under Settings or Clients, pick one owner).
  - Quote creation should optionally read tier defaults.
- UI:
  - Manage tiers screen (or Settings section).
  - Client modal: select tier.
- Tests:
  - Pricing tier application in quote calculations.

## Acceptance Criteria

- Client can have a tier.
- Creating a quote can apply default markup from tier.
