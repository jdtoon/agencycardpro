# AgencyCardPro — Product Definition

> **The offline inventory management system for DMCs and ground handlers.**

---

## What Is This?

AgencyCardPro is a **B2B rate management and booking system** built specifically for **Destination Management Companies (DMCs)** and ground handlers who:

- Contract rates directly with hotels, lodges, activity providers, and transport companies
- Sell these services to **tour operators, travel agents, and OTAs** (not end consumers)
- Currently manage rates in **Excel spreadsheets** and struggle with version control, errors, and inefficiency
- Need to track bookings, supplier confirmations, client payments, and supplier payments

**We replace the spreadsheet chaos with a professional, purpose-built system.**

---

## Who Is This For?

### Primary Target: Small-Medium DMCs

| Characteristic | Description |
|----------------|-------------|
| **Size** | 2-15 staff |
| **Location** | Primarily Africa, Middle East, emerging destinations |
| **Business Model** | B2B — sell to tour operators, not consumers |
| **Current Tools** | Excel, Word, maybe Wetu for itineraries |
| **Pain Points** | Rate management chaos, no booking visibility, supplier reconciliation nightmare |
| **Tech Savviness** | Comfortable with web apps, not developers |

### Secondary Target: Ground Handlers & Inbound Operators

Anyone who:
- Contracts directly with suppliers (owns the rates)
- Sells packaged services to other travel businesses
- Operates primarily offline (not connected to GDS/live booking engines)

### NOT For:

