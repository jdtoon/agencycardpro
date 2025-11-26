# AgencyCardPro — Product Roadmap

> **Vision:** Replace Excel spreadsheets with a modern, white-label travel rate management system that enables agencies to digitize contracts, manage pricing, and generate professional quotes in seconds.

> **Target:** Small-to-Medium B2B Travel Agencies managing direct hotel contracts.

---

## Table of Contents
1. [Current State Analysis](#current-state-analysis)
2. [Phase 1: Foundation (Completed)](#phase-1-foundation-completed)
3. [Phase 2: Master Data Expansion](#phase-2-master-data-expansion)
4. [Phase 3: Rate Card Engine](#phase-3-rate-card-engine)
5. [Phase 4: Quote Builder & PDF Engine](#phase-4-quote-builder--pdf-engine)
6. [Phase 5: Currency & Pricing Engine](#phase-5-currency--pricing-engine)
7. [Phase 6: Agency Branding & White-Label](#phase-6-agency-branding--white-label)
8. [Phase 7: User Management & Security](#phase-7-user-management--security)
9. [Phase 8: Production Readiness](#phase-8-production-readiness)
10. [Technical Debt & Architecture Notes](#technical-debt--architecture-notes)

---

## Current State Analysis

### ✅ What Exists
| Component | Status | Notes |
|-----------|--------|-------|
| Project Structure | ✅ Done | ASP.NET Core 9.0, EF Core, SQLite |
| Swap.Htmx Integration | ✅ Done | Event-driven reactive UI |
| Inventory CRUD | ✅ Done | Hotels, Flights, Excursions with DTOs |
| Event System | ✅ Done | `AppEvents` for centralized triggers |
| Quote Controller | ⚠️ Partial | PDF generation scaffolded, needs UI |
| RateCard Controller | ❌ Stub | Returns placeholder text |
| Database Schema | ⚠️ Partial | Missing Currency, Agency, MealPlan entities |

### 🔴 Critical Gaps (vs Business Spec)
1. **No Currency Management** — Exchange rates, markups, rounding rules
2. **No Rate Card UI** — The "Grid" interface is the core product feature
3. **No Custom Room Types** — Currently using raw strings, not master data
4. **No Meal Plans** — Hardcoded, not user-manageable
5. **No Agency Branding** — No settings for logo, colors, disclaimers
6. **No Authentication** — No login, no roles

---

## Phase 1: Foundation (Completed)

### ✅ Infrastructure
- [x] Solution structure (`AgencyCardPro.sln`)
- [x] Entity Framework Core with SQLite
- [x] `Swap.Htmx` for server-driven reactivity
- [x] Custom CSS framework (Tailwind-inspired)
- [x] Docker support (`Dockerfile`, `docker-compose.yml`)

### ✅ Inventory Module
- [x] `InventoryItem` entity (Hotels, Flights, Excursions, etc.)
- [x] HTMX-driven Search, Tabs, Pagination
- [x] Event-driven architecture (`AppEvents.Inventory.*`)
- [x] DTO pattern (`InventoryItemDto`, `InventoryFilterDto`, `InventoryPaginationDto`)
- [x] Create modal with form validation

---

## Phase 2: Master Data Expansion

**Goal:** Complete the foundational master data required before building Rate Cards.

### 2.1 Destinations (Rename from Cities)
- [ ] **Entity:** `Destination` (Id, Name, CoverImageUrl, SortOrder, IsActive)
- [ ] **Relationship:** `InventoryItem.DestinationId` (FK)
- [ ] **UI:** Grid view with cover images (per `demo-app/inventory.html`)
- [ ] **Events:** `AppEvents.Destination.Created`, `.Updated`, `.Deleted`

### 2.2 Suppliers
- [ ] **Entity:** `Supplier` (Id, Name, ContactEmail, Phone, Notes)
- [ ] **Relationship:** `InventoryItem.SupplierId` (FK)
- [ ] **UI:** Table with inline edit
- [ ] **Events:** `AppEvents.Supplier.*`

### 2.3 Room Types (User-Definable)
- [ ] **Entity:** `RoomType` (Id, Name, SortOrder, IsActive)
  - Examples: "Standard Twin", "Deluxe Sea View", "Family Suite"
- [ ] **UI:** Sortable list with drag-and-drop ordering
- [ ] **Note:** Replace hardcoded room type strings in `RoomRate.RoomType`

### 2.4 Meal Plans (User-Definable)
- [ ] **Entity:** `MealPlan` (Id, Code, Name, Description)
  - Examples: RO (Room Only), BB (Bed & Breakfast), HB, FB, AI
- [ ] **UI:** Simple CRUD table
- [ ] **Relationship:** Used in Rate Cards and Quotes

### 2.5 Inventory Enhancement
- [ ] **Add Fields:** `DestinationId`, `SupplierId`, `Rating`, `Address`
- [ ] **UI:** Enhanced form with destination/supplier dropdowns
- [ ] **Image Upload:** Integrate with R2 storage (service exists)

---

## Phase 3: Rate Card Engine

**Goal:** The heart of the product — replace Excel with a dynamic grid interface.

> Reference: `demo-app/rate-card.html`

### 3.1 Rate Card CRUD
- [ ] **Entity Updates:**
  ```
  RateCard
  ├── Id, Name, Status (Draft/Active/Archived)
  ├── InventoryItemId (FK to Hotel)
  ├── ContractCurrency (e.g., "SAR")
  ├── DefaultMealPlanId (FK)
  ├── ValidFrom, ValidTo (contract period)
  └── Seasons[]
        ├── Id, Name (e.g., "High Season")
        ├── StartDate, EndDate
        └── Rates[]
              ├── RoomTypeId (FK)
              ├── WeekdayRate, WeekendRate (or FlatRate)
              └── MealPlanId (override)
  ```
- [ ] **UI — List View:**
  - Table with columns: Name, Hotel, Season Range, Status, Actions
  - Filter by Hotel, Status
  - Quick "Duplicate" action

### 3.2 The Grid Interface (Core Feature)
- [ ] **Interactive Table:**
  - Columns: Room Types (dynamic from master data)
  - Rows: Seasons/Date Ranges
  - Cells: Editable price inputs
- [ ] **HTMX Behavior:**
  - Auto-save on blur (debounced)
  - Cell validation (numeric, positive)
  - Row/Column add/remove
- [ ] **Features:**
  - [ ] "Add Season" button → modal with date picker
  - [ ] "Add Room Type" button → dropdown from master data
  - [ ] Weekend/Weekday toggle per row
  - [ ] Copy row values (fill series)
  - [ ] Keyboard navigation (Tab, Enter)

### 3.3 Season Management
- [ ] **Validation:** Prevent overlapping date ranges
- [ ] **UI:** Visual calendar showing coverage
- [ ] **Presets:** "Copy from last year" helper

### 3.4 Rate Card Events
- [ ] `AppEvents.RateCard.Created`
- [ ] `AppEvents.RateCard.Updated`
- [ ] `AppEvents.RateCard.SeasonAdded`
- [ ] `AppEvents.RateCard.RateChanged`

---

## Phase 4: Quote Builder & PDF Engine

**Goal:** Transform rate data into professional, branded PDF documents.

> Reference: `demo-app/quote-builder.html`

### 4.1 Quote Builder UI
- [ ] **Split-View Layout:**
  - Left Panel: Configuration controls
  - Right Panel: Live PDF preview (iframe or rendered HTML)
- [ ] **Configuration Options:**
  - [ ] Template selection (Grid / List / Compact)
  - [ ] Output Currency (with live conversion preview)
  - [ ] Markup % slider (0-50%)
  - [ ] Toggle: Show Images, Meal Plans, Footer
  - [ ] Client Name, Reference Number inputs
- [ ] **Rate Card Selection:**
  - [ ] Multi-select rate cards to include
  - [ ] Date range filter

### 4.2 Quote Data Model
- [ ] **Enhance `Quote` entity:**
  ```
  Quote
  ├── Id, ClientName, ClientEmail, ReferenceNumber
  ├── OutputCurrency, MarkupPercentage
  ├── TemplateType (Grid/List/Compact)
  ├── ShowImages, ShowMealPlan, ShowFooter
  ├── CreatedAt, CreatedByUserId
  └── SelectedRateCardIds[] (junction table)
  ```

### 4.3 PDF Templates (Razor Views)
- [ ] **Grid Template:** `_QuotePdfGrid.cshtml`
  - Seasons as rows, Room Types as columns
  - Best for long contracts
- [ ] **List Template:** `_QuotePdfList.cshtml`
  - Room types as sections, dates listed
  - Best for short quotes
- [ ] **Compact Template:** `_QuotePdfCompact.cshtml`
  - Minimal, single-page summary

### 4.4 PDF Generation
- [ ] **Service:** Enhance `BrowserService.GeneratePdfAsync`
- [ ] **Branding:** Inject Agency logo/colors into templates
- [ ] **Watermark:** "TRIAL VERSION" if unlicensed (future)

### 4.5 Quote Events
- [ ] `AppEvents.Quote.Created`
- [ ] `AppEvents.Quote.Downloaded`

---

## Phase 5: Currency & Pricing Engine

**Goal:** Automate multi-currency conversion with configurable markups.

> Reference: `demo-app/currencies.html`

### 5.1 Currency Management
- [ ] **Entity:** `Currency`
  ```
  Currency
  ├── Id, Code (USD, EUR, SAR), Name
  ├── ExchangeRateToBase (decimal)
  ├── DefaultMarkup (percentage)
  ├── RoundingRule (None, Up1, Up5, Up10, Up100)
  └── IsBaseCurrency (bool)
  ```
- [ ] **UI:** Table with inline edit for exchange rates
- [ ] **Note:** Support daily rate updates (manual or API future)

### 5.2 Pricing Logic
- [ ] **Formula:**
  ```
  SellingPrice = (CostPrice / ExchangeRateToBase) × OutputCurrencyRate × (1 + Markup%)
  ```
- [ ] **Rounding:** Apply per-currency rules
- [ ] **Service:** `PricingService.ConvertAndMarkup(decimal cost, string fromCurrency, string toCurrency, decimal markupPercent)`

### 5.3 Base Currency Setting
- [ ] **Agency Setting:** Define base/contract currency
- [ ] **Display:** All exchange rates relative to base

---

## Phase 6: Agency Branding & White-Label

**Goal:** Make the application appear fully owned by the client agency.

> Reference: Business Spec §4.A

### 6.1 Agency Profile Entity
- [ ] **Entity:** `AgencySettings` (singleton)
  ```
  AgencySettings
  ├── AgencyName
  ├── LogoUrl (upload to R2)
  ├── Address, Phone, Email, Website
  ├── PrimaryColor (hex)
  ├── SecondaryColor (hex)
  ├── PdfFooterText (disclaimer)
  ├── PdfHeaderTemplate (optional HTML)
  └── BaseCurrencyCode
  ```

### 6.2 Settings UI
- [ ] **Page:** `/Settings/Agency`
- [ ] **Sections:**
  - Company Info (Name, Address, Contact)
  - Branding (Logo upload, Color pickers)
  - PDF Defaults (Footer text, Header template)
  - System (Base Currency)

### 6.3 Dynamic Theming
- [ ] **CSS Variables:** Inject `--primary` from `AgencySettings.PrimaryColor`
- [ ] **Layout:** Display Agency Name/Logo in sidebar header
- [ ] **Login Page:** White-label (no "AgencyCardPro" branding)

### 6.4 PDF Branding
- [ ] **Header:** Agency logo + name
- [ ] **Footer:** Custom disclaimer text
- [ ] **Colors:** Use agency primary color for accents

---

## Phase 7: User Management & Security

**Goal:** Secure the application with role-based access control.

> Reference: Business Spec §5

### 7.1 Authentication
- [ ] **ASP.NET Core Identity** setup
- [ ] **Pages:** Login, Logout, Forgot Password
- [ ] **Remember Me:** Persistent sessions

### 7.2 User Entity
- [ ] **Entity:** `ApplicationUser` (extends IdentityUser)
  ```
  ApplicationUser
  ├── FullName
  ├── Role (Admin / Agent)
  ├── IsActive
  └── CreatedAt
  ```

### 7.3 Authorization Policies
- [ ] **Admin:**
  - Full access to Settings, Master Data, Users
  - Can delete Rate Cards
- [ ] **Agent:**
  - Inventory: Read-only
  - Rate Cards: Create, Edit (own)
  - Quotes: Full access
  - Settings: No access

### 7.4 UI Adjustments
- [ ] **Sidebar:** Show user avatar + name
- [ ] **Conditional Rendering:** Hide admin-only features for Agents
- [ ] **Audit Trail:** `CreatedByUserId`, `ModifiedByUserId` on entities

---

## Phase 8: Production Readiness

**Goal:** Polish, optimize, and prepare for deployment.

### 8.1 Performance
- [ ] **Caching:** Exchange rates, Agency Settings
- [ ] **Database:** Add indexes on frequently queried columns
- [ ] **Assets:** Minify CSS/JS, enable compression

### 8.2 UX Polish
- [ ] **Keyboard Navigation:** Tab through rate grid cells
- [ ] **Loading States:** Skeleton screens during HTMX fetches
- [ ] **Error Handling:** Friendly error pages, validation messages
- [ ] **Responsive:** Tablet support (mobile is low priority for B2B)

### 8.3 Testing
- [ ] **Unit Tests:** Pricing logic, currency conversion
- [ ] **Integration Tests:** PDF generation, rate card CRUD
- [ ] **E2E Tests:** Critical user flows

### 8.4 Deployment
- [ ] **Docker:** Optimize image size
- [ ] **Health Checks:** `/health` endpoint
- [ ] **Backup:** R2 database backup service (exists, wire up)
- [ ] **Documentation:** Admin guide, deployment guide

### 8.5 Licensing (Future)
- [ ] **License Key Check:** On startup
- [ ] **Enforcement:** PDF watermark if unlicensed
- [ ] **Validation:** Offline key or server check

---

## Technical Debt & Architecture Notes

### Current Issues to Address
1. **Inventory Tabs Bug:** Active state not highlighting correctly
2. **Duplicate Pagination:** OOB swap nesting issue
3. **InventoryType Enum in Views:** Should reference via DTO, not entity

### Architecture Decisions
| Decision | Rationale |
|----------|-----------|
| **DTOs for Views** | Decouple views from EF entities, enable projection |
| **Event-Driven UI** | `AppEvents` + `hx-trigger` for loose coupling |
| **SQLite** | Single-tenant, easy backup, no server dependency |
| **Swap.Htmx** | Server-side rendering with SPA-like reactivity |

### Naming Conventions
- **Events:** `AppEvents.{Domain}.{Entity}.{Action}` (e.g., `Inventory.Item.Created`)
- **DTOs:** `{Entity}Dto`, `{Entity}FilterDto`, `{Entity}PaginationDto`
- **Partials:** `_{ComponentName}.cshtml`

### File Organization
```
src/
├── Controllers/          # MVC Controllers (thin, delegate to services)
├── Data/
│   ├── Entities/         # EF Core entities
│   └── AppDbContext.cs
├── Events/               # AppEvents + ISwapEventConfiguration
├── Models/               # Form/Binding models
├── Services/             # Business logic
├── Settings/             # Configuration POCOs
├── ViewDtos/             # DTOs for Razor views
└── Views/
    ├── {Controller}/
    │   ├── Index.cshtml
    │   └── _{Partial}.cshtml
    └── Shared/
```

---

## Appendix: Demo App Reference

The `demo-app/` folder contains static HTML prototypes that define the target UX:

| File | Purpose | Implementation Status |
|------|---------|----------------------|
| `index.html` | Dashboard with stats & recent rate cards | ❌ Not started |
| `inventory.html` | Destinations, Hotels, Suppliers tabs | ⚠️ Partial (no Destinations/Suppliers) |
| `rate-card.html` | Interactive rate grid | ❌ Not started |
| `quote-builder.html` | Split-view PDF configurator | ❌ Not started |
| `currencies.html` | Exchange rate management | ❌ Not started |

---

## Success Metrics (from Business Spec)

1. **Onboarding Time:** New agency sets up branding and generates first PDF within **15 minutes**.
2. **Template Flexibility:** PDF engine satisfies **90%** of standard agency layouts without code changes.
3. **Rate Entry Speed:** Enter a 12-month, 4-room-type contract in **under 5 minutes**.

---

*Last Updated: November 26, 2025*
