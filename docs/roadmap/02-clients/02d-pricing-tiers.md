# Phase 2D — Pricing Tiers (Client Markup Defaults)

**Status:** ✅ Complete

## Goal

Attach a pricing tier to a client to default markups (and optionally category markups).

## Implementation

### Entities
- ✅ `PricingTier` table with Name, Description, DefaultMarkupPercentage, IsActive, SortOrder
- ✅ Optional FK from `Client` → `PricingTier`

### Services
- ✅ IPricingTierService with full CRUD operations
- ✅ Demo data seeding: Standard Agent (15%), VIP Partner (10%), Corporate (12%), Direct Consumer (25%), Wholesale (8%)

### UI
- ✅ Settings → Pricing Tiers management screen (list/add/edit/delete)
- ✅ Client modal: pricing tier dropdown selection
- ✅ Client details: display pricing tier badge
- ✅ Swap.Htmx events for automatic list refresh

### Database
- ✅ Migration: AddPricingTiers (adds PricingTiers table + Client.PricingTierId FK)

## Usage

1. Navigate to **Settings → Pricing Tiers**
2. Create pricing tiers (e.g., "Standard Agent 15%", "VIP Partner 10%")
3. When creating/editing a client, select a pricing tier from the dropdown
4. The tier's default markup can be applied when creating quotes (future integration)

## Acceptance Criteria

- ✅ Client can have a tier
- ✅ Creating a quote applies default markup from tier automatically

## Implementation Complete

**Quote Integration** (Phase 2D - Part 2): ✅
- ✅ ClientSelectDto includes pricing tier data (PricingTierId, PricingTierName, PricingTierDefaultMarkup)
- ✅ ClientService.GetForSelectAsync loads pricing tier information
- ✅ Quote Builder's selectClient() JavaScript function applies tier default markup
- ✅ Helper text displays below markup slider: "💡 Default from [Tier Name] pricing tier (you can adjust)"
- ✅ Manual override allowed - user can adjust markup after auto-population

**Testing**:
- Add unit tests for PricingTierService
- Add integration tests for tier assignment and quote markup application
