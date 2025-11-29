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

The application uses a **modular monolith** architecture. Each feature module is self-contained with its own Entities, Services, Events, Controllers, and Views.

```
src/
├── Program.cs                    # Application entry point, DI configuration
├── AgencyCardPro.csproj          # Project file with NuGet references
├── appsettings.json              # Production configuration
├── appsettings.Development.json  # Development overrides
├── agencycardpro.db              # SQLite database file (gitignored)
│
├── Controllers/                  # Shared/non-module controllers
│   └── HomeController.cs         # Dashboard
│
├── Data/                         # Database layer
│   ├── AppDbContext.cs           # EF Core DbContext (references module entities)
│   └── PaginatedList.cs          # Pagination helper
│
├── Modules/                      # Feature modules (self-contained)
│   │
│   ├── Branding/                 # Agency branding & white-label
│   │   ├── Entities/
│   │   │   └── AgencySettings.cs
│   │   ├── Services/
│   │   │   └── AgencySettingsService.cs
│   │   ├── Events/
│   │   │   ├── BrandingEvents.cs
│   │   │   └── BrandingEventConfig.cs
│   │   ├── Controllers/
│   │   │   └── BrandingController.cs
│   │   ├── Views/
│   │   │   ├── ViewSources.cs
│   │   │   ├── ElementSources.cs
│   │   │   ├── Index.cshtml
│   │   │   └── _*.cshtml         # Partials
│   │   ├── BrandingModule.cs     # DI registration
│   │   └── BrandingViewLocationExpander.cs
│   │
│   ├── Inventory/                # Hotels, Flights, Excursions
│   │   ├── Entities/
│   │   │   └── InventoryItem.cs
│   │   ├── Services/
│   │   │   ├── InventoryDtos.cs
│   │   │   └── InventoryService.cs
│   │   ├── Events/
│   │   │   ├── InventoryEvents.cs
│   │   │   └── InventoryEventConfig.cs
│   │   ├── Controllers/
│   │   │   └── InventoryController.cs
│   │   ├── Views/
│   │   │   ├── ViewSources.cs
│   │   │   ├── ElementSources.cs
│   │   │   ├── Index.cshtml
│   │   │   └── _*.cshtml         # Partials
│   │   ├── InventoryModule.cs
│   │   └── InventoryViewLocationExpander.cs
│   │
│   ├── RateCards/                # Contract rate cards
│   │   ├── Entities/
│   │   │   ├── RateCard.cs
│   │   │   ├── RateSeason.cs
│   │   │   └── RoomRate.cs
│   │   ├── Services/
│   │   │   ├── RateCardDtos.cs
│   │   │   └── RateCardService.cs
│   │   ├── Events/
│   │   │   ├── RateCardEvents.cs
│   │   │   └── RateCardEventConfig.cs
│   │   ├── Controllers/
│   │   │   └── RateCardController.cs
│   │   ├── Views/
│   │   │   ├── ViewSources.cs
│   │   │   ├── ElementSources.cs
│   │   │   ├── Index.cshtml
│   │   │   ├── Edit.cshtml
│   │   │   └── _*.cshtml         # Partials
│   │   ├── RateCardsModule.cs
│   │   └── RateCardsViewLocationExpander.cs
│   │
│   ├── Quotes/                   # Quote builder & PDF generation
│   │   ├── Entities/
│   │   │   └── Quote.cs          # Quote, QuoteRateCard, QuoteLineItem
│   │   ├── Services/
│   │   │   ├── QuoteDtos.cs
│   │   │   ├── QuoteBuilderState.cs
│   │   │   └── QuoteService.cs
│   │   ├── Events/
│   │   │   ├── QuoteEvents.cs
│   │   │   └── QuoteEventConfig.cs
│   │   ├── Controllers/
│   │   │   └── QuoteController.cs
│   │   ├── Views/
│   │   │   ├── ViewSources.cs
│   │   │   ├── ElementSources.cs
│   │   │   ├── Index.cshtml
│   │   │   ├── Builder.cshtml
│   │   │   ├── PdfTemplate*.cshtml
│   │   │   └── _*.cshtml         # Partials
│   │   ├── QuotesModule.cs
│   │   └── QuotesViewLocationExpander.cs
│   │
│   └── Settings/                 # Master data management
│       ├── Entities/
│       │   ├── Currency.cs
│       │   ├── Destination.cs
│       │   ├── Supplier.cs
│       │   ├── RoomType.cs
│       │   ├── MealPlan.cs
│       │   └── RateCategory.cs
│       ├── Services/
│       │   └── SettingsService.cs
│       ├── Events/
│       │   ├── SettingsEvents.cs
│       │   └── SettingsEventConfig.cs
│       ├── Controllers/
│       │   └── SettingsController.cs
│       ├── Views/
│       │   ├── ViewSources.cs
│       │   ├── ElementSources.cs
│       │   ├── Index.cshtml
│       │   └── _*.cshtml         # Partials
│       ├── SettingsModule.cs
│       └── SettingsViewLocationExpander.cs
│
├── Events/                       # Shared events (non-module)
│   └── AppEvents.cs              # Global events only
│
├── Services/                     # Infrastructure services
│   ├── BrowserService.cs         # Puppeteer PDF generation
│   ├── ViewRenderService.cs      # Render Razor views to string
│   ├── CurrencyService.cs        # Currency conversion logic
│   ├── CountryService.cs         # Country data helper
│   ├── PricingService.cs         # Pricing calculations
│   └── DemoDataSeeder.cs         # Development seed data
│
├── Infrastructure/               # Cross-cutting concerns
│   ├── InvariantDecimalModelBinder.cs
│   └── AgencyBrandingFilter.cs   # Injects branding into ViewData
│
├── Views/                        # Shared views only
│   ├── _ViewImports.cshtml       # Global using statements
│   ├── _ViewStart.cshtml         # Default layout
│   ├── ViewSources.cs            # Shared view constants
│   ├── ElementSources.cs         # Shared element constants
│   ├── Shared/
│   │   ├── _Layout.cshtml        # Main layout
│   │   └── _Toast.cshtml         # Toast notification
│   └── Home/
│       └── Index.cshtml          # Dashboard
│
├── wwwroot/                      # Static files
│   ├── css/
│   │   ├── base.css
│   │   ├── layout.css
│   │   ├── components.css
│   │   ├── forms.css
│   │   ├── quote-builder.css
│   │   └── responsive.css
│   └── lib/                      # Third-party (via libman)
│
├── Migrations/                   # EF Core migrations
│
└── Generated/                    # Source-generated files (auto)
    ├── Swap.Htmx.Generators/
    │   ├── *Events.g.cs          # Generated event classes
    │   ├── *Views.g.cs           # Generated view constants
    │   └── *Elements.g.cs        # Generated element constants
    └── Microsoft.CodeAnalysis.Razor.Compiler/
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

Each module defines its own events with prefixed naming. Events auto-generate nested classes:

```csharp
// Modules/Inventory/Events/InventoryEvents.cs
[SwapEventSource]
public static partial class InventoryEvents
{
    public const string Inventory_Item_Created = "inventory.item.created";
    // Generates: InventoryEvents.Inventory.Item.Created
}

