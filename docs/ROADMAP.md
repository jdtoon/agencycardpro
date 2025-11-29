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
7. [Phase 3.5: Rate Category Master Data (Completed)](#phase-35-rate-category-master-data-completed)
8. [Phase 4: Quote Builder & PDF Engine](#phase-4-quote-builder--pdf-engine)
9. [Phase 5: Currency & Pricing Engine](#phase-5-currency--pricing-engine)
10. [Phase 6: Agency Branding & White-Label](#phase-6-agency-branding--white-label)
11. [Phase 7: User Management & Security](#phase-7-user-management--security)
12. [Phase 8: Production Readiness](#phase-8-production-readiness)
13. [Technical Debt & Architecture Notes](#technical-debt--architecture-notes)
14. [Entity Relationship Diagram](#entity-relationship-diagram)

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
| Master Data | ✅ Done | Destinations, Suppliers, Room Types, Meal Plans, Currencies, Rate Categories |
| Settings UI | ✅ Done | Full CRUD for all master data entities |
| Rate Card UI | ✅ Done | Full CRUD with interactive grid editor, multi-type support |
| Quote Builder UI | ✅ Done | Split-view builder, rate card selector, live preview, SwapState pattern |
| Quote Entities | ✅ Done | Quote, QuoteRateCard with status, display toggles |
| PDF Generation | ✅ Done | Three templates (Grid, List, Compact), Puppeteer service, multi-page support |

### 🟡 Remaining Gaps
| Gap | Impact | Priority |
|-----|--------|----------|
| No Caching | Performance at scale | 🟢 Low (optimize later) |
| No Unit Tests | Code confidence | 🟡 Medium |
| No Health Endpoint | Deployment monitoring | 🟢 Low |

### 📊 Feature Completion Matrix

```
┌────────────────────────┬─────────┬────────────┬─────────────┐
│ Module                 │ Backend │ Frontend   │ Integration │
├────────────────────────┼─────────┼────────────┼─────────────┤
│ Inventory - Core       │ ✅ 100% │ ✅ 100%    │ ✅ Working  │
│ Master Data (Settings) │ ✅ 100% │ ✅ 100%    │ ✅ Working  │
│ Rate Cards - Hotels    │ ✅ 100% │ ✅ 100%    │ ✅ Working  │
│ Rate Cards - Other     │ ✅ 100% │ ✅ 100%    │ ✅ Working  │
│ Quote Builder          │ ✅ 100% │ ✅ 100%    │ ✅ Working  │
│ Currency Conversion    │ ✅ 100% │ ✅ 100%    │ ✅ Working  │
│ Agency Settings        │ ✅ 100% │ ✅ 100%    │ ✅ Working  │
│ User Management        │ ✅ 100% │ ✅ 100%    │ ✅ Working  │
│ Rate Card Rules        │ ✅ 100% │ ✅ 100%    │ ✅ Working  │
│ Dashboard              │ ✅ 100% │ ✅ 100%    │ ✅ Working  │
│ PDF Templates          │ ✅ 100% │ ✅ 100%    │ ✅ Working  │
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

3. QUOTE GENERATION (Per Client) ✅ COMPLETE
   ├── Select Rate Card(s) to include ✅
   ├── Configure: Currency, Markup, Template ✅
   ├── Preview live in browser ✅
   └── Download branded PDF ✅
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
    public int InventoryItemId { get; set; }      // FK to any Inventory Type
    public int? DefaultMealPlanId { get; set; }   // FK to MealPlan (Hotels only)
    
    // Contract Details
    public required string ContractCurrency { get; set; }  // e.g., "SAR"
    public DateOnly? ValidFrom { get; set; }
    public DateOnly? ValidTo { get; set; }
    public string? Notes { get; set; }            // Contract remarks, terms
    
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
    public required string Name { get; set; }  // e.g., "Early Summer" or "Economy Class"
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
    public int SortOrder { get; set; }
    public bool IsBlackout { get; set; }       // Sold out / unavailable
    public string? Notes { get; set; }         // Season-specific remarks
    
    public RateCard? RateCard { get; set; }
    public ICollection<RoomRate> Rates { get; set; }
}

public class RoomRate
{
    public int Id { get; set; }
    public int RateSeasonId { get; set; }
    public int RoomTypeId { get; set; }           // FK to RoomType (Hotels) or placeholder (Others)
    public int? MealPlanId { get; set; }          // Override per rate (optional)
    
    // Pricing - Weekday/Weekend split (Hotels) or Single Rate (Others)
    public decimal WeekdayRate { get; set; }
    public decimal? WeekendRate { get; set; }     // Null = same as weekday
    public bool IsIncluded { get; set; } = true;  // False = exclude from quotes
    
    public RateSeason? Season { get; set; }
    public RoomType? RoomType { get; set; }
    public MealPlan? MealPlan { get; set; }
}
```

### ✅ 3.2 Multi-Inventory Type Support

**Rate Cards now support ALL inventory types with context-aware UI:**

| Inventory Type | Rate Grid UI | Season Label | Rate Label |
|---------------|--------------|--------------|------------|
| 🏨 Hotel | Full grid: Room Types × Seasons | "Season" | Weekday/Weekend per room |
| ✈️ Flight | Simplified cards | "Fare Class" | Per Passenger |
| 🎯 Excursion | Simplified cards | "Pricing Tier" | Per Person |
| 🚐 Transfer | Simplified cards | "Vehicle Type" | Per Vehicle |
| 📄 Visa | Simplified cards | "Visa Type" | Per Application |

**Implementation:**
- `_RateGrid.cshtml` — Full room type grid (Hotels only)
- `_RateGridSimple.cshtml` — Card-based layout (all other types)
- `_SeasonModal.cshtml` — Context-aware labels and placeholders
- `Edit.cshtml` — Hides meal plan for non-hotels, context-aware section headers

### ✅ 3.3 Rate Card List View

**URL:** `/RateCard`

**Features Implemented:**
- [x] Paginated list of rate cards with inventory info
- [x] Status badges (Draft 🟡, Active 🟢, Archived ⚫)
- [x] Type icons (🏨 ✈️ 🎯 🚐 📄)
- [x] Date range display
- [x] Currency display
- [x] Edit/Delete actions
- [x] Create new rate card modal
- [x] **Cascading filters:** Type dropdown → Item dropdown
- [x] **Hotels-first UX:** Hotel type selected by default

### ✅ 3.4 The Rate Grid Editor (Core Feature)

**URL:** `/RateCard/Edit/{id}`

**Features Implemented:**
- [x] Interactive grid: Room Types (rows) × Seasons (columns) — **Hotels**
- [x] Simplified card layout with single rate input — **Other types**
- [x] Weekday and Weekend rate inputs per cell (Hotels)
- [x] Auto-save on blur with single-field updates (prevents race conditions)
- [x] Toast notifications for save confirmation
- [x] Add Season modal with context-aware labels
- [x] Edit Season modal
- [x] Delete Season with confirmation
- [x] Room Type selection from master data (Hotels)
- [x] Back navigation to list
- [x] Status change (Activate/Archive)
- [x] Duplicate rate card action
- [x] **IsIncluded checkbox** — Toggle room types to include/exclude from quotes
- [x] **IsBlackout toggle** — Mark seasons as "Sold Out" with disabled inputs
- [x] **Notes fields** — Rate card notes, season notes displayed in UI
- [x] **Generate Quote button** — Link to Quote Builder (Active cards only)

### ✅ 3.5 Grid Editor HTMX Behavior

```html
<!-- Hotels: Each cell auto-saves on blur with single-field update -->
<input type="number" 
       class="form-input"
       value="450"
       hx-post="/RateCard/UpdateRateField"
       hx-trigger="blur changed"
       hx-vals='{"seasonId": 1, "roomTypeId": 1, "field": "weekday"}'
       hx-swap="none">

<!-- Non-Hotels: Simplified single rate input -->
<input type="number" 
       class="form-input"
       value="150"
       hx-post="/RateCard/UpdateSimpleRate"
       hx-trigger="change"
       hx-vals='{"seasonId": 1}'
       hx-swap="none">
```

**Implemented Features:**
- [x] Auto-save on blur/change
- [x] Single-field updates (avoids race conditions when editing multiple cells)
- [x] Numeric validation
- [x] Toast feedback on save
- [x] IsIncluded checkbox with toggle action

**Future Enhancements:**
- [ ] Tab navigation (move to next cell)
- [ ] Enter key (move to cell below)
- [ ] Visual feedback on save (brief green flash)
- [ ] Undo last change (Ctrl+Z)

### ✅ 3.6 Season Management

**Add/Edit Season Modal:**
- [x] Season name input (context-aware placeholder)
- [x] Start date picker
- [x] End date picker
- [x] Notes textarea
- [x] IsBlackout toggle (Mark as Sold Out / Unavailable)
- [x] Auto-close modal on successful save
- [x] Toast notification for success
- [x] Sort order management
- [x] Context-aware labels per inventory type

### ✅ 3.7 Rate Card Events

```csharp
// Implemented in RateCardEventConfig.cs
RateCard.Created    → Success toast + refresh list
RateCard.Updated    → Success toast + refresh list
RateCard.Deleted    → Success toast + refresh list
Season.Added        → Success toast + refresh grid
Season.Updated      → Success toast + refresh grid
Season.Deleted      → Success toast + refresh grid
Rate.Changed        → Success toast (no refresh needed)
```

### ✅ 3.8 Files Created/Updated

**Controller:**
- [x] `Controllers/RateCardController.cs` — ~700 lines with full CRUD + grid operations + multi-type support

**Views:**
- [x] `Views/RateCard/Index.cshtml` — Main page with cascading type/item filters
- [x] `Views/RateCard/_RateCardList.cshtml` — Rate card list with type icons
- [x] `Views/RateCard/_CreateModal.cshtml` — Create form with cascading dropdowns
- [x] `Views/RateCard/Edit.cshtml` — Full page editor with context-aware UI
- [x] `Views/RateCard/_RateGrid.cshtml` — Interactive rate grid (Hotels)
- [x] `Views/RateCard/_RateGridSimple.cshtml` — Simplified card layout (Other types)
- [x] `Views/RateCard/_SeasonModal.cshtml` — Context-aware season form

**Events:**
- [x] `Events/RateCardEventConfig.cs` — Event configuration with toasts

**Migrations:**
- [x] `20251126212951_FixRoomRatesIsIncludedDefault.cs` — Set IsIncluded default to true

### 📝 Implementation Notes

**UpdateRateField Pattern:**
The grid uses `UpdateRateField` endpoint that updates only ONE field at a time (weekday OR weekend). This prevents race conditions that occurred when both values were sent together.

**UpdateSimpleRate Pattern:**
Non-hotel types use `UpdateSimpleRate` endpoint that updates a single rate per season (stored in WeekdayRate field).

**Modal Auto-Close:**
Modals use `hx-on::after-request="if(event.detail.successful) document.getElementById('modal-id').remove()"` pattern.

**Context-Aware UI:**
The `RateGrid` action checks `InventoryItem.Type` and returns either `_RateGrid.cshtml` (Hotels) or `_RateGridSimple.cshtml` (Others).

---

## Phase 3.5: Rate Category Master Data (Completed)

**Goal:** Add master data entities for non-hotel rate categories, similar to how Room Types work for Hotels.

### ✅ Implementation Summary

Implemented a unified `RateCategory` entity instead of separate entities per inventory type:

```csharp
public class RateCategory
{
    public int Id { get; set; }
    public InventoryType ForType { get; set; }    // Flight, Excursion, Transfer, Visa
    public required string Code { get; set; }     // "ECO", "ADT", "SDN", "STD"
    public required string Name { get; set; }     // "Economy Class", "Adult", etc.
    public string? Description { get; set; }
    public int? Capacity { get; set; }            // For vehicles only
    public int SortOrder { get; set; }
    public bool IsActive { get; set; } = true;
}
```

### ✅ Completed Tasks

**Database & Entities:**
- [x] Created unified `RateCategory` entity with `ForType` discriminator
- [x] Added `RateCategoryId` nullable FK to `RoomRate` entity
- [x] Migration `20251127063410_AddRateCategories` with seed data:
  - ✈️ **Flights:** Economy, Premium Economy, Business, First Class
  - 🎯 **Excursions:** Adult, Child, Infant, Senior, Private Tour
  - 🚐 **Transfers:** Sedan (3 pax), SUV (5 pax), Van (7 pax), Minibus (14 pax), Coach (45 pax), Luxury
  - 📄 **Visas:** Standard, Express, Urgent, VIP Service

**Settings UI:**
- [x] Added "📊 Rate Categories" tab to Settings page
- [x] Sub-tabs for each inventory type (Flights, Excursions, Transfers, Visas)
- [x] Full CRUD with context-aware labels and placeholders
- [x] Events: `settings.ratecategory.created/updated/deleted`

**Rate Grid Updates:**
- [x] Updated `_RateGridSimple.cshtml` to show category rows × season columns
- [x] Categories displayed with Code badge, Name, Description, and Capacity
- [x] Include/exclude checkboxes per category per season
- [x] Auto-save on blur for rate inputs
- [x] Updated `RateCardController.CreateSeason` to create rates for all active categories
- [x] Added `ToggleRateIncluded` endpoint for category rates
- [x] Updated `UpdateSimpleRate` to accept `rateCategoryId`

### 📁 Files Created/Updated

**New Files:**
- `Data/Entities/RateCategory.cs` — Unified category entity
- `Views/Settings/_RateCategoriesList.cshtml` — Category list table
- `Views/Settings/_RateCategoryModal.cshtml` — Create/edit modal

**Updated Files:**
- `Data/Entities/RateCard.cs` — Added `RateCategoryId` to `RoomRate`
- `Data/AppDbContext.cs` — Added `DbSet<RateCategory>`, configurations, seed data
- `Events/AppEvents.cs` — Added rate category events
- `Events/SettingsEventConfig.cs` — Added toast handlers
- `Controllers/SettingsController.cs` — Added category CRUD endpoints
- `Controllers/RateCardController.cs` — Updated for category-based rates
- `Views/Settings/Index.cshtml` — Added Rate Categories tab with sub-tabs
- `Views/RateCard/_RateGridSimple.cshtml` — Category-based grid layout
- `wwwroot/css/app.css` — Added sub-tabs and card-subheader styles

---

### 📝 Legacy Notes (Original Specification)

The original plan considered separate entities per type (FlightClass, VehicleType, etc.), but the unified approach was chosen for:
- Simpler queries and maintenance
- Single table with `ForType` discriminator
- Easier to add new inventory types in the future

### Why This Was Needed

Previously, non-hotel inventory types used a simplified single-rate-per-season model. Real-world pricing needs categories:

| Inventory Type | Categories Needed | Example Values |
|---------------|-------------------|----------------|
| ✈️ Flight | Fare Classes | Economy, Premium Economy, Business, First |
| 🎯 Excursion | Participant Types | Adult, Child, Infant, Private Tour, Group |
| 🚐 Transfer | Vehicle Types | Sedan, Van, Minibus, Coach, Luxury SUV |
| 📄 Visa | Visa/Processing Types | Tourist, Business, Transit, Express, Standard |

### 3.5.1 New Master Data Entities

```csharp
public class FlightClass
{
    public int Id { get; set; }
    public required string Code { get; set; }      // "ECO", "BUS", "FST"
    public required string Name { get; set; }      // "Economy", "Business", "First"
    public string? Description { get; set; }
    public int SortOrder { get; set; }
    public bool IsActive { get; set; } = true;
}

public class ExcursionCategory
{
    public int Id { get; set; }
    public required string Code { get; set; }      // "ADT", "CHD", "INF", "PVT"
    public required string Name { get; set; }      // "Adult", "Child", "Private"
    public string? Description { get; set; }
    public int SortOrder { get; set; }
    public bool IsActive { get; set; } = true;
}

public class VehicleType
{
    public int Id { get; set; }
    public required string Code { get; set; }      // "SDN", "VAN", "BUS"
    public required string Name { get; set; }      // "Sedan", "Van", "Coach"
    public int? Capacity { get; set; }             // Max passengers
    public string? Description { get; set; }
    public int SortOrder { get; set; }
    public bool IsActive { get; set; } = true;
}

public class VisaType
{
    public int Id { get; set; }
    public required string Code { get; set; }      // "TOU", "BUS", "EXP"
    public required string Name { get; set; }      // "Tourist", "Business", "Express"
    public string? Description { get; set; }
    public int SortOrder { get; set; }
    public bool IsActive { get; set; } = true;
}
```

### 3.5.2 Tasks

- [ ] **Entities:** Create FlightClass, ExcursionCategory, VehicleType, VisaType
- [ ] **Migration:** Add tables with seed data
- [ ] **Settings UI:** Add tabs in Settings page for each category type
- [ ] **Rate Grid Update:** Use appropriate category type based on InventoryItem.Type
- [ ] **RoomRate Enhancement:** Add nullable FKs for each category type (or use polymorphic approach)
- [ ] **Validation:** Allow overlapping seasons for Flights (different classes) but not for Hotels

### 3.5.3 Alternative: Generic "Rate Category" Entity

Instead of separate entities, could use a single polymorphic entity:

```csharp
public class RateCategory
{
    public int Id { get; set; }
    public InventoryType ForType { get; set; }    // Hotel, Flight, Excursion, etc.
    public required string Code { get; set; }
    public required string Name { get; set; }
    public string? Description { get; set; }
    public int? Capacity { get; set; }            // For vehicles
    public int SortOrder { get; set; }
    public bool IsActive { get; set; } = true;
}
```

**Pros:** Single table, simpler queries
**Cons:** Mixed data, capacity only relevant for transfers

### 3.5.4 Inventory Type Seed Data Needed

Add missing inventory types to test data:
- [x] Transfer examples (Airport Transfer JED-Makkah, City Tour)
- [x] Visa examples (Saudi Tourist Visa, UAE Business Visa)

---

## Phase 3.5: Rate Category Master Data (Next Up)

**Goal:** Add structured category/classification systems for non-hotel inventory types, similar to how Room Types work for Hotels.

### The Problem

Hotels have `RoomType` entities (Standard Room, Suite, etc.) that appear in the rate grid and allow different pricing per room type. Other inventory types don't have this metadata yet, which limits rate flexibility:

| Inventory Type | Needs Classification For |
|---------------|-------------------------|
| **Flight** | Fare Classes (Economy, Business, First Class) |
| **Excursion** | Ticket Types (Adult, Child, Senior, Group) |
| **Transfer** | Vehicle Types (Sedan, SUV, Van, Bus) |
| **Visa** | Processing Types (Standard, Express, Emergency) |

### 3.5.1 New Entities Required

```
FlightClass
├─ Id, Code, Name, Description, SortOrder
├─ Examples: "Y" Economy, "J" Business, "F" First

TransferVehicleType  
├─ Id, Code, Name, Capacity, Description, SortOrder
├─ Examples: Sedan (3 pax), SUV (5 pax), Van (12 pax)

VisaProcessingType
├─ Id, Code, Name, ProcessingDays, Description, SortOrder
├─ Examples: Standard (7 days), Express (3 days), Emergency (24hr)

ExcursionTicketType
├─ Id, Code, Name, AgeRange, Description, SortOrder  
├─ Examples: Adult (12+), Child (2-11), Infant (0-2)
```

### 3.5.2 Implementation Tasks

**Database & Entities:**
- [ ] Create `FlightClass` entity
- [ ] Create `TransferVehicleType` entity
- [ ] Create `VisaProcessingType` entity
- [ ] Create `ExcursionTicketType` entity
- [ ] Add navigation properties to `RateSeason` or `RoomRate` as needed
- [ ] Migration with seed data for common values

**Controller Updates:**
- [ ] Update `RateCardController.CreateSeason` to create category-based rates
- [ ] Update `RateCardController.RateGrid` to pass categories to views
- [ ] Add category management to Settings if needed

**View Updates:**
- [ ] Update `_RateGridSimple.cshtml` to show category rows (like room types)
- [ ] Update `_SeasonModal.cshtml` to optionally select categories
- [ ] Add category selection in Edit page (like Meal Plan for hotels)

**Validation:**
- [ ] Flights: Allow overlapping dates if different fare classes
- [ ] Same-category dates should not overlap (like room types)

### 3.5.3 Alternative: Unified RateCategory Entity

Instead of 4 separate entities, could use a single polymorphic approach:

```
RateCategory
├─ Id, InventoryType (enum), Code, Name, Description, SortOrder
├─ Capacity? (for vehicles), ProcessingDays? (for visas), AgeRange? (for tickets)
```

**Pros:** Single table, simpler queries, easier to add new types
**Cons:** Nullable fields, less type-specific validation

**Recommendation:** Start with unified `RateCategory` entity for simplicity, refactor to separate entities only if domain logic diverges significantly.

---

## Phase 4: Quote Builder & PDF Engine (Complete)

**Goal:** Transform rate data into professional, branded PDF documents.

> 📄 **Full Specification:** [docs/QUOTE_BUILDER.md](docs/QUOTE_BUILDER.md) — Complete UX design, component breakdown, and implementation guide.

> Reference: `demo-app/quote-builder.html`

### Why This Phase is Critical

The Quote Builder is the **primary value delivery mechanism** of AgencyCardPro:
- It's what users show to their clients
- It's the reason they'll pay for the software
- It directly replaces hours of manual work

### ✅ Testing Status

The following have been verified:
- [x] Rate card selection persists correctly across preview updates
- [x] Currency conversion displays correct values
- [x] Markup calculations are accurate
- [x] PDF generation works (Chrome downloads on first run via Puppeteer)
- [x] All three templates (Grid, List, Compact) render correctly
- [x] Display toggles (images, meal plans, footer) work as expected
- [x] Inactive rate cards cannot be selected
- [x] Multiple rate cards can be combined in a single quote
- [x] SwapState pattern for state management (no data loss on save)
- [x] Multi-page PDF support with page numbers and break-inside: avoid

### 🟡 Known Issues (Minor)
- None — all visual discrepancies between preview and PDF have been resolved

### ✅ 4.1 Entities Implemented

```csharp
public class Quote
{
    public int Id { get; set; }
    public required string ReferenceNumber { get; set; }  // "Q-20251127-001"
    public QuoteStatus Status { get; set; } = QuoteStatus.Draft;
    
    // Client Info
    public string? ClientName { get; set; }
    public string? ClientEmail { get; set; }
    public string? ClientPhone { get; set; }
    
    // Configuration
    public required string OutputCurrency { get; set; }
    public decimal MarkupPercent { get; set; }
    public string Template { get; set; } = "Grid";
    public bool ShowImages { get; set; } = true;
    public bool ShowMealPlans { get; set; } = true;
    public bool ShowFooter { get; set; } = true;
    
    // Timestamps
    public DateTime CreatedAt { get; set; }
    public DateTime? LastDownloadedAt { get; set; }
    
    // Relationships
    public ICollection<QuoteRateCard> QuoteRateCards { get; set; }
}

public enum QuoteStatus { Draft, Sent, Accepted, Expired }

// Junction table for many-to-many Quote ↔ RateCard
public class QuoteRateCard
{
    public int QuoteId { get; set; }
    public int RateCardId { get; set; }
    public int SortOrder { get; set; }
    
    public Quote? Quote { get; set; }
    public RateCard? RateCard { get; set; }
}
```

### ✅ 4.2 Quote Builder UI (Builder.cshtml)

**URL:** `/Quote/Builder` or `/Quote/Builder/{id}`

**Split-View Layout Implemented:**
- Left panel (40%): Configuration controls
- Right panel (60%): Live preview

**Configuration Panel Features:**
- [x] Rate card multi-select with search (shows all cards, inactive disabled)
- [x] Status badges for Draft/Active/Archived rate cards
- [x] Output currency dropdown (from Currency master data)
- [x] Markup percentage input (0-100%)
- [x] Template selector (Grid, List, Compact)
- [x] Display toggles (Show Images, Show Meal Plans, Show Footer)
- [x] Client details section (Name, Email, Phone)
- [x] Action buttons: Save Draft, Generate PDF

### ✅ 4.3 HTMX State Pattern

**Key Architecture Decision:** Uses hidden state fields pattern for multi-component coordination.

```html
<!-- Hidden state fields (source of truth, survive partial swaps) -->
<input type="hidden" id="state-currency" name="outputCurrency" value="ZAR" />
<input type="hidden" id="state-markup" name="markupPercent" value="15" />
<input type="hidden" id="state-template" name="template" value="Grid" />
<input type="hidden" id="state-rate-cards" name="rateCardIds" value="" />
<!-- ... more state fields ... -->

<!-- Inputs update state then trigger events -->
<select hx-on:change="document.getElementById('state-currency').value = this.value; 
                       htmx.trigger('#quote-preview', 'configChanged')">

<!-- Preview listens to events and includes all state -->
<div id="quote-preview"
     hx-get="/Quote/Preview"
     hx-trigger="load, configChanged, rateCardsChanged from:body"
     hx-include="#state-currency, #state-markup, #state-template, ...">
```

**Why This Pattern:**
- State survives when partial views are swapped
- Multiple components can trigger preview refresh
- No JavaScript state management needed
- Form validation still works

### ✅ 4.4 Rate Card Selector

**Features:**
- [x] Multi-select checkboxes for rate cards
- [x] Active rate cards: fully selectable
- [x] Inactive rate cards (Draft/Archived): disabled with dimmed styling and status badge
- [x] Real-time update of hidden state field with selected IDs
- [x] Triggers `rateCardsChanged` event for preview refresh

### ✅ 4.5 PDF Templates Created

Three template partials implemented:
- [x] `Views/Quote/_PdfTemplateGrid.cshtml` — Tabular grid layout (Hotels)
- [x] `Views/Quote/_PdfTemplateList.cshtml` — Vertical card list
- [x] `Views/Quote/_PdfTemplateCompact.cshtml` — Minimal text-focused

**Template Features:**
- Currency symbol and formatting
- Markup-applied selling prices
- Conditional sections based on display toggles
- Print-ready CSS styling

### ✅ 4.6 Quote Events Implemented

```csharp
// Events/AppEvents.cs
public static class Quote
{
    public const string Created = "quote.created";
    public const string Updated = "quote.updated";
    public const string Downloaded = "quote.downloaded";
    public const string Deleted = "quote.deleted";
    public const string StatusChanged = "quote.statusChanged";
}
```

### ✅ 4.7 Files Created/Updated

**Controller:**
- [x] `Controllers/QuoteController.cs` — Builder, Preview, Save, Download, RateCardSelector, Index pagination, Search, StatusTabs, Pagination actions

**Entities:**
- [x] `Data/Entities/Quote.cs` — Enhanced with ReferenceNumber, Status, display toggles
- [x] `Data/Entities/QuoteRateCard.cs` — Junction table for multi-rate-card support

**Views:**
- [x] `Views/Quote/Builder.cshtml` — Full split-view builder with HTMX state pattern
- [x] `Views/Quote/_RateCardSelector.cshtml` — Multi-select with disabled inactive cards
- [x] `Views/Quote/_Preview.cshtml` — Live preview partial
- [x] `Views/Quote/_PdfTemplateGrid.cshtml` — Grid layout template
- [x] `Views/Quote/_PdfTemplateList.cshtml` — List layout template
- [x] `Views/Quote/_PdfTemplateCompact.cshtml` — Compact layout template
- [x] `Views/Quote/Index.cshtml` — Quote list with hidden state pattern
- [x] `Views/Quote/_QuoteList.cshtml` — Paginated quote table partial
- [x] `Views/Quote/_QuoteSearch.cshtml` — Search bar with page size selector
- [x] `Views/Quote/_QuoteStatusTabs.cshtml` — Status filter tabs with counts
- [x] `Views/Quote/_QuotePagination.cshtml` — Pagination with ellipsis pattern

**DTOs:**
- [x] `Domain/Quotes/QuoteDtos.cs` — QuoteConfigDto, QuotePdfViewModel, RateCardSelectorDto, QuoteFilterDto, QuotePaginationDto, QuoteListItemDto

**Services:**
- [x] `Domain/Quotes/QuoteService.cs` — GetPaginatedQuotesAsync with search/filter/pagination

**Events:**
- [x] `Events/QuoteEventConfig.cs` — Toast notifications for quote actions
- [x] `Events/AppEvents.cs` — Added Quote.State_Changed event for component coordination

**Migration:**
- [x] `Migrations/[timestamp]_QuoteBuilderEnhancements.cs` — Database schema updates

**Layout/CSS:**
- [x] `Views/Shared/_Layout.cshtml` — Retractable sidebar for all screen sizes, mobile header bar
- [x] `wwwroot/css/layout.css` — Sidebar-collapsed state, collapsed-header-bar styles
- [x] `wwwroot/css/responsive.css` — Updated mobile breakpoint for sidebar toggle
- [x] `wwwroot/css/quote-builder.css` — Preview CSS page breaks matching PDF

### 📝 4.8 Implementation Notes

**BrowserService (PDF Generation):**
- Uses PuppeteerSharp for HTML→PDF conversion
- Downloads Chrome automatically on first run (~30-60 seconds)
- Renders the template partial to HTML, then generates PDF

**Inactive Rate Card Handling:**
- Controller returns ALL rate cards (not filtered by status)
- View disables checkbox and dims row for non-Active cards
- Prevents selection of outdated/draft contracts in quotes

**State Coordination:**
- No `@section Scripts` — doesn't work with partials loaded via HTMX
- All interactivity via `hx-on:` attributes
- Minimal JS only for multi-select checkbox sync (unavoidable)

### ✅ 4.9 Final Testing & Polish (Complete)

- [x] **Manual Testing** — Full end-to-end workflow verification
- [x] Save quote functionality verification
- [x] PDF download with all templates (Grid, List, Compact)
- [x] Error handling and validation messages
- [x] Loading states during preview generation
- [x] Quote list improvements (search, filter, pagination)
- [x] Preview CSS page breaks to match PDF output
- [x] **Retractable sidebar menu** — Maximizes workspace for all screen sizes

---

## Phase 5: Currency & Pricing Engine (Complete)

**Goal:** Automate multi-currency conversion with configurable markups.

> Reference: `demo-app/currencies.html`

### ✅ 5.1 Currency Management
- [x] **Entity:** `Currency` with comprehensive fields:
  - `Code` (ISO 4217: USD, EUR, SAR, etc.)
  - `Name` (human readable)
  - `Symbol` ($, €, ﷼)
  - `ExchangeRate` (relative to base currency)
  - `DefaultMarkup` (percentage for this currency)
  - `RoundingRule` (None, Nearest1, Nearest5, Nearest10, Up5, Up10, etc.)
  - `IsBaseCurrency` (only one true)
  - `LastApiUpdate` / `LastManualUpdate` timestamps
- [x] **UI:** Full CRUD in Settings page with exchange rate display
- [x] **API Integration:** Frankfurter API for live exchange rates (manual refresh)
- [x] **Base Currency:** Configurable (default ZAR)

### ✅ 5.2 Pricing Logic
- [x] **Formula:**
  ```
  SellingPrice = ApplyRounding((CostPrice × ConversionRate) × (1 + Markup%), OutputCurrency.RoundingRule)
  ```
- [x] **Rounding:** Applied per output currency rules
- [x] **Service:** `IPricingService.ConvertAndMarkup(costPrice, fromCurrency, toCurrency, markupPercent)`
  - Full pipeline: Convert → Markup → Round
  - Caches currency data for performance
  - Fallback to 1:1 if currency not found

### ✅ 5.3 Base Currency Setting
- [x] **Settings UI:** "Set as Base" button per currency
- [x] **Display:** All exchange rates relative to base currency
- [x] **Protection:** Cannot delete base currency

### ✅ 5.4 Files Created/Updated

**New Files:**
- [x] `Services/PricingService.cs` — Unified pricing service with `ConvertAndMarkup()` method
- [x] `Data/Entities/Currency.cs` — Currency entity with rounding rules
- [x] `Services/CurrencyService.cs` — API integration, conversion helpers

**Updated Files:**
- [x] `Domain/Quotes/QuoteService.cs` — Now uses `IPricingService` for all price calculations
- [x] `Controllers/SettingsController.cs` — Currency CRUD, "Set as Base", "Fetch Rates" actions
- [x] `Views/Settings/_CurrenciesList.cshtml` — Currency table with all fields
- [x] `Views/Settings/_CurrencyModal.cshtml` — Currency edit form
- [x] `Program.cs` — Registered `IPricingService`

### 📝 Implementation Notes

**PricingService Pattern:**
```csharp
// Full pricing pipeline in one call
decimal sellingPrice = _pricing.ConvertAndMarkup(
    costPrice: 450m,           // Contract price
    fromCurrencyCode: "SAR",   // Contract currency
    toCurrencyCode: "USD",     // Output currency
    markupPercent: 15m         // Agency markup
);
// Result includes: conversion → markup → rounding per USD rules
```

**Rounding Rules:**
| Rule | Example (123.45) |
|------|-----------------|
| None | 123.45 |
| Nearest1 | 123 |
| Nearest5 | 125 |
| Nearest10 | 120 |
| Up1 | 124 |
| Up5 | 125 |
| Up10 | 130 |
| Up100 | 200 |

---

## Phase 6: Agency Branding & White-Label ✅

**Goal:** Make the application appear fully owned by the client agency.

> Reference: Business Spec §4.A

**Status:** ✅ Complete (100%)

### 6.1 Agency Profile Entity ✅
- [x] **Entity:** `AgencySettings` (singleton)
  - File: `Data/Entities/AgencySettings.cs`
  - Fields: AgencyName, LogoUrl, Address, Phone, Email, Website, PrimaryColor, SecondaryColor, PdfFooterText, PdfHeaderHtml, CreatedAt, UpdatedAt
  - Migration: `AddAgencySettings` with default seed data

### 6.2 Settings UI ✅
- [x] **Page:** `/Settings` → Agency tab (first tab)
- [x] **Partial:** `Views/Settings/_AgencySettings.cshtml`
- [x] **Sections:**
  - Company Info (Name, Address, Phone, Email, Website)
  - Branding (Logo URL, Primary/Secondary Color pickers)
  - PDF Defaults (Footer text)
- [x] **Controller:** `SettingsController.AgencySettings()`, `SaveAgencySettings()`
- [x] **Event:** `AppEvents.Settings.Agency.Updated` for UI coordination

### 6.3 Dynamic Theming ✅
- [x] **Dynamic CSS Endpoint:** `/branding/theme.css` via `BrandingController`
  - Generates CSS variables from `AgencySettings.PrimaryColor`
  - Includes color manipulation helpers (DarkenColor, LightenColor)
- [x] **Layout:** `_Layout.cshtml` displays Agency Name/Logo in sidebar header
  - Uses `AgencyBrandingFilter` to inject settings into ViewData
- [x] **Filter:** `Infrastructure/AgencyBrandingFilter.cs` loads settings into ViewData
- [x] **Registration:** Filter registered globally in `Program.cs`

### 6.4 PDF Branding ✅
- [x] **QuoteService:** Loads `AgencySettings` and populates `QuotePdfViewModel`
- [x] **Header:** All templates display agency logo (if set) or name
- [x] **Footer:** Custom `AgencyFooterText` rendered in all templates
- [x] **Colors:** `PrimaryColor` used for accents (borders, headings, badges)
- [x] **Templates Updated:** PdfTemplateGrid, PdfTemplateList, PdfTemplateCompact

---

## Phase 7: User Management & Security (Complete)

**Goal:** Secure the application with role-based access control.

> Reference: Business Spec §5

**Status:** ✅ Complete (100%)

### ✅ 7.1 Authentication
- [x] **ASP.NET Core Identity** setup with SQLite
- [x] **Pages:** Login, Logout, Change Password (full-screen layout)
- [x] **Access Denied:** Custom 403 page
- [x] **Remember Me:** 14-day persistent sessions with sliding expiration
- [x] **Force Password Change:** First admin must change password on login

### ✅ 7.2 User Entity
- [x] **Entity:** `ApplicationUser` (extends IdentityUser)
  - `FullName` — Display name
  - `IsAdmin` — Full system access (bypasses all permissions)
  - `IsActive` — Can be deactivated without deletion
  - `MustChangePassword` — Forces password change on next login
  - `CreatedAt`, `LastLoginAt` — Timestamps

### ✅ 7.3 Granular Permissions
- [x] **Permission Flags** (per user, ignored if IsAdmin):
  - `CanManageInventory` — Create/Edit/Delete inventory items
  - `CanManageAllRateCards` — Edit ANY rate card (not just own)
  - `CanDeleteRateCards` — Delete rate cards
  - `CanManageAllQuotes` — Edit ANY quote (not just own)
  - `CanDeleteQuotes` — Delete quotes
  - `CanAccessSettings` — View Settings page
  - `CanManageMasterData` — Edit destinations, suppliers, room types, etc.
  - `CanManageUsers` — Create/edit/deactivate users

### ✅ 7.4 User Management UI
- [x] **Settings > Users Tab** — Admin-only user management
- [x] **User List:** Email, Full Name, Admin badge, Active badge, Last Login
- [x] **Create User:** Modal with email, name, password, permissions
- [x] **Edit User:** Modal with permission checkboxes
- [x] **Reset Password:** Admin can reset any user's password
- [x] **Deactivate:** Toggle active status (no hard delete)

### ✅ 7.5 Authorization
- [x] **All Controllers:** Protected with `[Authorize]` attribute
- [x] **Permission Attribute:** `[RequirePermission("CanAccessSettings")]`
- [x] **Ownership Checks:** Users can edit own Rate Cards/Quotes
- [x] **UI Conditional Rendering:** Hide admin-only features for regular users
- [x] **Settings Nav:** Only visible if `CanAccessSettings`

### ✅ 7.6 Audit Trail
- [x] **Entities Updated:** RateCard, Quote
- [x] **Fields Added:** `CreatedById`, `ModifiedById`, `CreatedAt`, `ModifiedAt`
- [x] **Auto-Population:** `SaveChangesAsync` override sets audit fields automatically

### ✅ 7.7 First-Run Experience
- [x] **Default Admin:** Created on first run if no users exist
- [x] **Random Password:** Generated and logged to console
- [x] **Force Change:** Admin must change password on first login
- [x] **Config:** `appsettings.json` contains email/name (not password)

### 📁 Files Created

**Auth Module:**
- `Modules/Auth/Entities/ApplicationUser.cs`
- `Modules/Auth/Services/AuthService.cs`
- `Modules/Auth/Services/PermissionService.cs`
- `Modules/Auth/Services/AuthDtos.cs`
- `Modules/Auth/Controllers/AccountController.cs`
- `Modules/Auth/Views/Login.cshtml`
- `Modules/Auth/Views/ChangePassword.cshtml`
- `Modules/Auth/Views/AccessDenied.cshtml`
- `Modules/Auth/Events/AuthEvents.cs`
- `Modules/Auth/Events/AuthEventConfig.cs`
- `Modules/Auth/AuthModule.cs`
- `Modules/Auth/AuthViewLocationExpander.cs`

**Settings Updates:**
- `Modules/Settings/Views/_UsersList.cshtml`
- `Modules/Settings/Views/_UserModal.cshtml`
- `Modules/Settings/Views/_ResetPasswordModal.cshtml`

**Infrastructure:**
- `Infrastructure/RequirePermissionAttribute.cs`
- `Views/Shared/_AuthLayout.cshtml`

**Migration:**
- `Migrations/[timestamp]_AddIdentity.cs`

---

## Phase 8: Production Readiness (Partial)

**Goal:** Polish, optimize, and prepare for deployment.

### ✅ 8.0 Rate Card Business Rules (Added)
- [x] **Activation Mode Setting:**
  - `SingleActive` — Auto-archive other active rate cards for same hotel
  - `MultipleActive` — Allow multiple active rate cards per hotel
- [x] **Require Validity Dates:** Optional enforcement before activation
- [x] **Date Overlap Handling:**
  - `Allow` — No restriction on overlapping dates
  - `Warn` — Show warning but allow activation
  - `Block` — Prevent activation if dates overlap
- [x] **Auto-Archive Expired:** Setting for background cleanup of expired rate cards
- [x] **Settings UI:** Radio buttons in Agency tab under "Rate Card Rules"
- [x] **Null = Infinite:** Rate cards without dates treated as infinitely valid

**Files Created:**
- `Migrations/[timestamp]_AddRateCardRules.cs`
- Updated `Modules/Branding/Entities/AgencySettings.cs` with enums and properties
- Updated `Modules/Branding/Views/_AgencySettings.cshtml` with Rate Card Rules section
- Updated `Modules/RateCards/Services/RateCardService.cs` with rule-based activation logic

### 8.1 Performance
- [ ] **Caching:** Exchange rates, Agency Settings
- [ ] **Database:** Add indexes on frequently queried columns
- [ ] **Assets:** Minify CSS/JS, enable compression

### ✅ 8.2 UX Polish
- [x] **Dashboard:** Comprehensive dashboard with stats, alerts, recent activity, quick actions
- [x] **PDF Templates:** 5 templates (Grid, List, Compact, Modern, Elegant)
- [x] **Template Settings:** PDF template defaults in Agency Settings (template, font, show options)
- [ ] **Keyboard Navigation:** Tab through rate grid cells
- [ ] **Loading States:** Skeleton screens during HTMX fetches
- [ ] **Error Handling:** Friendly error pages, validation messages
- [ ] **Responsive:** Already done - tablet/mobile support

### 🔮 Future: Full PDF Template Editor
- [ ] **Custom Template Builder:** Visual drag-and-drop template editor
- [ ] **Template Components:** Reusable header, footer, rate table blocks
- [ ] **CSS Customization:** Per-template styling overrides
- [ ] **Template Preview:** Live preview while editing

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
| 3.0 | Nov 29, 2025 | Complete | Phase 7 (Auth) complete, Phase 8 partial (Rate Card Rules), modular architecture refactor |

---

*Last Updated: November 29, 2025*
