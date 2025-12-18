# AgencyCardPro — Deep Codebase + Roadmap Review

This document is a **grounded** review of the current implementation (as found in `src/`) mapped against the product intent in `docs/ROADMAP.md`.

## Executive Summary

- The **core Excel-replacement loop is real and solid**: Inventory → Rate Cards → Quote Builder → PDF → Email + History is implemented and cohesive.
- The modular monolith + HTMX/Swap pattern is consistently applied and fits the “small team, fast iteration” reality of a DMC.
- The **big roadmap bets (Bookings, supplier confirmations, payments, vouchers, B2B client accounts)** are not implemented yet (no `Bookings` module exists).
- The most important “sell-to-many” readiness gap inside a single tenant is **authorization consistency**: permissions exist, but enforcement is inconsistent across modules.

## Roadmap Mapping (What’s True vs What’s Aspirational)

### ✅ “What’s Built & Working” (Roadmap claim)

The following are **present in code** and appear feature-complete in the single-tenant sense:

- **Inventory**: CRUD + filtering/pagination, permission-gated.
  - Controller: `src/Modules/Inventory/Controllers/InventoryController.cs`
- **Rate Cards**: seasons, activation rules, templates, duplication, export/import.
  - Controller: `src/Modules/RateCards/Controllers/RateCardController.cs`
  - Service: `src/Modules/RateCards/Services/RateCardService.cs`
- **Quote Builder**: stateful builder, selector, preview, save, autosave, version snapshots.
  - Controller: `src/Modules/Quotes/Controllers/QuoteController.cs`
  - Service: `src/Modules/Quotes/Services/QuoteService.cs`
- **PDF generation**: implemented with QuestPDF (not Chromium).
  - Service: `src/Services/QuestPdfGeneratorService.cs`
- **Email integration**: quote email modal + send + history.
  - Controller: `src/Modules/Email/Controllers/EmailController.cs`
- **Client database**: implemented as a “basic contacts” model (not B2B accounts).
  - Entity: `src/Modules/Clients/Entities/Client.cs`
  - Controller: `src/Modules/Clients/Controllers/ClientController.cs`
- **User management**: implemented in Settings (create/edit users + permission toggles).
  - Controller: `src/Modules/Settings/Controllers/SettingsController.cs`
- **Agency branding**: agency settings + theme.css + settings.json endpoints.
  - Controller: `src/Modules/Branding/Controllers/BrandingController.cs`
- **Dashboard**: component endpoints returning partials.
  - Controller: `src/Controllers/HomeController.cs`
- **Audit**: separate audit db + admin-only UI.
  - Controller: `src/Modules/Audit/Controllers/AuditController.cs`

### 🔴 “Critical Gaps” (Roadmap claim) — Confirmed Missing

- **Bookings module**: not present.
  - No files under `src/Modules/Bookings/**`.
- **Supplier confirmation workflow**: not present (beyond roadmap stubs / generated artifacts).
- **Payment tracking (client & supplier), invoicing, statements**: not present.
- **Group handling**: roadmap describes pax-based tiers and rooming lists; current quote builder is FIT-centric.
- **Vouchers**: not present.
- **True B2B client accounts**: roadmap’s `Client` + `ClientContact` + credit terms model is not implemented.

## Module Deep Dive

### Auth + Permissions

**What’s strong**
- Centralized permission checks exist via `IPermissionService` (`src/Modules/Auth/Services/PermissionService.cs`).
- Admin bypass is supported.
- Identity + cookie auth is used; login is rate-limited (`EnableRateLimiting("auth")`).

**Key risks / inconsistencies**
- Permissions are applied inconsistently:
  - Inventory is guarded with `[RequirePermission("CanManageInventory")]`.
  - Clients + Email do explicit permission checks in controller actions.
  - Rate Cards and Quotes controllers are `[Authorize]` only (no consistent “can edit own vs all” gate at controller/service level).
- `PermissionService` defaults **some permissions to true** when claims are missing:
  - `CanSendEmail`, `CanViewEmailHistory`, `CanViewClients` return `... ?? true`.
  - That makes permissions “opt-out” rather than “opt-in”, which is surprising if Settings UI is presenting granular permissions.

**Recommendation (highest priority)**
- Decide one clear permission strategy and enforce it uniformly:
  - Either: “all agents can do everything” (then remove/ignore granular perms), or
  - “granular perms matter” (then default missing claims to **false**, and gate Quote/RateCard endpoints).

### Inventory

- Controller follows Swap partial update pattern.
- Correctly checks for HTMX target before returning partial updates.
- Has explicit permission attribute.

### Rate Cards

**What’s strong**
- Good support for real-world DMC contract management:
  - Seasons + overlap validation.
  - Activation rules driven by `AgencySettings` (single-active vs multiple-active + overlap warn/block).
  - Templates, duplication (including date-shift), export/import.