// Modules/Inventory/Events/InventoryEventConfig.cs
public class InventoryEventConfig : ISwapEventConfig
{
    public void Configure(SwapEvents events)
    {
        events.When(InventoryEvents.Inventory.Item.Created)
            .RefreshPartial(InventoryElements.Grid, InventoryViews.Grid)
            .SuccessToast("Item created!");
    }
}
```
```

### 3. SwapState (Form State Management)

Complex forms use `SwapState` for automatic hidden field serialization:

```csharp
// Modules/Quotes/Services/QuoteBuilderState.cs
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

Each module defines type-safe constants for view paths and element IDs:

```csharp
// Modules/Inventory/Views/ViewSources.cs
[SwapViewSource]
public static partial class InventoryViews
{
    public const string Index = "Index";
    
    public static class Partials
    {
        public const string Grid = "_InventoryGrid";
        public const string Card = "_InventoryCard";
    }
}

// Modules/Inventory/Views/ElementSources.cs
[SwapElementSource]
public static partial class InventoryElements
{
    public const string Grid = "inventory-grid";
    public const string Modal = "inventory-modal";
}
```

### 5. Module Organization

Each feature module in `Modules/` is self-contained with:

| Folder | Contents |
|--------|----------|
| `Entities/` | EF Core entity classes |
| `Services/` | DTOs, business logic services, SwapState classes |
| `Events/` | Module events + event config |
| `Controllers/` | Module controller(s) |
| `Views/` | Razor views, ViewSources.cs, ElementSources.cs |
| `*Module.cs` | DI registration (`Add[Module]Module()`) |
| `*ViewLocationExpander.cs` | View discovery for module views |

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

### New Module
1. Create folder `Modules/[Feature]/` with subfolders: `Entities/`, `Services/`, `Events/`, `Controllers/`, `Views/`
2. Create entities in `Entities/`
3. Create `[Feature]Events.cs` with `[SwapEventSource]` attribute
4. Create `[Feature]EventConfig.cs` implementing `ISwapEventConfig`
5. Create `ViewSources.cs` and `ElementSources.cs` in `Views/` with source generator attributes
6. Create `[Feature]Module.cs` with `Add[Feature]Module()` extension method
7. Create `[Feature]ViewLocationExpander.cs` for view discovery
8. Add `builder.Services.Add[Feature]Module()` in `Program.cs`
9. Add view location expander in `Program.cs` MVC options
10. Add event config in `Program.cs` Swap.Htmx options
11. Add `<AdditionalFiles Include="Modules\[Feature]\Views\**\*.cshtml" />` if not using wildcard

### New Entity in Existing Module
1. Create entity in `Modules/[Feature]/Entities/`
2. Add `DbSet<>` to `AppDbContext.cs` with using alias if needed
3. Run `dotnet ef migrations add MigrationName`
4. Create DTOs in `Modules/[Feature]/Services/`

### New Page in Existing Module
1. Add action to module's controller
2. Add view in `Modules/[Feature]/Views/`
3. Add constants to module's `ViewSources.cs` and `ElementSources.cs`
4. Add events to module's `[Feature]Events.cs` if needed
5. Update module's `[Feature]EventConfig.cs` if needed

### New Master Data
1. Create entity in `Modules/Settings/Entities/`
2. Add partial view in `Modules/Settings/Views/_[Entity].cshtml`
3. Add tab to `Modules/Settings/Views/Index.cshtml`
4. Add CRUD methods to `Modules/Settings/Controllers/SettingsController.cs`
5. Add events to `Modules/Settings/Events/SettingsEvents.cs`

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
