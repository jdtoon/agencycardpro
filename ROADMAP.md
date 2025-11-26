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
4. [Phase 1: Foundation (Completed)](#phase-1-foundation-completed)
5. [Phase 2: Master Data Expansion](#phase-2-master-data-expansion)
6. [Phase 3: Rate Card Engine](#phase-3-rate-card-engine)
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
| Quote Entity | ⚠️ Partial | Basic model, PDF scaffolded, no UI polish |
| RateCard Entity | ⚠️ Partial | Schema exists, no UI |
| Database Schema | ⚠️ Partial | Missing Currency, Agency, MealPlan entities |
| PDF Generation | ⚠️ Partial | Puppeteer service works, template is basic |

### 🔴 Critical Gaps (vs Business Spec)
| Gap | Impact | Priority |
|-----|--------|----------|
| No Rate Card UI | Cannot enter contract data | 🔴 Critical |
| No Quote Builder UI | Cannot generate branded PDFs | 🔴 Critical |
| No Currency Management | Cannot convert prices | 🔴 High |
| No Custom Room Types | Using strings, not master data | 🟡 Medium |
| No Meal Plans | Hardcoded, not configurable | 🟡 Medium |
| No Agency Branding | Cannot white-label | 🟡 Medium |
| No Authentication | Insecure | 🟠 Required for production |

### 📊 Feature Completion Matrix

```
┌────────────────────────┬─────────┬────────────┬─────────────┐
│ Module                 │ Backend │ Frontend   │ Integration │
├────────────────────────┼─────────┼────────────┼─────────────┤
│ Inventory - Core       │ ✅ 100% │ ✅ 100%    │ ✅ Working  │
│ Inventory - Polish     │ ⚠️ 20%  │ ⚠️ 20%     │ ⚠️ Partial  │
│ Rate Cards             │ ⚠️ 30%  │ ❌ 0%      │ ❌ None     │
│ Quote Builder          │ ⚠️ 40%  │ ⚠️ 20%     │ ⚠️ Basic    │
│ Currency               │ ❌ 0%   │ ❌ 0%      │ ❌ None     │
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
│                                                                  │
└─────────────────────────────────────────────────────────────────┘
                              │
                    ┌─────────┴─────────┐
                    │  CURRENCY ENGINE  │
                    │  (Conversion +    │
                    │   Markup Rules)   │
                    └───────────────────┘
```

### Data Flow: Contract → Quote

```
1. SETUP (One-time)
   ├── Create Destination (e.g., "Makkah")
   ├── Create Supplier (e.g., "Marriott Corp")
   ├── Create Hotel (links to Destination + Supplier)
   └── Define Room Types + Meal Plans

2. CONTRACT ENTRY (Per Deal)
   ├── Create Rate Card → Link to Hotel
   ├── Define Seasons (date ranges)
   └── Enter Rates per Room Type per Season
       (This is the "Rate Grid" - the core feature)

3. QUOTE GENERATION (Per Client)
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
- [x] Custom CSS framework (Tailwind-inspired)
- [x] Docker support (`Dockerfile`, `docker-compose.yml`)

### ✅ Inventory Module — Core
- [x] `InventoryItem` entity (Hotels, Flights, Excursions, etc.)
- [x] HTMX-driven Search, Tabs, Pagination
- [x] Event-driven architecture (`AppEvents.Inventory.*`)
- [x] DTO pattern (`InventoryItemDto`, `InventoryFilterDto`, `InventoryPaginationDto`)
- [x] Create modal with form validation
- [x] **Swap.Htmx State Management Pattern** — Hidden fields as single source of truth
- [x] **Coordinated Component Updates** — Tabs, Search, Pagination, Grid all sync via `State.Changed` event

### 🔧 Inventory Module — Polish & Completion

**Goal:** Make the Inventory module production-ready with full CRUD, UX polish, and robust error handling.

#### 1.1 Edit & Delete Operations
- [ ] **Edit Modal** — Click item card to open edit form pre-populated with current values
- [ ] **Delete Confirmation** — Modal with "Are you sure?" before deletion
- [ ] **Inline Edit** — Quick edit for name/supplier directly in the grid (optional enhancement)
- [ ] **Events:** `AppEvents.Inventory.Item.Updated`, `AppEvents.Inventory.Item.Deleted`

#### 1.2 Image Management
- [ ] **Image Upload** — Integrate R2StorageService into Create/Edit modals
- [ ] **Image Preview** — Show thumbnail in modal before saving
- [ ] **Placeholder Images** — Type-specific icons (🏨 Hotel, ✈️ Flight, 🎯 Excursion) when no image
- [ ] **Image Gallery** — Click to view full-size image in lightbox

#### 1.3 Empty & Loading States
- [ ] **Empty State** — Friendly message when no items match filter: "No hotels found. Create your first hotel!"
- [ ] **Loading Indicator** — Show spinner during HTMX requests (use `hx-indicator`)
- [ ] **Error State** — Display error toast if request fails

#### 1.4 Bulk Operations
- [ ] **Multi-Select** — Checkbox on each card for bulk selection
- [ ] **Bulk Delete** — Delete multiple items at once
- [ ] **Bulk Type Change** — Change type for multiple items

#### 1.5 Sorting & Advanced Filtering
- [ ] **Sort By Dropdown** — Name (A-Z), Name (Z-A), Newest, Oldest, Price (Low-High), Price (High-Low)
- [ ] **Price Range Filter** — Min/Max base cost slider or inputs
- [ ] **Supplier Filter** — Dropdown to filter by supplier (once Suppliers entity exists)

#### 1.6 Card Design Enhancements
- [ ] **Hover Effects** — Subtle shadow/scale on hover
- [ ] **Quick Actions** — Edit/Delete icons appear on hover
- [ ] **Status Badge** — Active/Inactive indicator
- [ ] **Rating Display** — Star rating if applicable (for hotels)

#### 1.7 URL State & Deep Linking
- [ ] **URL Reflects State** — `?type=Hotel&search=marriott&page=2&pageSize=10`
- [ ] **Shareable URLs** — Copy URL to share exact filtered view
- [ ] **Browser Back/Forward** — Proper history navigation with `hx-push-url`

#### 1.8 Keyboard Navigation
- [ ] **Search Focus** — Press `/` to focus search input
- [ ] **Tab Navigation** — Arrow keys or number keys (1-4) to switch tabs
- [ ] **Close Modal** — Press `Escape` to close modals

#### 1.9 Form Validation & UX
- [ ] **Client-Side Validation** — Required field indicators, input masks
- [ ] **Server-Side Validation** — Return validation errors to modal without closing
- [ ] **Success Feedback** — Toast notification "Hotel created successfully!"
- [ ] **Duplicate Detection** — Warn if item with same name already exists

#### 1.10 Performance & Polish
- [ ] **Debounced Search** — Already done (500ms), verify it feels right
- [ ] **Optimistic UI** — Immediately show changes, revert if server fails
- [ ] **Skeleton Loading** — Show placeholder cards while loading
- [ ] **Infinite Scroll** — Alternative to pagination (optional)

#### 🎯 Inventory Quick Wins (Recommended Order)

These items provide the most user value with least effort:

| Priority | Task | Effort | Impact |
|----------|------|--------|--------|
| 1️⃣ | Edit Modal | 🟢 Low | 🔴 High — Can't modify items without it |
| 2️⃣ | Delete with Confirmation | 🟢 Low | 🔴 High — Can't remove items |
| 3️⃣ | Empty State Message | 🟢 Low | 🟡 Med — Better UX when no results |
| 4️⃣ | Loading Indicator | 🟢 Low | 🟡 Med — Users know something is happening |
| 5️⃣ | Success Toast | 🟢 Low | 🟡 Med — Feedback on actions |
| 6️⃣ | Sort By Dropdown | 🟡 Med | 🟡 Med — Users can organize data |
| 7️⃣ | Image Upload | 🟡 Med | 🟡 Med — R2 service exists, just wire it up |
| 8️⃣ | Hover Quick Actions | 🟢 Low | 🟢 Low — Nice polish |
| 9️⃣ | Keyboard Shortcuts | 🟢 Low | 🟢 Low — Power user feature |
| 🔟 | Bulk Operations | 🔴 High | 🟢 Low — Nice to have |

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

### Why This Phase is Critical

The Rate Card is where **data enters the system**. Without it:
- No rates to put in quotes
- No reason to use the software over Excel
- No value proposition

This is the "Input" stage: `Inventory (Setup) → Rate Cards (Input) → Quote Builder (Output)`

### 3.1 Current State

**What Exists:**
```csharp
// Current RateCard.cs - Basic structure
public class RateCard
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int InventoryItemId { get; set; }
    public string Currency { get; set; }
    public ICollection<RateSeason> Seasons { get; set; }
}

public class RateSeason
{
    public int Id { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
    public ICollection<RoomRate> Rates { get; set; }
}

public class RoomRate
{
    public int Id { get; set; }
    public string RoomType { get; set; }  // ❌ Should be FK to RoomType
    public decimal Price { get; set; }     // ❌ Missing Weekend/Weekday split
}
```

**What's Missing:**
- Rate Card list page with CRUD
- The interactive grid editor (core feature)
- Season management UI
- Status workflow (Draft → Active → Archived)
- Validation (no overlapping dates)
- Default meal plan per card
- Weekend/Weekday rate split

### 3.2 Enhanced Entity Schema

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
    public DateOnly ValidFrom { get; set; }
    public DateOnly ValidTo { get; set; }
    
    // Metadata
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public int? CreatedByUserId { get; set; }
    
    // Navigation
    public InventoryItem? InventoryItem { get; set; }
    public MealPlan? DefaultMealPlan { get; set; }
    public ICollection<RateSeason> Seasons { get; set; } = new List<RateSeason>();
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
    
    // Navigation
    public RateCard? RateCard { get; set; }
    public ICollection<RoomRate> Rates { get; set; } = new List<RoomRate>();
}

public class RoomRate
{
    public int Id { get; set; }
    public int RateSeasonId { get; set; }
    public int RoomTypeId { get; set; }         // FK to RoomType (not string!)
    public int? MealPlanId { get; set; }        // Override per rate (optional)
    
    // Pricing
    public decimal WeekdayRate { get; set; }
    public decimal? WeekendRate { get; set; }   // Null = same as weekday
    
    // Navigation
    public RateSeason? Season { get; set; }
    public RoomType? RoomType { get; set; }
    public MealPlan? MealPlan { get; set; }
}
```

### 3.3 Rate Card List View

**URL:** `/RateCard`

```
┌──────────────────────────────────────────────────────────────────┐
│  Rate Cards                                    [+ New Rate Card] │
├──────────────────────────────────────────────────────────────────┤
│  Filter: [All Hotels ▼]  [All Status ▼]  [Search_____________]  │
├──────────────────────────────────────────────────────────────────┤
│                                                                   │
│  ┌─────────────────────────────────────────────────────────────┐ │
│  │ Name              │ Hotel          │ Period      │ Status   │ │
│  ├───────────────────┼────────────────┼─────────────┼──────────┤ │
│  │ Summer 2025 Promo │ Grand Makkah   │ Jun-Aug '25 │ 🟢 Active│ │
│  │ Ramadan Package   │ Pullman ZamZam │ Mar '25     │ 🟡 Draft │ │
│  │ Winter 2024       │ Hilton Madinah │ Dec-Feb '24 │ ⚫ Archived│ │
│  └───────────────────┴────────────────┴─────────────┴──────────┘ │
│                                                                   │
│  Actions: [Edit] [Duplicate] [Generate Quote] [Archive]          │
└──────────────────────────────────────────────────────────────────┘
```

### 3.4 The Rate Grid Editor (Core Feature)

**URL:** `/RateCard/Edit/{id}`

```
┌──────────────────────────────────────────────────────────────────┐
│  ← Back    Summer 2025 Promo          [Save Draft] [Activate]   │
│            Grand Makkah Hotel • SAR                              │
├──────────────────────────────────────────────────────────────────┤
│                                                                   │
│  Default Meal Plan: [Bed & Breakfast ▼]                          │
│                                                                   │
│  ┌─────────────────────────────────────────────────────────────┐ │
│  │         │ Quad Room  │ Triple Room │ Double Room │ Suite    │ │
│  ├─────────┼────────────┼─────────────┼─────────────┼──────────┤ │
│  │Early    │            │             │             │          │ │
│  │Summer   │   [450]    │    [550]    │    [750]    │  [1200]  │ │
│  │01-15 Jun│            │             │             │          │ │
│  ├─────────┼────────────┼─────────────┼─────────────┼──────────┤ │
│  │Mid      │            │             │             │          │ │
│  │Summer   │   [480]    │    [580]    │    [780]    │  [1250]  │ │
│  │16-30 Jun│            │             │             │          │ │
│  ├─────────┼────────────┼─────────────┼─────────────┼──────────┤ │
│  │Peak     │            │             │             │          │ │
│  │Summer   │   [520]    │    [620]    │    [820]    │  [1350]  │ │
│  │01-31 Jul│            │             │             │          │ │
│  └─────────┴────────────┴─────────────┴─────────────┴──────────┘ │
│                                                                   │
│  [+ Add Season]  [+ Add Room Type]                               │
│                                                                   │
│  * All rates per room, per night, in SAR                         │
└──────────────────────────────────────────────────────────────────┘
```

### 3.5 Grid Editor HTMX Behavior

```html
<!-- Each cell auto-saves on blur -->
<input type="number" 
       class="rate-input"
       name="Rates[0].WeekdayRate"
       value="450"
       hx-post="/RateCard/UpdateRate"
       hx-trigger="blur changed"
       hx-vals='{"seasonId": 1, "roomTypeId": 1}'
       hx-swap="none">
```

**Features:**
- [ ] Auto-save on blur (debounced 300ms)
- [ ] Cell validation (numeric, positive, max 2 decimals)
- [ ] Tab navigation (move to next cell)
- [ ] Enter key (move to cell below)
- [ ] Visual feedback on save (brief green flash)
- [ ] Undo last change (Ctrl+Z)
- [ ] Copy row values (select row, paste)

### 3.6 Season Management

**Add Season Modal:**
```
┌────────────────────────────────────────┐
│  Add New Season                    ✕   │
├────────────────────────────────────────┤
│                                        │
│  Season Name: [Peak Summer________]    │
│                                        │
│  Start Date:  [2025-07-01]             │
│  End Date:    [2025-07-31]             │
│                                        │
│  ⚠️ Warning: Overlaps with "Mid Summer" │
│                                        │
├────────────────────────────────────────┤
│              [Cancel]  [Add Season]    │
└────────────────────────────────────────┘
```

**Validation Rules:**
- No overlapping date ranges within same rate card
- End date must be after start date
- Dates must be within contract ValidFrom/ValidTo

### 3.7 Rate Card Events

```csharp
// In AppEvents.cs
public const string RateCard_Created = "ratecard.created";
public const string RateCard_Updated = "ratecard.updated";
public const string RateCard_Activated = "ratecard.activated";
public const string RateCard_Archived = "ratecard.archived";
public const string RateCard_Season_Added = "ratecard.season.added";
public const string RateCard_Season_Removed = "ratecard.season.removed";
public const string RateCard_Rate_Changed = "ratecard.rate.changed";
```

### 3.8 Implementation Checklist

- [ ] **Entities:** Update `RateCard`, `RateSeason`, `RoomRate` schemas
- [ ] **Migration:** Create database migration
- [ ] **Controller:** `RateCardController` with full CRUD
- [ ] **List View:** `Index.cshtml` with filtering
- [ ] **Grid Editor:** `Edit.cshtml` with interactive table
- [ ] **Add Season:** Modal with date validation
- [ ] **Auto-Save:** HTMX endpoint for cell updates
- [ ] **Events:** Configure `RateCardEventConfig.cs`
- [ ] **DTOs:** `RateCardDto`, `RateCardGridDto`, etc.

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
