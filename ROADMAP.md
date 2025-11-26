# AgencyCardPro — Product Roadmap

> **Vision:** Replace Excel spreadsheets with a modern, white-label travel rate management system that enables agencies to digitize contracts, manage pricing, and generate professional quotes in seconds.

> **Target:** Small-to-Medium B2B Travel Agencies managing direct hotel contracts.

---

## ⚡ Development Philosophy: The Swap.Htmx Way

**All development in AgencyCardPro MUST follow these principles:**

1. **Partials Only** — Never return full page renders for user interactions. Use `SwapView()` and `SwapResponse()`.
2. **Events for Coordination** — Components communicate via `HX-Trigger` events, not direct coupling.
3. **State in HTML** — Page state lives in hidden fields + `hx-include`, not JavaScript variables.
4. **Optimistic UI** — Show immediate feedback; let the server confirm.
5. **No Full Page Reloads** — Unless absolutely necessary (e.g., logout, major navigation).

> 📄 **See Also:** [Swap.Htmx Feedback Document](docs/SWAP_HTMX_FEEDBACK.md) — Patterns discovered, improvements suggested, and anti-patterns to avoid.

---

## 🎯 The Core Problem

Travel agencies managing hotel contracts face a daily nightmare:
1. **Data Chaos:** Rates spread across dozens of Excel files, each with different formats
2. **Error-Prone:** Manual copy-paste leads to pricing mistakes that cost money or reputation  
3. **Time Waste:** Hours spent reformatting the same data for different clients
4. **Unprofessional Output:** Inconsistent, ugly PDF quotes that don't reflect brand quality
5. **Currency Math:** Manual conversion with calculators, rounding errors

**AgencyCardPro solves this with three core features:**
- **Rate Card Engine** — Structured grid for entering contract rates (replaces Excel)
- **Quote Builder** — Visual PDF generator with live preview (replaces manual formatting)
- **Currency Engine** — Automatic conversion with markup rules (replaces calculators)

---

