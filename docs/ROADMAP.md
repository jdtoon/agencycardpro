# AgencyCardPro — Roadmap (Index)

This file is intentionally **short**. Detailed phase planning lives in `docs/roadmap/`.

- Start here for global context: [MASTER.md](./MASTER.md)
- Product definition: [PRODUCT.md](./PRODUCT.md)
- Planning docs index: [roadmap/README.md](./roadmap/README.md)
- Implementation patterns (actual codebase): [implementation/README.md](./implementation/README.md)
- UX patterns (actual UI): [design/README.md](./design/README.md)

---

## Current State (Reality Check — Jan 2026)

Implemented modules/features visible in the codebase:

- ✅ Inventory, Rate Cards, Quotes, PDF generation, Email integration
- ✅ Clients (basic CRUD)
- ✅ Clients B2B model (company accounts, credit terms, status)
- ✅ Clients Multiple Contacts (CRUD, primary enforcement, communication preferences)
- ✅ Clients Pricing Tiers (default markup rates per client type)
- ✅ Client Payments (deposit, part payment, balance, refunds with void tracking)
- ✅ Client Statements & Aging (transaction ledger, 30/60/90 day aging buckets, CSV export)
- ✅ Onboarding wizard (hardened with progress tracking, completion screen)
- ✅ Bookings: quote→booking conversion, supplier status workflow, booking request emails, vouchers
- ✅ UX Excellence: empty states with CTAs, contextual help callouts

Primary gaps (not implemented yet):

- ⬜ Supplier payment tracking (ledger + reconciliation)
- ⬜ Invoicing
- ⬜ Calendar view
- ⬜ Group handling + rooming lists
- ⬜ WhatsApp integration

---

## Phases (Links + Status)

| Phase | Status | Docs |
|------:|:------:|------|
| 0 — UX Excellence | ✅ | [roadmap/00-ux-excellence.md](./roadmap/00-ux-excellence.md) |
| 1 — Bookings (core) | ✅ | [1A](./roadmap/01-bookings/01a-quote-to-booking.md), [1B](./roadmap/01-bookings/01b-booking-ui.md), [1C](./roadmap/01-bookings/01c-supplier-confirmation.md), [1D](./roadmap/01-bookings/01d-supplier-request-email.md), [1E](./roadmap/01-bookings/01e-vouchers.md) |
| 2 — Clients (B2B) | ✅ | [2A✅](./roadmap/02-clients/02a-client-crud-basics.md), [2B✅](./roadmap/02-clients/02b-b2b-client-model.md), [2C✅](./roadmap/02-clients/02c-client-contacts.md), [2D✅](./roadmap/02-clients/02d-pricing-tiers.md) |
| 3 — Payments | ✅ | [3A✅](./roadmap/03-payments/03a-client-payments.md), [3B✅](./roadmap/03-payments/03b-statements-aging.md) |
| 4 — Groups | ⬜ | [roadmap/04-groups.md](./roadmap/04-groups.md) |
| 5 — Rooming Lists | ⬜ | [roadmap/05-rooming-lists.md](./roadmap/05-rooming-lists.md) |
| 6 — Supplier Payments | ⬜ | [roadmap/06-supplier-payments.md](./roadmap/06-supplier-payments.md) |
| 7 — Calendar | ⬜ | [roadmap/07-calendar.md](./roadmap/07-calendar.md) |
| 8 — Invoicing | ⬜ | [roadmap/08-invoicing.md](./roadmap/08-invoicing.md) |
| 9 — WhatsApp | ⬜ | [roadmap/09-whatsapp.md](./roadmap/09-whatsapp.md) |

---

## How To Update This Roadmap

1. Update the relevant doc under `docs/roadmap/` first (scope + acceptance criteria).
2. When implemented and tested, flip the phase/subphase status to ✅ and note any follow-up gaps.

*Last updated: Jan 2026*