**Design/implementation concerns**
- **Authorization is not enforced at the controller/service layer**:
  - `RateCardService` returns all rate cards and allows updates/deletes purely by id.
  - If you intend “own vs all” permissions, add checks using `CreatedByUserId`.
- **Non-hotel rates depend on a “placeholder room type”**:
  - In `CreateSeasonAsync`, non-hotel rates use `RoomTypeId` from the first room type, else `1`.
  - This is fragile and can break on a fresh DB if id `1` doesn’t exist.

**Recommendations**
- Introduce a dedicated “Generic” room type, or refactor non-hotel rates so they don’t require a room type FK.
- Align controller endpoints to permission rules (edit/delete/activate/archive).

### Quotes

**What’s strong**
- Quote builder is cleanly server-driven:
  - Uses Swap state (`[FromSwapState] QuoteBuilderState`).
  - Preview is computed server-side via a view model builder.
- Reference numbering is correctly treated as a “preview” until save.
- Versioning exists via `IQuoteVersionService.CreateVersionAsync`.

**Concerns**
- Like Rate Cards, Quote service endpoints are not permission-gated.
- Quote search queries reference `q.Client.Email` without explicitly including `Client` in the query; EF can translate, but it’s worth validating query shape/perf.
- `ItemOverrides` JSON is treated defensively (try/catch + warning), which is good; but it’s easy for this field to become a “junk drawer” over time.

**Recommendations**
- Enforce permissions for quote edit/delete/status changes.
- Put a clear schema/versioning strategy around `ItemOverrides` if it keeps growing.

### Clients

- Current entity is a basic contact record (`Name`, `Company`, `Email`, `Phone`, etc.).
- Roadmap’s B2B features (company accounts, multiple contacts, credit terms, pricing tiers) are not present.

**Recommendation**
- If Phase 2 is truly critical, plan the migration path:
  - Decide whether to evolve `Client` in-place or introduce new entities (`ClientAccount`, `ClientContact`).

### Email

- Configuration guardrails are in place (`_emailService.IsConfigured`).
- Permission checks exist, but are undermined if claims are missing and `PermissionService` defaults to true.

### Branding

- Agency settings are treated as a singleton row (created on first access).
- Theme CSS is generated dynamically and served from `/branding/theme.css`.

**Note**
- There are hard-coded default colors in the controller; that’s fine as defaults, but it’s worth centralizing defaults so you don’t end up with multiple “default sources of truth”.

### Settings

- `SettingsController` is a large controller that mixes direct EF access with some service usage.
- It includes user management and master data management.

**Recommendation**
- Consider moving the bulk of data operations behind `SettingsService` for testability and consistency, especially as Settings grows.

### Audit

- Separate audit DB + admin-only UI is a strong operational feature.
- Filter/table endpoints are clean and paginated.

## Cross-Cutting Concerns

### Audit Fields / Ownership

- `AppDbContext.SaveChangesAsync` applies `CreatedByUserId` / `ModifiedByUserId` and timestamps for `IAuditableEntity`.
  - File: `src/Data/AppDbContext.cs`
- This is a good foundation for ownership-based permissions — but only if controllers/services actually enforce it.

### Feature Flags / Tiering

- Feature flag infrastructure is currently a placeholder:
  - `src/Settings/FeatureFlags.cs` defines no flags and no methods.
  - Yet `_Layout` injects `IFeatureFlagService`, suggesting planned use.

**Recommendation**
- If pricing tiers are part of the go-to-market, implement enforcement at one of:
  - deployment-level flags (per tenant/container), or
  - DB-level subscription plan (more SaaS-like).

### Documentation Drift

- `docs/PROJECT_STRUCTURE.md` still references PuppeteerSharp/BrowserService for PDF generation.
- The real implementation is QuestPDF.

**Recommendation**
- Update `docs/PROJECT_STRUCTURE.md` so the “source of truth” matches the codebase (reduces future confusion for you and for buyers).

## Prioritized Recommendations

### Do these first (high risk / high leverage)

1. **Normalize authorization** for Quotes + Rate Cards (and review defaults that return true when claims are missing).
2. Fix the **non-hotel placeholder room type** approach so new DBs can’t break.
3. Decide your **tiering strategy** (deployment flags vs in-app plan) and implement minimal enforcement.

### Next (product acceleration)

1. Phase 0 UX: onboarding wizard + stronger empty states (you already have some empty-state copy patterns).
2. Phase 2 B2B clients: implement company accounts + contacts + credit terms (this is a prerequisite for bookings + payments).

### Later (big roadmap bets)

- Bookings module with supplier confirmation workflow.
- Vouchers, invoicing, payments, statements.

---

If you want, I can take the next step and turn the “Normalize authorization” recommendation into concrete code changes (minimal, targeted), starting with the most dangerous endpoints: delete/edit/status changes for Rate Cards and Quotes.