## Table of Contents
1. [Development Philosophy: The Swap.Htmx Way](#-development-philosophy-the-swaphtmx-way)
2. [Current State Analysis](#current-state-analysis)
3. [Product Architecture Overview](#product-architecture-overview)
4. [Phase 1: Foundation & Inventory (Completed)](#phase-1-foundation--inventory-completed)
5. [Phase 2: Master Data Expansion (Completed)](#phase-2-master-data-expansion-completed)
6. [Phase 3: Rate Card Engine (Completed)](#phase-3-rate-card-engine-completed)
7. [Phase 4: Quote Builder & PDF Engine](#phase-4-quote-builder--pdf-engine)
8. [Phase 5: Currency & Pricing Engine](#phase-5-currency--pricing-engine)
9. [Phase 6: Agency Branding & White-Label](#phase-6-agency-branding--white-label)
10. [Phase 7: User Management & Security](#phase-7-user-management--security)
11. [Phase 8: Production Readiness](#phase-8-production-readiness)
12. [Technical Debt & Architecture Notes](#technical-debt--architecture-notes)
13. [Entity Relationship Diagram](#entity-relationship-diagram)

> 📄 **Related Documents:**
> - [Quote Builder Specification](docs/QUOTE_BUILDER.md) — Detailed design for the PDF generation system
> - [Swap.Htmx Feedback](docs/SWAP_HTMX_FEEDBACK.md) — Library improvements based on AgencyCardPro learnings

---

## Current State Analysis

### ✅ What Exists
| Component | Status | Notes |
|-----------|--------|-------|
| Project Structure | ✅ Done | ASP.NET Core 9.0, EF Core, SQLite |
| Swap.Htmx Integration | ✅ Done | Event-driven reactive UI |
| Inventory CRUD | ✅ Done | Hotels, Flights, Excursions with DTOs |
| Event System | ✅ Done | `AppEvents` for centralized triggers |
| Master Data | ✅ Done | Destinations, Suppliers, Room Types, Meal Plans, Currencies |
| Settings UI | ✅ Done | Full CRUD for all master data entities |
| Rate Card UI | ✅ Done | Full CRUD with interactive grid editor |
| Quote Entity | ⚠️ Partial | Basic model, PDF scaffolded, no UI polish |
| PDF Generation | ⚠️ Partial | Puppeteer service works, template is basic |

### 🟡 Remaining Gaps
| Gap | Impact | Priority |
|-----|--------|----------|
| No Quote Builder UI | Cannot generate branded PDFs | 🔴 Critical |
| No Agency Branding | Cannot white-label | 🟡 Medium |
| No Authentication | Insecure | 🟠 Required for production |

### 📊 Feature Completion Matrix

```
┌────────────────────────┬─────────┬────────────┬─────────────┐
│ Module                 │ Backend │ Frontend   │ Integration │
├────────────────────────┼─────────┼────────────┼─────────────┤
│ Inventory - Core       │ ✅ 100% │ ✅ 100%    │ ✅ Working  │
│ Master Data (Settings) │ ✅ 100% │ ✅ 100%    │ ✅ Working  │
│ Rate Cards             │ ✅ 100% │ ✅ 100%    │ ✅ Working  │
│ Quote Builder          │ ⚠️ 40%  │ ⚠️ 20%     │ ⚠️ Basic    │
│ Currency Conversion    │ ⚠️ 60%  │ ❌ 0%      │ ❌ None     │
│ Agency Settings        │ ❌ 0%   │ ❌ 0%      │ ❌ None     │
│ User Management        │ ❌ 0%   │ ❌ 0%      │ ❌ None     │
└────────────────────────┴─────────┴────────────┴─────────────┘
```

---

## Product Architecture Overview

### The Three Pillars

```
┌─────────────────────────────────────────────────────────────────┐
│                     USER WORKFLOW                                │
├─────────────────────────────────────────────────────────────────┤
│                                                                  │
│   ┌──────────────┐    ┌──────────────┐    ┌──────────────┐     │
│   │  INVENTORY   │───▶│  RATE CARDS  │───▶│QUOTE BUILDER │     │
│   │  (Setup)     │    │   (Input)    │    │  (Output)    │     │
│   └──────────────┘    └──────────────┘    └──────────────┘     │
│         │                    │                    │             │
│   Hotels, Rooms,       Contract Rates       Branded PDF        │
│   Suppliers           by Season/Room      with Pricing         │
│                              ✅                                  │
│        ✅                                                        │
└─────────────────────────────────────────────────────────────────┘
                              │
                    ┌─────────┴─────────┐
                    │  CURRENCY ENGINE  │
                    │  (Conversion +    │
                    │   Markup Rules)   │
                    │       ⚠️          │
                    └───────────────────┘
```

### Data Flow: Contract → Quote

```
1. SETUP (One-time) ✅ COMPLETE
   ├── Create Destination (e.g., "Makkah")
   ├── Create Supplier (e.g., "Marriott Corp")
   ├── Create Hotel (links to Destination + Supplier)
   └── Define Room Types + Meal Plans

2. CONTRACT ENTRY (Per Deal) ✅ COMPLETE
   ├── Create Rate Card → Link to Hotel
   ├── Define Seasons (date ranges)
   └── Enter Rates per Room Type per Season
       (This is the "Rate Grid" - the core feature)

3. QUOTE GENERATION (Per Client) ⏳ IN PROGRESS
   ├── Select Rate Card(s) to include
   ├── Configure: Currency, Markup, Template
   ├── Preview live in browser
   └── Download branded PDF
```

### Why Quote Builder is Critical

The Quote Builder is where **value is delivered to the user**:

| Feature | Without Quote Builder | With Quote Builder |
|---------|----------------------|-------------------|
| Output Format | Raw data in database | Professional PDF |
| Branding | None | Agency logo, colors, footer |
| Pricing | Net cost only | Converted + marked up selling price |
| Client Experience | Copy-paste to Word | One-click download |
| Time | 30+ minutes | 30 seconds |

> 📄 **Full specification:** [docs/QUOTE_BUILDER.md](docs/QUOTE_BUILDER.md)

---

## Phase 1: Foundation (Completed)

### ✅ Infrastructure
- [x] Solution structure (`AgencyCardPro.sln`)
- [x] Entity Framework Core with SQLite
- [x] `Swap.Htmx` for server-driven reactivity
- [x] Custom CSS framework (emerald theme with CSS variables)
- [x] Docker support (`Dockerfile`, `docker-compose.yml`)

### ✅ Inventory Module — Core
- [x] `InventoryItem` entity (Hotels, Flights, Excursions, etc.)
- [x] HTMX-driven Search, Tabs, Pagination
- [x] Event-driven architecture (`AppEvents.Inventory.*`)
- [x] DTO pattern (`InventoryItemDto`, `InventoryFilterDto`, `InventoryPaginationDto`)
- [x] Create modal with form validation
- [x] **Swap.Htmx State Management Pattern** — Hidden fields as single source of truth
- [x] **Coordinated Component Updates** — Tabs, Search, Pagination, Grid all sync via `State.Changed` event
- [x] **Edit Modal** — Click item card to open edit form pre-populated with current values
- [x] **Delete Confirmation** — Modal with "Are you sure?" before deletion
- [x] **Success Toasts** — Toast notifications for all CRUD operations
- [x] **Master Data Integration** — Destination and Supplier dropdowns in forms

### 🔧 Inventory Module — Future Enhancements

These items would improve the Inventory module but are not blocking:

| Priority | Task | Effort | Impact |
|----------|------|--------|--------|
| 1️⃣ | Image Upload | 🟡 Med | 🟡 Med — R2 service exists, just wire it up |
| 2️⃣ | Sort By Dropdown | 🟡 Med | 🟡 Med — Users can organize data |
| 3️⃣ | URL State & Deep Linking | 🟡 Med | 🟢 Low — Shareable URLs |
| 4️⃣ | Bulk Operations | 🔴 High | 🟢 Low — Nice to have |

---

## Phase 2: Master Data Expansion (Completed)

**Goal:** Complete the foundational master data required before building Rate Cards.

### ✅ 2.1 Destinations
- [x] **Entity:** `Destination` (Id, Name, Country, CountryCode, FlagUrl, CoverImageUrl, IsActive)
- [x] **API Integration:** REST Countries API for country data and flag URLs
- [x] **Relationship:** `InventoryItem.DestinationId` (FK)
- [x] **UI:** Full CRUD in Settings page with flag display
- [x] **Events:** `AppEvents.Settings.Destination.*`

### ✅ 2.2 Suppliers
- [x] **Entity:** `Supplier` (Id, Name, ContactEmail, Phone, Notes)
- [x] **Relationship:** `InventoryItem.SupplierId` (FK)
- [x] **UI:** Full CRUD in Settings page
- [x] **Events:** `AppEvents.Settings.Supplier.*`

### ✅ 2.3 Room Types (User-Definable)
- [x] **Entity:** `RoomType` (Id, Code, Name, Description, SortOrder, IsActive)
  - **Code field:** Short codes like "STD", "DLX", "STE", "VIL" for compact display
  - Examples: "Standard Twin", "Deluxe Sea View", "Family Suite"
- [x] **UI:** Sortable CRUD in Settings page with Code + Name display
- [x] **Protection:** Cannot delete room types that are in use by rate cards
- [x] **Events:** `AppEvents.Settings.RoomType.*`
- [ ] **UI:** Sortable list with drag-and-drop ordering
- [ ] **Note:** Replace hardcoded room type strings in `RoomRate.RoomType`

### 2.4 Meal Plans (User-Definable)
- [ ] **Entity:** `MealPlan` (Id, Code, Name, Description)
### ✅ 2.4 Meal Plans (User-Definable)
- [x] **Entity:** `MealPlan` (Id, Code, Name, Description)
  - Examples: RO (Room Only), BB (Bed & Breakfast), HB, FB, AI
- [x] **UI:** Full CRUD in Settings page
- [x] **Relationship:** Used in Rate Cards as default meal plan
- [x] **Events:** `AppEvents.Settings.MealPlan.*`

### ✅ 2.5 Currencies
- [x] **Entity:** `Currency` with comprehensive fields:
  - `Code` (ISO 4217: USD, EUR, SAR, etc.)
  - `Name` (human readable)
  - `Symbol` ($, €, ﷼)
  - `ExchangeRate` (relative to base currency)
  - `DefaultMarkup` (percentage for this currency)
  - `RoundingRule` (None, Nearest1, Nearest5, Nearest10, Up5, Up10, etc.)
  - `IsBaseCurrency` (only one true - ZAR)
  - `LastApiUpdate` / `LastManualUpdate` timestamps
- [x] **API Integration:** Frankfurter API for exchange rates
- [x] **Base Currency:** ZAR (South African Rand)
- [x] **UI:** Full CRUD in Settings page with exchange rate display
- [x] **Events:** `AppEvents.Settings.Currency.*`

### ✅ 2.6 Inventory Enhancement
- [x] **Added Fields:** `DestinationId`, `SupplierId`, `Rating`, `Address`
- [x] **UI:** Enhanced form with Destination and Supplier dropdowns
- [x] **Relationships:** FK to Destination and Supplier entities

### 📁 Settings Controller & Views
- [x] `SettingsController.cs` — Unified controller for all master data CRUD
- [x] `Views/Settings/Index.cshtml` — Tabbed interface for all master data
- [x] Partial views for each entity: `_DestinationsList`, `_SuppliersList`, `_RoomTypesList`, `_MealPlansList`, `_CurrenciesList`
- [x] Modal views for create/edit: `_DestinationModal`, `_SupplierModal`, `_RoomTypeModal`, `_MealPlanModal`, `_CurrencyModal`

### 📊 Database Migrations
- [x] `20251126065936_InitialCreate` — Base schema
- [x] `20251126131457_AddMasterData` — Destinations, Suppliers, RoomTypes, MealPlans, Currencies
- [x] `20251126134534_UpdateDestinationAndCurrencies` — Country integration, ZAR base currency
- [x] `20251126140132_AddRoomTypeCode` — Added Code field to RoomType

---

## Phase 3: Rate Card Engine (Completed)

**Goal:** The heart of the product — replace Excel with a dynamic grid interface.

### ✅ Why This Phase Was Critical

The Rate Card is where **data enters the system**:
- ✅ Rates can now be entered per Room Type per Season
- ✅ Users have a reason to use the software over Excel
- ✅ Clear value proposition delivered

This is the "Input" stage: `Inventory (Setup) ✅ → Rate Cards (Input) ✅ → Quote Builder (Output) ⏳`

### ✅ 3.1 Entity Schema Implemented

```csharp
public class RateCard
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public RateCardStatus Status { get; set; } = RateCardStatus.Draft;
    
    // Relationships
    public int InventoryItemId { get; set; }      // FK to Hotel
    public int? DefaultMealPlanId { get; set; }   // FK to MealPlan
    
    // Contract Details
    public required string ContractCurrency { get; set; }  // e.g., "SAR"
    public DateOnly? ValidFrom { get; set; }
    public DateOnly? ValidTo { get; set; }
    
    // Metadata
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    
    // Navigation
    public InventoryItem? InventoryItem { get; set; }
    public MealPlan? DefaultMealPlan { get; set; }
    public ICollection<RateSeason> Seasons { get; set; }
}

public enum RateCardStatus { Draft, Active, Archived }

public class RateSeason
{
    public int Id { get; set; }
    public int RateCardId { get; set; }
    public required string Name { get; set; }  // e.g., "Early Summer"
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
    public int SortOrder { get; set; }
    
    public RateCard? RateCard { get; set; }
    public ICollection<RoomRate> Rates { get; set; }
}

public class RoomRate
{
    public int Id { get; set; }
    public int RateSeasonId { get; set; }
    public int RoomTypeId { get; set; }           // FK to RoomType (not string!)
    public int? MealPlanId { get; set; }          // Override per rate (optional)
    
    // Pricing - Weekday/Weekend split
    public decimal WeekdayRate { get; set; }
    public decimal? WeekendRate { get; set; }     // Null = same as weekday
    
    public RateSeason? Season { get; set; }
    public RoomType? RoomType { get; set; }
    public MealPlan? MealPlan { get; set; }
}
```

### ✅ 3.2 Rate Card List View

**URL:** `/RateCard`

**Features Implemented:**
- [x] Paginated list of rate cards with hotel info
- [x] Status badges (Draft 🟡, Active 🟢, Archived ⚫)
- [x] Date range display
- [x] Currency display
- [x] Edit/Delete actions
- [x] Create new rate card modal
- [x] Filtering by hotel and status

### ✅ 3.3 The Rate Grid Editor (Core Feature)

**URL:** `/RateCard/Edit/{id}`

**Features Implemented:**
- [x] Interactive grid: Room Types (columns) × Seasons (rows)
- [x] Weekday and Weekend rate inputs per cell
- [x] Auto-save on blur with single-field updates (prevents race conditions)
- [x] Toast notifications for save confirmation
- [x] Add Season modal with date validation
- [x] Edit Season modal
- [x] Delete Season with confirmation
- [x] Room Type selection from master data
- [x] Back navigation to list
- [x] Status change (Activate/Archive)

### ✅ 3.4 Grid Editor HTMX Behavior

```html
<!-- Each cell auto-saves on blur with single-field update -->
<input type="number" 
       class="form-input"
       value="450"
       hx-post="/RateCard/UpdateRateField"
       hx-trigger="blur changed"
       hx-vals='{"seasonId": 1, "roomTypeId": 1, "field": "weekday"}'
       hx-swap="none">
```

**Implemented Features:**
- [x] Auto-save on blur
- [x] Single-field updates (avoids race conditions when editing multiple cells)
- [x] Numeric validation
- [x] Toast feedback on save

**Future Enhancements:**
- [ ] Tab navigation (move to next cell)
- [ ] Enter key (move to cell below)
- [ ] Visual feedback on save (brief green flash)
- [ ] Undo last change (Ctrl+Z)

### ✅ 3.5 Season Management

**Add/Edit Season Modal:**
- [x] Season name input
- [x] Start date picker
- [x] End date picker
- [x] Auto-close modal on successful save
- [x] Toast notification for success
- [x] Sort order management

### ✅ 3.6 Rate Card Events

```csharp
// Implemented in RateCardEventConfig.cs
RateCard.Created    → Success toast + refresh list
RateCard.Updated    → Success toast + refresh list
RateCard.Deleted    → Success toast + refresh list
Season.Created      → Success toast + refresh grid
Season.Updated      → Success toast + refresh grid
Season.Deleted      → Success toast + refresh grid
Rate.Updated        → Success toast
```

### ✅ 3.7 Files Created

**Controller:**
- [x] `Controllers/RateCardController.cs` — ~500 lines with full CRUD + grid operations

**Views:**
- [x] `Views/RateCard/Index.cshtml` — Main page with list container
- [x] `Views/RateCard/_RateCardList.cshtml` — Paginated rate card list
- [x] `Views/RateCard/_CreateModal.cshtml` — Create new rate card form
- [x] `Views/RateCard/Edit.cshtml` — Full page editor with grid
- [x] `Views/RateCard/_RateGrid.cshtml` — Interactive rate grid partial
- [x] `Views/RateCard/_SeasonModal.cshtml` — Add/Edit season form

**Events:**
- [x] `Events/RateCardEventConfig.cs` — Event configuration with toasts

### 📝 Implementation Notes

**UpdateRateField Pattern:**
The grid uses `UpdateRateField` endpoint that updates only ONE field at a time (weekday OR weekend). This prevents race conditions that occurred when both values were sent together - the render-time value of the OTHER field would overwrite concurrent edits.

**Modal Auto-Close:**
Modals use `hx-on::after-request="if(event.detail.successful) document.getElementById('modal-id').remove()"` pattern since Swap.Htmx doesn't have a built-in `CloseModal()` method.

---

## Phase 4: Quote Builder & PDF Engine

**Goal:** Transform rate data into professional, branded PDF documents.

> 📄 **Full Specification:** [docs/QUOTE_BUILDER.md](docs/QUOTE_BUILDER.md) — Complete UX design, component breakdown, and implementation guide.

> Reference: `demo-app/quote-builder.html`

### Why This Phase is Critical

The Quote Builder is the **primary value delivery mechanism** of AgencyCardPro:
- It's what users show to their clients
- It's the reason they'll pay for the software
- It directly replaces hours of manual work

### 4.1 Current State

**What Exists:**
- `Quote` entity with basic fields (ClientName, Currency, Markup)
- `QuoteLineItem` entity (generic line items, not rate-card aware)
- `QuoteController.cs` with Create, Save, DownloadPdf actions
- `Builder.cshtml` — Split-view layout scaffolded
- `PdfTemplate.cshtml` — Basic HTML template
- `BrowserService.cs` — Puppeteer PDF generation works

**What's Missing:**
- Rate Card integration (currently uses generic line items)
- Live preview updates
- Template selection (Grid/List/Compact)
- Display toggles (images, meal plans, footer)
- Currency conversion in output
- Agency branding injection

### 4.2 Implementation Plan

See [QUOTE_BUILDER.md](docs/QUOTE_BUILDER.md) for detailed breakdown. Summary:

| Task | Complexity | Dependency |
|------|------------|------------|
| Rate Card selector component | Medium | Phase 3 |
| Live preview with HTMX | Medium | None |
| Template engine (3 layouts) | High | None |
| Currency conversion display | Medium | Phase 5 |
| Agency branding injection | Low | Phase 6 |

### 4.3 Quote Events
- [ ] `AppEvents.Quote.Created`
- [ ] `AppEvents.Quote.PreviewUpdated`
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
| Issue | Severity | Phase to Fix |
|-------|----------|--------------|
| Inventory Tabs Bug | 🟡 Medium | Immediate |
| Duplicate Pagination OOB | 🟡 Medium | Immediate |
| InventoryType Enum in Views | 🟢 Low | Phase 2 |
| Quote uses LineItems not RateCards | 🔴 High | Phase 4 |
| No input validation on rates | 🟡 Medium | Phase 3 |
| Hardcoded room types as strings | 🟡 Medium | Phase 2 |

### Architecture Decisions
| Decision | Rationale |
|----------|-----------|
| **DTOs for Views** | Decouple views from EF entities, enable projection, prevent over-posting |
| **Event-Driven UI** | `AppEvents` + `hx-trigger` for loose coupling between components |
| **SQLite** | Single-tenant, easy backup, no server dependency, perfect for self-hosted |
| **Swap.Htmx** | Server-side rendering with SPA-like reactivity, minimal JavaScript |
| **Puppeteer for PDF** | High-fidelity HTML-to-PDF, supports CSS, no external service |

### Naming Conventions
| Type | Convention | Example |
|------|------------|---------|
| Events | `AppEvents.{Domain}.{Entity}.{Action}` | `AppEvents.Inventory.Item.Created` |
| DTOs | `{Entity}Dto`, `{Entity}FilterDto` | `InventoryItemDto`, `QuotePdfViewModel` |
| Partials | `_{ComponentName}.cshtml` | `_InventoryGrid.cshtml` |
| PDF Templates | `PdfTemplate{Type}.cshtml` | `PdfTemplateGrid.cshtml` |

### File Organization
```
src/
├── Controllers/
│   ├── HomeController.cs
│   ├── InventoryController.cs
│   ├── RateCardController.cs      # TODO: Implement
│   ├── QuoteController.cs         # Expand for Quote Builder
│   ├── CurrencyController.cs      # TODO: Create
│   └── SettingsController.cs      # TODO: Create
├── Data/
│   ├── AppDbContext.cs
│   ├── PaginatedList.cs
│   └── Entities/
│       ├── InventoryItem.cs
│       ├── RateCard.cs            # Expand schema
│       ├── Quote.cs               # Expand for rate card selection
│       ├── Currency.cs            # TODO: Create
│       ├── Destination.cs         # TODO: Create
│       ├── Supplier.cs            # TODO: Create
│       ├── RoomType.cs            # TODO: Create
│       ├── MealPlan.cs            # TODO: Create
│       └── AgencySettings.cs      # TODO: Create
├── Events/
│   ├── AppEvents.cs               # Add Quote, RateCard events
│   └── InventoryEventConfig.cs
├── Services/
│   ├── BrowserService.cs
│   ├── ViewRenderService.cs
│   ├── PricingService.cs          # TODO: Create (currency conversion)
│   └── QuotePdfService.cs         # TODO: Create
├── ViewDtos/
│   ├── InventoryDtos.cs
│   ├── RateCardDtos.cs            # TODO: Create
│   ├── QuoteDtos.cs               # TODO: Create
│   └── CurrencyDtos.cs            # TODO: Create
└── Views/
    ├── Quote/
    │   ├── Index.cshtml
    │   ├── Builder.cshtml         # The main Quote Builder UI
    │   ├── _QuotePreview.cshtml   # TODO: Create (live preview)
    │   ├── _RateCardSelector.cshtml # TODO: Create
    │   ├── PdfTemplateGrid.cshtml # TODO: Create
    │   ├── PdfTemplateList.cshtml # TODO: Create
    │   └── PdfTemplateCompact.cshtml # TODO: Create
    ├── RateCard/
    │   ├── Index.cshtml           # TODO: Create
    │   ├── Edit.cshtml            # TODO: Create (the grid editor)
    │   └── _RateGrid.cshtml       # TODO: Create
    └── Shared/
        └── _Layout.cshtml
```

---

## Entity Relationship Diagram

```
┌─────────────────────────────────────────────────────────────────────────────┐
│                           MASTER DATA                                        │
├─────────────────────────────────────────────────────────────────────────────┤
│                                                                              │
│  ┌──────────────┐     ┌──────────────┐     ┌──────────────┐                │
│  │ Destination  │     │   Supplier   │     │   Currency   │                │
│  ├──────────────┤     ├──────────────┤     ├──────────────┤                │
│  │ Id           │     │ Id           │     │ Code (PK)    │                │
│  │ Name         │     │ Name         │     │ Name         │                │
│  │ CoverImage   │     │ Email        │     │ ExchangeRate │                │
│  │ SortOrder    │     │ Phone        │     │ Markup       │                │
│  └──────────────┘     └──────────────┘     │ Rounding     │                │
│         │                    │             │ IsBase       │                │
│         │                    │             └──────────────┘                │
│         ▼                    ▼                    │                         │
│  ┌──────────────────────────────────────┐        │                         │
│  │           InventoryItem (Hotel)       │        │                         │
│  ├──────────────────────────────────────┤        │                         │
│  │ Id, Name, Description                 │        │                         │
│  │ Type (Hotel/Flight/etc)               │        │                         │
│  │ DestinationId (FK) ◀──────────────────┼────────┘                         │
│  │ SupplierId (FK) ◀─────────────────────┘                                  │
│  │ Rating, Address, ImageUrl             │                                  │
│  └──────────────────────────────────────┘                                  │
│                     │                                                        │
│  ┌──────────────┐   │   ┌──────────────┐                                   │
│  │   RoomType   │   │   │   MealPlan   │                                   │
│  ├──────────────┤   │   ├──────────────┤                                   │
│  │ Id           │   │   │ Id           │                                   │
│  │ Name         │   │   │ Code (BB,HB) │                                   │
│  │ SortOrder    │   │   │ Name         │                                   │
│  └──────────────┘   │   └──────────────┘                                   │
│         │           │          │                                            │
└─────────┼───────────┼──────────┼────────────────────────────────────────────┘
          │           │          │
          │           ▼          │
┌─────────┼───────────────────────┼───────────────────────────────────────────┐
│         │    RATE CARDS         │                                            │
├─────────┼───────────────────────┼───────────────────────────────────────────┤
│         │                       │                                            │
│         │  ┌──────────────────────────────┐                                 │
│         │  │          RateCard            │                                 │
│         │  ├──────────────────────────────┤                                 │
│         │  │ Id, Name, Status             │                                 │
│         │  │ InventoryItemId (FK) ◀───────┤                                 │
│         │  │ ContractCurrency             │                                 │
│         │  │ DefaultMealPlanId (FK) ◀─────┼─────────────────────────────────┤
│         │  │ ValidFrom, ValidTo           │                                 │
│         │  └──────────────────────────────┘                                 │
│         │              │                                                     │
│         │              ▼                                                     │
│         │  ┌──────────────────────────────┐                                 │
│         │  │         RateSeason           │                                 │
│         │  ├──────────────────────────────┤                                 │
│         │  │ Id, Name                     │                                 │
│         │  │ RateCardId (FK)              │                                 │
│         │  │ StartDate, EndDate           │                                 │
│         │  └──────────────────────────────┘                                 │
│         │              │                                                     │
│         │              ▼                                                     │
│         │  ┌──────────────────────────────┐                                 │
│         └─▶│          RoomRate            │                                 │
│            ├──────────────────────────────┤                                 │
│            │ Id                           │                                 │
│            │ RateSeasonId (FK)            │                                 │
│            │ RoomTypeId (FK)              │                                 │
│            │ WeekdayRate, WeekendRate     │                                 │
│            │ MealPlanId (FK) [override]   │◀────────────────────────────────┤
│            └──────────────────────────────┘                                 │
│                                                                              │
└──────────────────────────────────────────────────────────────────────────────┘
                              │
                              ▼
┌──────────────────────────────────────────────────────────────────────────────┐
│                            QUOTES                                             │
├──────────────────────────────────────────────────────────────────────────────┤
│                                                                               │
│  ┌────────────────────────────────┐     ┌────────────────────────────────┐  │
│  │            Quote               │     │      QuoteRateCard (Join)      │  │
│  ├────────────────────────────────┤     ├────────────────────────────────┤  │
│  │ Id                             │◀───▶│ QuoteId (FK)                   │  │
│  │ ClientName, ClientEmail        │     │ RateCardId (FK)                │  │
│  │ ReferenceNumber                │     │ SortOrder                      │  │
│  │ OutputCurrency                 │     └────────────────────────────────┘  │
│  │ MarkupPercentage               │                                         │
│  │ TemplateType (Grid/List)       │                                         │
│  │ ShowImages, ShowMealPlan       │                                         │
│  │ ShowFooter                     │                                         │
│  │ CreatedAt, CreatedByUserId     │                                         │
│  └────────────────────────────────┘                                         │
│                                                                               │
└───────────────────────────────────────────────────────────────────────────────┘
```

---

## Appendix: Demo App Reference

The `demo-app/` folder contains static HTML prototypes that define the target UX:

| File | Purpose | Implementation Status | Priority |
|------|---------|----------------------|----------|
| `index.html` | Dashboard with stats & recent rate cards | ❌ Not started | 🟡 Low |
| `inventory.html` | Destinations, Hotels, Suppliers tabs | ⚠️ Partial (Hotels only) | 🟡 Medium |
| `rate-card.html` | Interactive rate grid editor | ❌ Not started | 🔴 Critical |
| `quote-builder.html` | Split-view PDF configurator | ⚠️ Scaffolded | 🔴 Critical |
| `currencies.html` | Exchange rate management | ❌ Not started | 🔴 High |

### Demo App Screenshots

**Rate Card Grid (from `rate-card.html`):**
```
┌──────────────────────────────────────────────────────────────────┐
│  Summer 2025 Promo                    [Save Draft] [Generate PDF]│
│  Grand Makkah Hotel • USD                                        │
├──────────────────────────────────────────────────────────────────┤
│  ┌────────────────────────────────────────────────────────────┐  │
│  │                     RATE GRID                              │  │
│  ├─────────────────┬────────┬────────┬────────┬───────────────┤  │
│  │ Date Range      │ Quad   │ Triple │ Double │ Suite         │  │
│  ├─────────────────┼────────┼────────┼────────┼───────────────┤  │
│  │ 01 Jun - 15 Jun │ [120]  │ [150]  │ [200]  │ [350]         │  │
│  │ 16 Jun - 30 Jun │ [130]  │ [160]  │ [210]  │ [360]         │  │
│  │ 01 Jul - 31 Jul │ [140]  │ [170]  │ [220]  │ [380]         │  │
│  └─────────────────┴────────┴────────┴────────┴───────────────┘  │
│                                                                   │
│  [+ Add Season]  [+ Add Room Type]                               │
└──────────────────────────────────────────────────────────────────┘
```

---

## Appendix: Swap.Htmx Patterns & Best Practices

This section documents the patterns learned while building the Inventory module. Apply these consistently across all modules.

### Pattern 1: Hidden Fields as Single Source of Truth

When multiple components need to share state (filters, pagination, search), use hidden fields in the parent view:

```html
<!-- Index.cshtml - Shared state -->
<input type="hidden" id="inventory-type" name="type" value="@filter.Type" />
<input type="hidden" id="inventory-search-value" name="search" value="@filter.Search" />
<input type="hidden" id="inventory-page-size" name="pageSize" value="@filter.PageSize" />
<input type="hidden" id="inventory-page" name="page" value="@Model.PageIndex" />
```

**Why:** Components can read/write these fields, and they persist across partial updates.

### Pattern 2: `hx-vals` for Explicit Values, `hx-include` for Shared State

```html
<!-- Tab click: Override type, include other state -->
<a hx-get="@Url.Action("Index")"
   hx-vals='{"type": "Hotel", "page": 1}'
   hx-include="#inventory-search-value, #inventory-page-size">
```

- `hx-vals` — Values you're explicitly setting (wins over includes)
- `hx-include` — Values from other components you want to preserve

### Pattern 3: `hx-on::before-request` for State Sync

**Critical:** Update hidden fields BEFORE the request, not after!

```html
<a hx-get="@Url.Action("Index")"
   hx-vals='{"type": "Hotel", "page": 1}'
   hx-on::before-request="document.getElementById('inventory-type').value='Hotel'; document.getElementById('inventory-page').value='1'">
```

**Why:** The server response triggers `State.Changed` event. Other components listening to this event will fire requests immediately. If you use `after-request`, the hidden fields won't be updated yet when those requests fire.

**Timing:**
1. User clicks → `before-request` fires → hidden fields updated
2. Request sent to server
3. Server returns response with `HX-Trigger: inventory.state.changed`
4. Tabs/Pagination/Search detect event → fire refresh requests
5. They read hidden fields (which now have correct values!)

### Pattern 4: Event-Driven Component Coordination

Define events in `AppEvents.cs`:
```csharp
public static class Inventory
{
    public static class Data
    {
        public const string Changed = "inventory.data.changed";  // Grid content changed
    }
    public static class State
    {
        public const string Changed = "inventory.state.changed"; // Filter/page state changed
    }
}
```

Components listen for events:
```html
<!-- Tabs refresh when state changes -->
<div id="inventory-tabs"
     hx-get="@Url.Action("Tabs")"
     hx-trigger="@AppEvents.Inventory.State.Changed from:body"
     hx-include="#inventory-type, #inventory-search-value, #inventory-page-size">
```

Server triggers events:
```csharp
return SwapResponse()
    .WithView("_InventoryGrid", model)
    .WithTrigger(AppEvents.Inventory.State.Changed)
    .Build();
```

### Pattern 5: `hx-swap="outerHTML"` for Full Replacement

When targeting another element, always specify `outerHTML` to replace the entire element:

```html
<input hx-get="@Url.Action("Index")"
       hx-target="#inventory-grid"
       hx-swap="outerHTML">
```

**Why:** The partial view returns `<div id="inventory-grid">...</div>`. With `innerHTML` (default), you'd nest divs. With `outerHTML`, you replace the whole thing.

### Pattern 6: Self-Refreshing Components

Components that need to refresh themselves include their own wrapper with event trigger:

```html
<div id="inventory-pagination"
     hx-get="@Url.Action("Pagination")"
     hx-trigger="@AppEvents.Inventory.State.Changed from:body"
     hx-include="#inventory-type, #inventory-search-value, #inventory-page-size, #inventory-page"
     hx-swap="outerHTML">
    <!-- Pagination buttons here -->
</div>
```

### Pattern 7: Controller Response Patterns

**Full page load (navigation):**
```csharp
ViewData["FilterModel"] = filterDto;
return SwapView(paginationDto);  // Returns full Index.cshtml
```

**Partial update (HTMX targeting grid):**
```csharp
if (Request.Headers["HX-Target"] == "inventory-grid")
{
    return SwapResponse()
        .WithView("_InventoryGrid", paginationDto)
        .WithTrigger(AppEvents.Inventory.State.Changed)
        .Build();
}
```

### Pattern 8: Naming Conventions

| Element | Naming Pattern | Example |
|---------|---------------|---------|
| Hidden field IDs | `{module}-{field}` | `inventory-type`, `inventory-search-value` |
| Component wrapper IDs | `{module}-{component}` | `inventory-grid`, `inventory-tabs` |
| Events | `{module}.{category}.{action}` | `inventory.state.changed` |
| Partial views | `_{ComponentName}.cshtml` | `_InventoryGrid.cshtml` |
| DTOs | `{Entity}{Purpose}Dto` | `InventoryFilterDto`, `InventoryPaginationDto` |

### Anti-Patterns to Avoid

❌ **Don't use `hx-on::after-request` for state sync** — Other components will read stale values

❌ **Don't include the triggering element's hidden field** — Use `hx-vals` for its value, it sends itself automatically if it has a `name`

❌ **Don't forget `hx-swap="outerHTML"` when targeting other elements** — Leads to nested DOM elements

❌ **Don't rely on form serialization for complex multi-component state** — Use hidden fields as explicit state store

**Quote Builder (from `quote-builder.html`):**
```
┌─────────────────────┬────────────────────────────────────────────┐
│  Configuration      │           LIVE PREVIEW                     │
│  ─────────────────  │  ┌──────────────────────────────────────┐ │
│  Template: [Grid ▼] │  │  AGENCY NAME            QUOTE        │ │
│  Currency: [USD ▼]  │  │  ─────────────────────────────────── │ │
│  Markup:   [10%]    │  │                                      │ │
│                     │  │  Grand Makkah Hotel                  │ │
│  ☑ Show Images      │  │  ┌────────┬───────┬───────┐         │ │
│  ☑ Meal Plan Column │  │  │ Season │ Quad  │Triple │         │ │
│  ☑ Agency Footer    │  │  ├────────┼───────┼───────┤         │ │
│                     │  │  │ 01-15  │ $132  │ $165  │         │ │
│  Client: [_______]  │  │  │ Jun    │       │       │         │ │
│                     │  │  └────────┴───────┴───────┘         │ │
│                     │  └──────────────────────────────────────┘ │
│  [Download PDF]     │                                            │
└─────────────────────┴────────────────────────────────────────────┘
```

---

## Success Metrics (from Business Spec)

| Metric | Target | How to Measure |
|--------|--------|----------------|
| **Onboarding Time** | < 15 minutes | Time from first login to first PDF download |
| **Quote Generation** | < 30 seconds | Time from clicking "Generate" to PDF ready |
| **Rate Entry Speed** | < 5 minutes | Time to enter 12-month, 4-room contract |
| **Template Flexibility** | 90% satisfaction | User survey on template options |
| **Error Reduction** | 0 pricing errors | No miscalculations in PDF vs rate card |

---

## Glossary

| Term | Definition |
|------|------------|
| **Rate Card** | A pricing document for a single hotel covering a contract period |
| **Season** | A date range with specific pricing (e.g., "High Season", "Ramadan") |
| **Room Type** | A category of accommodation (e.g., "Quad", "Triple", "Suite") |
| **Meal Plan** | Board basis (RO=Room Only, BB=Bed & Breakfast, HB=Half Board) |
| **Markup** | Percentage added to cost price to get selling price |
| **Base Currency** | The agency's primary currency (rates stored relative to this) |
| **Contract Currency** | The currency the supplier quotes in (input) |
| **Output Currency** | The currency shown to the client (output) |

---

## Document History

| Version | Date | Author | Changes |
|---------|------|--------|---------|
| 1.0 | Nov 26, 2025 | Initial | First draft |
| 2.0 | Nov 26, 2025 | Enhanced | Added architecture overview, ERD, expanded Quote Builder section, created QUOTE_BUILDER.md |

---

*Last Updated: November 26, 2025*
