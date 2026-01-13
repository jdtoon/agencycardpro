# Phase 0 — UX Excellence

**Status:** ✅ Complete

## Goal

Make existing features discoverable and fast to use (especially first-time setup), without adding new domain complexity.

## Codebase Reality (as of Jan 2026)

- ✅ Onboarding wizard exists: `src/Modules/Onboarding/*`.
- ✅ Clients/Inventory/RateCards/Quotes flows exist.
- ✅ Empty states with CTAs across all modules.
- ✅ Contextual help callouts on key screens.

## Scope

### In

- Onboarding (polish + completion tracking + skip behavior)
- Empty states with actionable next steps
- Lightweight contextual help and “what next” hints
- Keyboard shortcuts / command palette (if already present elsewhere)

### Out

- Major redesign / new visual system
- New domain modules (payments, invoicing, etc.)

## Technical Plan (Testable Increments)

### 0.1 Onboarding wizard hardening ✅

- **UI/UX:** ensure each step can resume, validates required fields, and shows progress.
- **Controllers:** keep flow server-driven (`SwapController`).
- **Persistence:** if currently stored in settings/session, confirm behavior across logins.
- **Acceptance:** user can complete wizard end-to-end and lands in a usable area.

**Completed (Jan 2026):**
- Progress bar shows checkmarks (✓) for completed steps with visual distinction.
- Completion screen redesigned with actionable next step cards (Rate Cards, New Quote, Inventory, Settings).
- Server-driven flow preserved; state persisted in DB via SystemSettings.

### 0.2 Empty states (module-by-module) ✅

- **Views:** add empty state partials for list screens.
- **Behavior:** each empty state links to the single next action (create supplier, create inventory item, etc.).
- **Acceptance:** empty state contains exactly one primary action.

**Completed (Jan 2026):**
- Bookings: rewrote minimal empty state with proper `.empty-state` CSS, icon, CTA linking to Quote Builder.
- Inventory: added CTA button ("+ Add First Item") when no filters active.
- RateCards: refactored to use `.empty-state` CSS classes, added filter awareness.
- Clients & Quotes already had proper empty states.

### 0.3 Contextual help ✅

- **Approach:** server-rendered help blocks/partials.
- **Acceptance:** help content is not duplicated; prefer linking to docs.

**Completed (Jan 2026):**
- Created shared `_HelpCallout.cshtml` partial with dismissible support (localStorage-based).
- Added help callouts to: Quotes, Inventory, RateCards, Bookings, Clients index pages.
- Uses existing `.info-callout` CSS pattern for consistent styling.

## Swap.Htmx Notes

- Keep all content swaps server-driven; use JS only where HTMX cannot.
- Use existing event patterns and generated element IDs.

## Acceptance Criteria

- ✅ First-time user can: onboarding → create supplier/inventory/rate card → create quote.
- ✅ No screen ends in a dead-end state.
