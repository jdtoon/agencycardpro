# AgencyCardPro — SaaS Launch Packet (Per-Client Deployments)

This packet is designed for selling and operating AgencyCardPro as a **single-tenant SaaS** (one deployment per customer).

---

## 1) Positioning (What You Sell)

### Ideal Customer Profile (ICP)
- DMCs / ground handlers, 2–15 staff
- Own contracted supplier rates
- Quote frequently (FIT), multi-currency
- Currently run rate management and quoting in Excel

### Core promise
- One source of truth for rates + rapid quote generation + consistent branded PDFs

### Demo flow (15 minutes)
1. Show rate card seasons + room types
2. Build quote in builder with travel dates
3. Preview + download PDF (template switch)
4. Send quote via email (show history)
5. Show audit trail + user permissions

---

## 2) Packaging (How You Charge)

### Recommended tiers
- Starter: quoting + PDFs + email, limited users
- Pro: workflows (bookings/supplier confirmations) once delivered
- Enterprise: white-label + custom templates + API

### What to enforce technically
- User count
- Feature availability (Bookings module, templates, email history, backups)

The app already supports feature flags; wire them to tiering as you scale.

---

## 3) Operating Model (Per Client)

### What you standardize
- a repeatable deploy template
- backups + retention
- upgrade process
- incident response

See:
- [DEPLOYMENT.md](DEPLOYMENT.md)
- [DISASTER_RECOVERY.md](DISASTER_RECOVERY.md)

---

## 4) Onboarding Checklist (Per Client)

- Branding: logo/colors/contact
- Currencies: set base + exchange strategy
- Destinations, room types, meal plans, rate categories
- Import first supplier + rate card
- Create and send first quote
- Add users + set permissions

---

## 5) Support & SLA (Suggested)

### Support channels
- email ticketing (recommended)

### Suggested SLAs
- P1 outage: response within 2 hours
- P2 degraded: response within 1 business day
- P3 how-to: response within 2 business days

### Minimum observability to run this cleanly
- daily health check
- backup verification
- error logs review

---

## 6) 30/60/90-Day Plan

### First 30 days: make it repeatable
- finalize deploy template + env vars
- write the upgrade + rollback playbook
- tighten production security defaults (proxy headers + secure cookies)
- update docs so marketing claims match implementation

### 60 days: productize onboarding + pricing
- onboarding wizard (as per roadmap)
- enforce tiering (feature flags + user limits)
- add basic tenant admin dashboard (support tools)

### 90 days: reduce support load
- automated provisioning scripts
- monitoring/alerts
- incident postmortem process
- finish Phase 1 bookings workflow (big retention lever)