- Retail travel agents (they buy from DMCs, they don't own inventory)
- Online travel agencies with live booking APIs
- Large enterprise DMCs with complex ERP needs
- Tour operators who don't manage ground services

---

## The DMC Problem We Solve

### Current State (Excel Hell)

```
┌─────────────────────────────────────────────────────────────────────┐
│  THE DMC'S DAILY REALITY                                            │
├─────────────────────────────────────────────────────────────────────┤
│                                                                     │
│  📁 "Rates 2025 - FINAL v3 (John's edits) - USE THIS ONE.xlsx"     │
│                                                                     │
│  😫 "Which version has the updated Kruger rates?"                   │
│  😫 "I sent a quote with last year's prices by mistake"             │
│  😫 "How much do we owe Sabi Sands this month?"                     │
│  😫 "Did anyone confirm the Thompsons' safari transfer?"            │
│  😫 "The operator wants the quote in USD, I quoted ZAR"             │
│  😫 "Where's the rooming list for the German group?"                │
│                                                                     │
│  Average time to create one quote: 45-90 minutes                    │
│  Error rate: High (wrong dates, wrong rates, wrong currency)        │
│  Supplier reconciliation: Manual, monthly panic                     │
│                                                                     │
└─────────────────────────────────────────────────────────────────────┘
```

### With AgencyCardPro

```
┌─────────────────────────────────────────────────────────────────────┐
│  THE DMC'S NEW REALITY                                              │
├─────────────────────────────────────────────────────────────────────┤
│                                                                     │
│  ✅ One source of truth for all contracted rates                    │
│  ✅ Quotes generated in 5-10 minutes with correct seasonal rates    │
│  ✅ Multi-currency with live conversion                             │
│  ✅ Quote → Booking → Supplier Confirmation workflow                │
│  ✅ Know what you owe every supplier at any moment                  │
│  ✅ Know what every client owes you (with credit terms)             │
│  ✅ Calendar view of all bookings                                   │
│  ✅ Group quotations with pax-based pricing                         │
│  ✅ Professional PDFs that match your brand                         │
│                                                                     │
│  Average time to create one quote: 5-10 minutes                     │
│  Error rate: Near zero (system validates dates/rates)               │
│  Supplier reconciliation: Real-time visibility                      │
│                                                                     │
└─────────────────────────────────────────────────────────────────────┘
```

---

## Core Value Propositions

### 1. **Rate Card Mastery**
Structured rate management with:
- Seasonal pricing (Green/High/Peak/Festive)
- Room types, meal plans, validity dates
- Single-supplement, child rates
- Per-supplier rate cards
- Version history and audit trail

### 2. **Quote-to-Booking Workflow**
Complete operational flow:
- Build quotes from rate cards (FIT or Group)
- Convert accepted quotes to bookings
- Track supplier confirmations per service
- Generate vouchers
- Invoice clients with proper credit terms

### 3. **B2B Client Management**
Built for business clients:
- Company accounts (tour operators, agents)
- Multiple contacts per company
- Credit terms (30/60/90 days)
- Volume-based pricing tiers
- Statement generation

### 4. **Supplier Operations**
End-to-end supplier management:
- Contracted supplier database
- Booking request → Confirmation workflow
- Supplier payment tracking
- Reconciliation reports
- What you owe, when it's due

### 5. **Group Handling**
Groups are DMC bread-and-butter:
- Pax-based pricing tiers
- Rooming list management
- Group booking workflows
- Series/recurring bookings
- FOC (Free of Charge) calculations

### 6. **Multi-Currency Native**
International by default:
- Quote in any currency
- Cost in supplier currency, sell in client currency
- Live exchange rates (Frankfurter API)
- Per-currency rounding rules

---

## The Business Model

### Pricing Tiers

```
┌─────────────────────────────────────────────────────────────────────┐
│  STARTER                 $49/month (or ~R899/month)                 │
│  ───────────────────────────────────────────────────────────────    │
│  • 3 users                                                          │
│  • Rate cards + Quotes + PDF generation                             │
│  • Client database (B2B accounts)                                   │
│  • Email quotes (unlimited)                                         │
│  • Basic dashboard                                                  │
│  • Ideal for: Solo operators, small DMCs                            │
└─────────────────────────────────────────────────────────────────────┘

┌─────────────────────────────────────────────────────────────────────┐
│  PROFESSIONAL            $99/month (or ~R1,799/month)  ⭐ POPULAR   │
│  ───────────────────────────────────────────────────────────────    │
│  Everything in Starter PLUS:                                        │
│  • 10 users                                                         │
│  • Bookings + Supplier confirmation workflow                        │
│  • Payment tracking (client & supplier)                             │
│  • Calendar view                                                    │
│  • Invoicing + Statements                                           │
│  • Group quotations                                                 │
│  • Credit terms management                                          │
│  • Ideal for: Growing DMCs, 3-10 staff                              │
└─────────────────────────────────────────────────────────────────────┘

┌─────────────────────────────────────────────────────────────────────┐
│  ENTERPRISE              $199/month (or ~R3,599/month)              │
│  ───────────────────────────────────────────────────────────────    │
│  Everything in Professional PLUS:                                   │
│  • Unlimited users                                                  │
│  • Series/block bookings                                            │
│  • Rooming list management                                          │
│  • Custom PDF templates                                             │
│  • API access                                                       │
│  • Priority support                                                 │
│  • Ideal for: Established DMCs, 10+ staff                           │
└─────────────────────────────────────────────────────────────────────┘
```

### Revenue Model

- **SaaS subscriptions** — primary revenue
- **Implementation/onboarding fees** — optional for hands-on setup
- **White-label licensing** — sell the platform to larger operators
- **One-time sale option** — for buyers who want to own outright

### Target Markets (Initial)

1. **South Africa** — home market, known network
2. **UAE/Dubai** — validated interest, English-speaking, high volume
3. **East Africa** (Kenya, Tanzania) — growing DMC market
4. **Southeast Asia** — price-sensitive but volume opportunity

---

## Key Workflows

### 1. Rate Card Setup

```
Supplier → Contract Rates → Rate Card → Seasons → Room Types → Pricing
                                ↓
                        Available for quoting
```

### 2. Quote Building (FIT)

```
Client Request → Select Rate Cards → Pick Services → Set Dates
       ↓
Add Markup → Preview PDF → Send to Client → Track Opens
       ↓
Client Accepts → Convert to Booking
```

### 3. Quote Building (Group)

```
Group Request (20 pax) → Select Rate Cards → Apply Group Rates
       ↓
Upload Rooming List → Allocate Rooms → Calculate FOC
       ↓
Generate Quote → Negotiate → Confirm → Track Deposits
```

### 4. Booking Operations

```
Booking Created → For Each Service:
       ↓
Request to Supplier → Await Confirmation → Confirmed/Waitlisted
       ↓
Generate Voucher → Send to Supplier → Service Delivered
       ↓
Mark Completed → Reconcile Payment
```

### 5. Financial Tracking

```
                    CLIENT SIDE
┌─────────────────────────────────────────────────┐
│  Invoice Sent → Payment Due → Payment Received  │
│       ↓              ↓              ↓           │
│   Outstanding    Overdue      Reconciled        │
└─────────────────────────────────────────────────┘

                   SUPPLIER SIDE
┌─────────────────────────────────────────────────┐
│  Services Used → Costs Accrued → Payment Made   │
│       ↓              ↓              ↓           │
│   Amount Owed    Payment Due    Reconciled      │
└─────────────────────────────────────────────────┘
```

---

## Competitive Landscape

### Direct Competitors

| System | Target | Weakness for Small DMCs |
|--------|--------|-------------------------|
| **Tourplan** | Large DMCs | Expensive, complex, legacy |
| **TravelOperations** | Mid-size | Overkill for small teams |
| **Lemax** | Tour operators | Not DMC-focused |
| **Wetu** | Itineraries | No rate management, no bookings |

### Our Positioning

**"Tourplan functionality at 1/10th the price, designed for small DMCs."**

We don't compete with enterprise systems. We compete with **Excel spreadsheets** — and we win that battle easily.

---

## What We're NOT Building

| Feature | Reason |
|---------|--------|
| **GDS/Live availability** | DMCs work offline; adds massive complexity |
| **End-consumer booking portal** | We're B2B; consumers book via operators |
| **Full accounting system** | Integrate with Xero/Sage if needed |
| **Itinerary design (Wetu-style)** | Different product; let Wetu do that |
| **Native mobile app** | PWA is sufficient; web-first |
| **Complex allotment management** | Most small DMCs don't need it |
| **Airline ticketing** | Different business entirely |

---

## Technical Philosophy

### Stack Choice: Simplicity Over Hype

| Choice | Why |
|--------|-----|
| **ASP.NET Core** | Battle-tested, performant, one developer can maintain |
| **HTMX + Swap.Htmx** | Server-rendered, no frontend complexity |
| **SQLite → PostgreSQL** | Start simple, scale when needed |
| **Single deployable** | No microservices nonsense for this scale |

### Multi-Tenancy

- Single database, tenant isolation via `TenantId` column
- Subdomain-based tenant identification: `acme.agencycardpro.com`
- Data never crosses tenant boundaries

### Deployment

- Docker container, deploy anywhere
- Target: Azure Container Apps or Railway for simplicity
- Each region can have its own deployment if latency matters

---

## Success Metrics

### Product Metrics

| Metric | Target |
|--------|--------|
| Quote creation time | <10 minutes (vs 45-90 in Excel) |
| Booking conversion rate | Trackable (currently unknown for most DMCs) |
| Supplier confirmation time | <24 hours tracked average |
| User satisfaction (NPS) | >50 |

### Business Metrics

| Metric | Year 1 Target |
|--------|---------------|
| Paying customers | 50 DMCs |
| Monthly Recurring Revenue | $5,000+ |
| Churn rate | <5% monthly |
| Trial → Paid conversion | >20% |

---

## Roadmap Summary

See [ROADMAP.md](./ROADMAP.md) for detailed phases.

**High-level timeline:**

1. **Phase 0**: UX Excellence — Onboarding, tours, polish (2-3 weeks)
2. **Phase 1**: Bookings Module — Quote → Booking flow (4-6 weeks)
3. **Phase 2**: B2B Client Management — Company accounts, credit terms (2-3 weeks)
4. **Phase 3**: Payment Tracking — Client and supplier payments (2-3 weeks)
5. **Phase 4**: Group Handling — Pax pricing, rooming lists (3-4 weeks)
6. **Phase 5**: Supplier Operations — Confirmation workflow, vouchers (2-3 weeks)
7. **Phase 6**: Calendar + Scheduling (2 weeks)
8. **Phase 7**: Invoicing + Statements (3 weeks)
9. **Phase 8**: WhatsApp Integration (2 weeks)

**Target: Fully operational DMC system by Q2 2025.**

---

## The Vision

**In 3 years:**

- 500+ DMCs using AgencyCardPro globally
- Standard tool for small-medium DMCs in Africa & Middle East
- Reputation as "the Tourplan killer for small DMCs"
- Potential acquisition target for larger travel tech players

**The opportunity:**

Thousands of DMCs worldwide run on Excel. Most can't afford or don't need Tourplan. We fill that gap with a modern, affordable, focused solution.

---

*Document Version: 1.0*  
*Last Updated: December 2024*
