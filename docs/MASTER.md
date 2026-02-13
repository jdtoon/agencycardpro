# AgencyCardPro — LLM Context (Start Here)

This is the single "handoff" document to give an LLM global context. It is intentionally short and does **not** duplicate the Swap.Htmx API/reference.

## Product Snapshot

- **What:** Complete agency management system for DMCs/ground handlers — rate cards, quotes, bookings, payments, invoicing.
- **Target user:** Small/medium DMCs (2–15 staff) selling offline to tour operators.
- **Stack:** ASP.NET Core 9 (MVC) + HTMX + Swap.Htmx + SQLite (EF Core) + QuestPDF.
- **Icons:** Emoji only (📊 📅 🏨 ⚡ ⚙️). No icon library.

## Implemented Modules

| Module | Description |
|--------|-------------|
| **Auth** | Authentication, users, roles, permissions |
| **Audit** | Complete audit trail of all changes |
| **Inventory** | Hotels, Flights, Excursions, Transfers, Visas |
| **RateCards** | Seasonal pricing, room types, import/export |
| **Quotes** | Builder, PDF generation (6 templates), versioning |
| **Bookings** | Quote-to-booking, supplier workflow, vouchers |
| **Dashboard** | Main dashboard shell and aggregated widgets |
| **Clients** | B2B accounts, contacts, pricing tiers |
| **Payments** | Client payments/statements across Clients + Bookings modules |
| **SupplierPayments** | Track payables to suppliers |
| **Invoicing** | Invoice generation with PDF output |
| **Calendar** | Visual booking calendar |
| **PlatformOps** | Health and operational endpoints |
| **WhatsApp** | Send documents via WhatsApp |
| **Email** | Amazon SES integration |
| **Branding** | Agency logo and colors |
| **Onboarding** | Setup wizard for new tenants |

## Mental Model (How UI Works)

```
User Action → Controller returns Swap response → (optional) Events run handlers → One HTTP response → HTMX swaps DOM
```

Controllers should not "know all UI targets". Prefer event-driven, distributed updates.

## Non‑Negotiable Conventions

1. **Server-driven UI**: return HTML (views/partials). Avoid client-side state and DOM mutation.
2. **JavaScript is last resort**: only for things that can't round-trip (focus/scroll, localStorage, 3rd-party widgets).
3. **No magic strings**: prefer generated constants for views/elements/events.
4. **Actions return Swap responses**: use `SwapView()` for views and `SwapResponse()` for multi-target updates.
5. **Keep modules self-contained**: changes should live inside the owning feature under `src/Modules/<Feature>/` when possible.

## Where To Look Next

- [ROADMAP.md](./ROADMAP.md) — what to build next / planned phases.
- [PROJECT_STRUCTURE.md](./PROJECT_STRUCTURE.md) — architecture overview of the `src/` app.
- [swap.htmx.llms.txt](./swap.htmx.llms.txt) — Swap.Htmx "golden path" (controllers, SwapResponse, handlers, SwapState).

## What To Do Next

### If the user says "what should we build next?"

1. Open **[ROADMAP.md](./ROADMAP.md)** (it is an index).
2. Pick a **single** planned phase document in `docs/roadmap/`.
3. Read that doc end-to-end and propose the smallest, testable increment.

### If the user says "implement Phase X"

1. Read the phase doc under `docs/roadmap/` for scope + acceptance criteria.
2. Verify "codebase reality" by searching the repo (don't trust docs blindly).
3. Implement in the owning module under `src/Modules/<Feature>/`.
4. Add/extend tests under `tests/` following the existing style.
5. Update the phase doc + flip status to ✅ when complete.

## Working Style (When You Modify The App)

1. Find the owning module under `src/Modules/<Feature>/` (or shared areas in `src/` if truly cross-cutting).
2. Prefer server-driven HTMX + Swap.Htmx patterns (see [swap.htmx.llms.txt](./swap.htmx.llms.txt)).
3. Keep changes small and consistent with existing patterns.
4. Add/extend tests under `tests/` following the existing style.

## Reality Check Entry Points (When Orienting in Code)

When you need to confirm "how it's wired," start here:

- App bootstrap + module wiring: `src/Program.cs`
- MVC + Swap event config registration patterns: `src/Infrastructure/MvcExtensions.cs`
- Module view discovery conventions: `src/Infrastructure/ModuleViewLocationExpander.cs`
- Middleware/pipeline + migrations: `src/Infrastructure/ApplicationBuilderExtensions.cs`
- Security headers/cookie recovery: `src/Infrastructure/SecurityMiddleware.cs`
