# AgencyCardPro — Project Structure

> This document describes the application architecture and file organization for LLM context and developer onboarding.

---

## Technology Stack

| Layer | Technology |
|-------|------------|
| Framework | ASP.NET Core 9.0 (MVC) |
| Database | SQLite with Entity Framework Core |
| UI Library | [Swap.Htmx](https://github.com/jdtoon/swap) — HTMX orchestration for ASP.NET Core |
| PDF Generation | PuppeteerSharp (headless Chrome) |
| CSS | Custom CSS (no framework), organized by concern |
| JavaScript | Minimal — HTMX handles most interactivity |

---

## Directory Structure

```
src/
├── Program.cs                    # Application entry point, DI configuration
├── AgencyCardPro.csproj          # Project file with NuGet references
├── appsettings.json              # Production configuration
├── appsettings.Development.json  # Development overrides
├── agencycardpro.db              # SQLite database file (gitignored)
│
├── Controllers/                  # MVC Controllers (inherit SwapController)
│   ├── HomeController.cs         # Dashboard
│   ├── InventoryController.cs    # Hotels, Flights, Excursions CRUD
│   ├── RateCardController.cs     # Rate cards, seasons, rate grid
│   ├── QuoteController.cs        # Quote builder, preview, PDF generation
│   └── SettingsController.cs     # Master data management
│
├── Data/                         # Database layer
│   ├── AppDbContext.cs           # EF Core DbContext with entity configurations
│   ├── PaginatedList.cs          # Pagination helper
│   └── Entities/                 # EF Core entity classes
│       ├── InventoryItem.cs      # Hotels, Flights, Excursions (polymorphic)
│       ├── RateCard.cs           # Contract rate cards with seasons
│       ├── Quote.cs              # Generated quotes
│       ├── Currency.cs           # Currency master data
│       ├── Destination.cs        # Location master data
│       ├── Supplier.cs           # Vendor master data
│       ├── RoomType.cs           # Hotel room types
│       ├── MealPlan.cs           # Meal plan options
│       └── RateCategory.cs       # Non-hotel rate categories (Adult, Child, etc.)
│
├── Domain/                       # Business logic layer (by feature)
│   ├── Inventory/
│   │   ├── InventoryDtos.cs      # Data transfer objects
│   │   └── InventoryService.cs   # Business logic
│   ├── RateCards/
│   │   ├── RateCardDtos.cs
│   │   └── RateCardService.cs
│   ├── Quotes/
│   │   ├── QuoteDtos.cs          # QuoteConfigDto, QuotePdfViewModel
│   │   ├── QuoteService.cs       # Quote generation logic
│   │   └── QuoteBuilderState.cs  # SwapState for builder form
│   └── Settings/
│       ├── SettingsDtos.cs
│       └── SettingsService.cs
│
├── Events/                       # Swap.Htmx event system
│   ├── AppEvents.cs              # Centralized event constants (source-generated)
│   ├── InventoryEventConfig.cs   # Event → handler mappings
│   ├── RateCardEventConfig.cs
│   ├── QuoteEventConfig.cs
│   └── SettingsEventConfig.cs
│
├── Services/                     # Infrastructure services
│   ├── BrowserService.cs         # Puppeteer PDF generation
│   ├── ViewRenderService.cs      # Render Razor views to string (for PDF)
│   ├── CurrencyService.cs        # Currency conversion logic
│   ├── CountryService.cs         # Country data helper
│   └── DemoDataSeeder.cs         # Development seed data
│
├── Infrastructure/               # Cross-cutting concerns
│   └── InvariantDecimalModelBinder.cs  # Decimal parsing for invariant culture
│
├── Views/                        # Razor views
│   ├── _ViewImports.cshtml       # Global using statements, tag helpers
│   ├── _ViewStart.cshtml         # Default layout
│   ├── ViewSources.cs            # View path constants (type-safe)
│   ├── ElementSources.cs         # HTML element ID constants (type-safe)
│   │
│   ├── Shared/
│   │   ├── _Layout.cshtml        # Main layout (sidebar, header)
│   │   └── _Toast.cshtml         # Toast notification partial
│   │
│   ├── Home/
│   │   └── Index.cshtml          # Dashboard
│   │
│   ├── Inventory/
│   │   ├── Index.cshtml          # Inventory list with tabs
│   │   ├── _InventoryGrid.cshtml # Grid partial (HTMX-swapped)
│   │   ├── _InventoryCard.cshtml # Single item card
│   │   └── _InventoryModal.cshtml# Create/Edit modal
│   │
│   ├── RateCard/
│   │   ├── Index.cshtml          # Rate card list
│   │   ├── Edit.cshtml           # Full-page rate card editor
│   │   ├── _RateGrid.cshtml      # Season × Room rate grid
│   │   ├── _SeasonCard.cshtml    # Individual season display
│   │   └── _SeasonModal.cshtml   # Season create/edit modal
│   │
│   ├── Quote/
│   │   ├── Index.cshtml          # Quote list
│   │   ├── Builder.cshtml        # Split-view quote builder
│   │   ├── _QuotePreview.cshtml  # Live preview partial
│   │   ├── _RateCardSelector.cshtml # Multi-select rate card list
│   │   ├── PdfTemplateGrid.cshtml   # PDF template: grid layout
│   │   ├── PdfTemplateList.cshtml   # PDF template: list layout
│   │   └── PdfTemplateCompact.cshtml# PDF template: compact layout
│   │
│   └── Settings/
│       ├── Index.cshtml          # Settings with side navigation
│       ├── _RoomTypes.cshtml     # Room types management
│       ├── _MealPlans.cshtml     # Meal plans management
│       ├── _Currencies.cshtml    # Currencies management
│       ├── _Destinations.cshtml  # Destinations management
│       ├── _Suppliers.cshtml     # Suppliers management
│       └── _RateCategories.cshtml# Rate categories management
│
├── wwwroot/                      # Static files
│   ├── css/
│   │   ├── base.css              # CSS variables, reset, typography
│   │   ├── layout.css            # Sidebar, header, split-view, paper
│   │   ├── components.css        # Buttons, badges, cards, tables
│   │   ├── forms.css             # Form inputs, selects, toggles
│   │   ├── quote-builder.css     # Quote-specific styles
│   │   └── responsive.css        # Mobile breakpoints
│   └── lib/                      # Third-party libraries (via libman)
│
├── Migrations/                   # EF Core migrations
│   ├── [timestamp]_InitialCreate.cs
│   ├── [timestamp]_AddMasterData.cs
│   └── ...
│
└── Generated/                    # Source-generated files (auto)
    └── AppEvents.g.cs            # Generated event classes from AppEvents.cs
```

---

## Key Patterns

### 1. Controller Pattern (SwapController)

All controllers inherit from `SwapController` which provides HTMX-aware response helpers:

```csharp
public class InventoryController : SwapController
{
    // Return a partial view for HTMX swap
    public IActionResult Grid() => SwapView("_InventoryGrid", model);
    
    // Return multiple updates + toast + event trigger
    public IActionResult Create(CreateDto dto)
    {
        // ... save logic ...
        return this.SwapResponse()
            .WithView("_InventoryCard", item)
            .WithSuccessToast("Item created")
            .WithTrigger(AppEvents.Inventory.Item.Created)
            .Build();
    }
}
```

### 2. Event System

Events are defined as constants in `AppEvents.cs` and auto-generate nested classes:

```csharp
// Events/AppEvents.cs
[SwapEventSource]
public static partial class AppEvents
{
    public const string Inventory_Item_Created = "inventory.item.created";
    // Generates: AppEvents.Inventory.Item.Created
}

// Events/InventoryEventConfig.cs
public class InventoryEventConfig : ISwapEventConfig
{
    public void Configure(SwapEvents events)
    {
        events.When(AppEvents.Inventory.Item.Created)
            .RefreshPartial(InventoryElements.Grid, InventoryViews.Grid)
            .SuccessToast("Item created!");
    }
}
```

### 3. SwapState (Form State Management)

Complex forms use `SwapState` for automatic hidden field serialization:

```csharp
// Domain/Quotes/QuoteBuilderState.cs
public class QuoteBuilderState : SwapState
{
    public string RateCardIds { get; set; } = "";
    public string OutputCurrency { get; set; } = "USD";
    public decimal MarkupPercentage { get; set; } = 10m;
    // ... more fields ...
}

// In View:
<swap-state state="Model" id="quote-builder-state" />

// In Controller:
public IActionResult Preview([FromSwapState] QuoteBuilderState state)
```

### 4. View/Element Constants

Type-safe constants for view paths and element IDs:

```csharp
// Views/ViewSources.cs
public static class InventoryViews
{
    public const string Grid = "_InventoryGrid";
    public const string Card = "_InventoryCard";
}

// Views/ElementSources.cs
public static class InventoryElements
{
    public const string Grid = "inventory-grid";
    public const string Modal = "inventory-modal";
}
```

### 5. Domain Organization

Each feature has its own folder in `Domain/` containing:
- `*Dtos.cs` — Data transfer objects (input/output)
- `*Service.cs` — Business logic (injected into controllers)
- `*State.cs` — SwapState classes (if needed)

### 6. CSS Organization

CSS is split by concern, bundled by WebOptimizer:

| File | Purpose |
|------|---------|
| `base.css` | Variables (`--primary`, `--spacing`), reset, typography |
| `layout.css` | Page structure: sidebar, header, split-view, paper preview |
| `components.css` | Reusable: buttons, badges, cards, tables, modals |
| `forms.css` | Inputs, selects, checkboxes, toggles, validation |
| `quote-builder.css` | Quote-specific: rate cards, PDF preview styles |
| `responsive.css` | Mobile breakpoints |

---

## HTMX Patterns Used

### Partial Swaps
```html
<div id="inventory-grid"
     hx-get="/Inventory/Grid"
     hx-trigger="load, inventory.item.created from:body"
     hx-swap="innerHTML">
```

### Include State
```html
<button hx-post="/Quote/Save"
        hx-include="#quote-builder-state"
        hx-swap="none">
    Save
</button>
```

### Event-Driven Refresh
```html
<div hx-get="/Quote/Preview"
     hx-trigger="load, quote.config.changed from:body"
     hx-include="#quote-builder-state">
```

### Before-Request State Sync
```html
<input type="checkbox"
       hx-post="/Quote/UpdateConfig"
       hx-include="#quote-builder-state"
       hx-on::before-request="document.querySelector('[name=ShowImages]').value = this.checked" />
```

---

## Adding New Features

### New Entity
1. Create entity in `Data/Entities/`
2. Add `DbSet<>` to `AppDbContext.cs`
3. Run `dotnet ef migrations add MigrationName`
4. Create DTOs in `Domain/[Feature]/`
5. Create service in `Domain/[Feature]/`

### New Page/Feature
1. Add controller in `Controllers/`
2. Add views in `Views/[Feature]/`
3. Add constants to `ViewSources.cs` and `ElementSources.cs`
4. Add events to `AppEvents.cs`
5. Add event config in `Events/[Feature]EventConfig.cs`
6. Register service in `Program.cs`

### New Master Data
1. Create entity in `Data/Entities/`
2. Add partial view in `Views/Settings/_[Entity].cshtml`
3. Add tab to `Views/Settings/Index.cshtml`
4. Add CRUD methods to `SettingsController.cs`
5. Add events to `AppEvents.cs`

---

## Database

- **Provider:** SQLite (file: `agencycardpro.db`)
- **ORM:** Entity Framework Core 9.0
- **Migrations:** Code-first, stored in `Migrations/`

### Key Relationships
```
InventoryItem (1) ──── (N) RateCard
RateCard (1) ──── (N) RateSeason
RateSeason (1) ──── (N) RoomRate
Quote (N) ──── (N) RateCard (via QuoteRateCard)
```

---

## Running the Application

```bash
cd src
dotnet run
# Opens at http://localhost:5100
```

### First Run
- Database is auto-created via migrations
- Demo data is seeded if empty
- Puppeteer downloads Chrome on first PDF generation (~30-60s)

---

## Related Documentation

- [ROADMAP.md](ROADMAP.md) — Feature status and implementation plan
- [QUOTE_BUILDER.md](QUOTE_BUILDER.md) — Quote builder specification
- [SWAP_HTMX_ARCHITECTURE.md](SWAP_HTMX_ARCHITECTURE.md) — HTMX patterns guide
- [swap.htmx.llms.txt](swap.htmx.llms.txt) — Swap.Htmx library reference
