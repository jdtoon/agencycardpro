# AgencyCardPro — Project Structure

> This document describes the application architecture and file organization for LLM context and developer onboarding.

---

## Technology Stack

| Layer | Technology |
|-------|------------|
| Framework | ASP.NET Core 9.0 (MVC) |
| Database | SQLite with Entity Framework Core |
| UI Library | [Swap.Htmx](https://github.com/jdtoon/swap) — Event-driven HTMX orchestration for ASP.NET Core |
| PDF Generation | PuppeteerSharp (headless Chrome) |
| CSS | Custom CSS (no framework), external files only |
| JavaScript | Last resort — HTMX handles interactivity; external files when unavoidable |

---

## Core Architecture: Event-Driven UI

**The Mental Model:**
```
User Action → Controller fires event → Handlers update partials → One HTTP response → HTMX swaps DOM
```

This is the **distributed handler pattern** from Swap.Htmx:
- Controllers fire events and don't know which UI parts update
- Handlers are decoupled, each updating ONE partial
- All updates are batched into a single HTTP response via OOB swaps
- Adding a new UI component = add a handler (no controller changes)

**Why This Works:**
- No useState, no useEffect, no Redux
- Just events and handlers
- 50 partials update in the same ~155ms as 5 partials
- Linear scaling with predictable performance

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
│   ├── AppDbContext.cs           # EF Core DbContext (DbSets, audit tracking)
│   ├── IAuditableEntity.cs       # Interface for audit fields
│   ├── PaginatedList.cs          # Pagination helper
│   ├── Configurations/           # EF Core entity configurations
│   │   ├── ModelBuilderExtensions.cs  # Wires all configurations
│   │   ├── MasterDataConfiguration.cs # RoomType, MealPlan, Currency, etc.
│   │   ├── InventoryConfiguration.cs  # InventoryItem
│   │   ├── RateCardConfiguration.cs   # RateCard, RateSeason, RoomRate
│   │   ├── QuoteConfiguration.cs      # Quote, QuoteLineItem, QuoteRateCard
│   │   ├── ClientConfiguration.cs     # Client
│   │   └── EmailConfiguration.cs      # QuoteEmailLog
│   └── Seeding/                  # Database seed data
│       ├── MasterDataSeeder.cs   # Seeds RoomTypes, MealPlans, Currencies (migrations)
│       └── DemoDataSeeder.cs     # Seeds demo data for development (runtime)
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
│   └── PricingService.cs         # Pricing calculations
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
│   ├── css/                      # All CSS in external files (no inline <style>)
│   │   ├── base.css              # Variables, reset, typography
│   │   ├── layout.css            # Page structure, sidebar, split-view
│   │   ├── components.css        # Buttons, badges, cards, tables, modals
│   │   ├── forms.css             # Inputs, toggles, validation
│   │   ├── quote-builder.css     # Quote-specific styles
│   │   ├── responsive.css        # Mobile breakpoints
│   │   ├── auth.css              # Auth page styles
│   │   ├── dashboard.css         # Dashboard styles
│   │   ├── shortcuts.css         # Keyboard shortcuts modal
│   │   ├── users.css             # User management styles
│   │   └── branding.css          # Agency settings form
│   ├── js/                       # JavaScript (only when HTMX can't handle it)
│   │   ├── layout.js             # Sidebar toggle, keyboard shortcuts
│   │   ├── rate-cards.js         # Filter dropdowns, modal handlers
│   │   ├── settings.js           # Country search, permissions toggle
│   │   ├── quote-builder.js      # Drag/drop, zoom, auto-save
│   │   └── branding.js           # Theme reload on save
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

### 1. SwapController Pattern

All controllers inherit from `SwapController` which provides HTMX-aware response helpers:

```csharp
public class InventoryController : SwapController
{
    // Full page (boosted nav) - uses layout
    public IActionResult Index() => SwapView(model);
    
    // Partial view for HTMX swap - auto-suppresses layout
    public IActionResult Grid() => SwapView("_InventoryGrid", model);
    
    // Multiple updates + toast + event trigger via SwapResponseBuilder
    public IActionResult Create(CreateDto dto)
    {
        // ... save logic ...
        return this.SwapResponse()
            .WithView("_InventoryCard", item)
            .WithSuccessToast("Item created")
            .WithTrigger(InventoryEvents.Inventory.Item.Created)
            .Build();
    }
}
```

**SwapResponseBuilder** accumulates updates and renders them in one response:
- `.WithView()` — Add a partial to render (main or OOB)
- `.WithOobSwap()` — Out-of-band swap to specific target
- `.WithTrigger()` — Fire client-side events
- `.WithSuccessToast()` / `.WithErrorToast()` — Show toast notifications
- `.WithValidationErrors()` — Return validation errors
- `.Build()` — Returns IActionResult

### 2. Event-Driven Architecture (Distributed Handlers)

**Pattern:** Each handler updates ONE partial. Controllers don't know what updates.

```csharp
// Modules/Inventory/Events/InventoryEvents.cs
[SwapEventSource]
public static partial class InventoryEvents
{
    public const string Inventory_Item_Created = "inventory.item.created";
    // Generates: InventoryEvents.Inventory.Item.Created
}

// Controller fires event - doesn't know which UI parts update
[HttpPost]
public IActionResult Create(CreateDto dto)
{
    _service.Create(dto);
    return this.SwapResponse()
        .WithTrigger(InventoryEvents.Inventory.Item.Created)
        .WithSuccessToast("Created!")
        .Build();
}

// Handler 1: Update grid (auto-discovered via [SwapHandler])
[SwapHandler]
public class InventoryGridHandler : ISwapEventHandler<InventoryItemCreatedEvent>
{
    public async Task HandleAsync(SwapResponseBuilder response, InventoryItemCreatedEvent evt)
    {
        var items = await _service.GetAllAsync();
        response.WithOobSwap(InventoryElements.Grid, "_InventoryGrid", items, SwapMode.InnerHTML);
    }
}

// Handler 2: Update stats widget
[SwapHandler]
public class InventoryStatsHandler : ISwapEventHandler<InventoryItemCreatedEvent>
{
    public async Task HandleAsync(SwapResponseBuilder response, InventoryItemCreatedEvent evt)
    {
        var stats = await _service.GetStatsAsync();
        response.WithOobSwap(InventoryElements.Stats, "_InventoryStats", stats);
    }
}
```

### 3. Event Configuration (Declarative Refreshes)

For simpler cases, use `ISwapEventConfig` instead of handlers:

```csharp
// Modules/Inventory/Events/InventoryEventConfig.cs
public class InventoryEventConfig : ISwapEventConfig
{
    public void Configure(SwapEvents events)
    {
        events.When(InventoryEvents.Inventory.Item.Created)
            .RefreshTarget(InventoryElements.Grid, "/Inventory/Grid");
    }
}
```

### 4. SwapState (Form State Management)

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
```

```html
<!-- In View: renders hidden inputs for all state properties -->
<swap-state state="Model" id="quote-builder-state" />

<!-- Include state in HTMX requests -->
<button hx-post="/Quote/Preview" hx-include="#quote-builder-state">Preview</button>
```

```csharp
// In Controller: auto-binds from hidden fields
public IActionResult Preview([FromSwapState] QuoteBuilderState state)
```

### 5. Source-Generated Constants (Type-Safe)

Each module defines type-safe constants using source generators:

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

// Modules/Inventory/Events/InventoryEvents.cs
[SwapEventSource]
public static partial class InventoryEvents
{
    public const string Inventory_Item_Created = "inventory.item.created";
    // Generates: InventoryEvents.Inventory.Item.Created
}
```

**Usage:**
```csharp
// Never hardcode strings - use generated constants
return PartialView(InventoryViews.Partials.Card, model);
response.WithOobSwap(InventoryElements.Grid, InventoryViews.Partials.Grid, items);
response.WithTrigger(InventoryEvents.Inventory.Item.Created);
```

```html
<!-- In views -->
<div id="@InventoryElements.Grid" 
     hx-trigger="@InventoryEvents.Inventory.Item.Created from:body">
</div>
```

### 6. Module Organization

Each feature module in `Modules/` is self-contained with:

| Folder | Contents |
|--------|----------|
| `Entities/` | EF Core entity classes |
| `Services/` | DTOs, business logic services, SwapState classes |
| `Events/` | Module events (`[SwapEventSource]`) + event config (`ISwapEventConfig`) + handlers (`[SwapHandler]`) |
| `Controllers/` | Module controller(s) inheriting `SwapController` |
| `Views/` | Razor views, `ViewSources.cs`, `ElementSources.cs` |
| `*Module.cs` | DI registration (`Add[Module]Module()`) |
| `*ViewLocationExpander.cs` | View discovery for module views |

### 7. Partial Views Strategy

**Break UI into small, independently refreshable partials:**

```
Modules/[Feature]/Views/
├── Index.cshtml          # Full page shell
├── _Filters.cshtml       # Filter controls (reload on reset)
├── _List.cshtml          # Data list (reload on filter/CRUD)
├── _ListItem.cshtml      # Single row (reload on item edit)
├── _Modal.cshtml         # Modal container
├── _Pagination.cshtml    # Page controls
├── _Empty.cshtml         # Empty state
├── ViewSources.cs        # Type-safe view constants
└── ElementSources.cs     # Type-safe element IDs
```

**Each partial should be:**
- Independently refreshable via HTMX
- Targeted by source-generated element ID constant
- Updated via event-driven handlers or direct controller response

### 8. Lean Views — No Inline Scripts or Styles

We follow an **HTMX-first** philosophy: views should be lean HTML with HTMX attributes. JavaScript is a **last resort** because HTMX handles most interactivity declaratively.

**Rules:**

1. **No `<script>` tags in `.cshtml` files** — If JS is truly needed, create a `.js` file in `wwwroot/js/`
2. **No `<style>` tags in `.cshtml` files** — All CSS goes in `wwwroot/css/` files
3. **Prefer HTMX attributes** over JavaScript for: loading content, form submission, event handling, DOM updates
4. **Prefer CSS for UI state** — Use `<details>` for dropdowns, `:checked` for toggles, `[open]` for accordions

**When JavaScript IS acceptable:**
- Complex drag-and-drop interactions
- Client-side calculations (zoom, date math)
- Third-party library initialization
- DOM state that cannot round-trip (scroll position, focus)
- Syncing checkbox state before HTMX request

**Exception:** PDF template views (`Views/Quotes/Templates/*.cshtml`) may contain inline `<style>` because they're rendered standalone and don't load external bundles.

### 9. CSS Organization

All CSS lives in `wwwroot/css/` as separate files, bundled by WebOptimizer:

| File | Purpose |
|------|---------|
| `base.css` | Variables (`--primary`, `--spacing`), reset, typography |
| `layout.css` | Page structure: sidebar, header, split-view, paper preview |
| `components.css` | Reusable: buttons, badges, cards, tables, modals |
| `forms.css` | Inputs, selects, checkboxes, toggles, validation |
| `quote-builder.css` | Quote-specific: rate cards, PDF preview styles |
| `responsive.css` | Mobile breakpoints |

**CSS for UI state (preferred over JS):**
```css
/* Dropdown via <details> - no JS needed */
details.dropdown > .dropdown-menu { display: none; }
details.dropdown[open] > .dropdown-menu { display: block; }

/* Toggle visibility via class */
.collapsed .config-section-content { display: none; }
```

### 10. JavaScript Organization

JavaScript is a **last resort**. When needed, create focused files in `wwwroot/js/`:

| File | Purpose |
|------|---------|  
| `layout.js` | Sidebar toggle, keyboard shortcuts, outside-click handlers |
| `rate-cards.js` | Cascading filter dropdowns, modal escape handlers |
| `settings.js` | Country search autocomplete, permissions toggle |
| `quote-builder.js` | Drag/drop sorting, zoom controls, auto-save, page breaks |

**Bundling:** Both CSS and JS are bundled via WebOptimizer in `Program.cs`.

---

## HTMX Patterns Used

### Server-Loaded Partials
```html
<div id="inventory-grid"
     hx-get="/Inventory/Grid"
     hx-trigger="load"
     hx-swap="innerHTML">
    Loading...
</div>
```

### Event-Driven Refresh
```html
<div id="@InventoryElements.Grid"
     hx-get="/Inventory/Grid"
     hx-trigger="load, @InventoryEvents.Inventory.Item.Created from:body"
     hx-swap="innerHTML">
</div>
```

### Include SwapState in Requests
```html
<button hx-post="/Quote/Save"
        hx-include="#quote-builder-state"
        hx-swap="none">
    Save
</button>
```

### Before-Request State Sync
```html
<input type="checkbox"
       hx-post="/Quote/UpdateConfig"
       hx-include="#quote-builder-state"
       hx-on::before-request="document.querySelector('[name=ShowImages]').value = this.checked" />
```

### Cascading Dropdowns (Server-Driven)
```html
<select name="type" 
        hx-get="/My/ChildOptions" 
        hx-target="#child-select" 
        hx-swap="innerHTML">
</select>
<select id="child-select" name="itemId">
    <!-- Options loaded from server partial -->
</select>
```

### Modal Pattern
```html
<!-- Container in layout -->
<div id="modal-container"></div>

<!-- Trigger loads modal partial -->
<button hx-get="/My/EditModal/5" 
        hx-target="#modal-container" 
        hx-swap="innerHTML">
    Edit
</button>
```

---

## Adding New Features

### New Module Checklist

1. **Create folder structure:**
   ```
   Modules/[Feature]/
   ├── Entities/
   ├── Services/
   ├── Events/
   ├── Controllers/
   └── Views/
   ```

2. **Create entities** in `Entities/`

3. **Create events** in `Events/[Feature]Events.cs`:
   ```csharp
   [SwapEventSource]
   public static partial class [Feature]Events
   {
       public const string [Feature]_Item_Created = "[feature].item.created";
   }
   ```

4. **Create event handlers** in `Events/` (for distributed updates):
   ```csharp
   [SwapHandler]
   public class [Feature]GridHandler : ISwapEventHandler<[Feature]ItemCreatedEvent>
   {
       public async Task HandleAsync(SwapResponseBuilder response, [Feature]ItemCreatedEvent evt)
       {
           response.WithOobSwap([Feature]Elements.Grid, "_Grid", items);
       }
   }
   ```

5. **Create event config** (for simpler declarative refreshes):
   ```csharp
   public class [Feature]EventConfig : ISwapEventConfig
   {
       public void Configure(SwapEvents events)
       {
           events.When([Feature]Events.[Feature].Item.Created)
               .RefreshTarget([Feature]Elements.Grid, "/[Feature]/Grid");
       }
   }
   ```

6. **Create source generators** in `Views/`:
   - `ViewSources.cs` with `[SwapViewSource]` attribute
   - `ElementSources.cs` with `[SwapElementSource]` attribute

7. **Create module registration** in `[Feature]Module.cs`:
   ```csharp
   public static class [Feature]Module
   {
       public static IServiceCollection Add[Feature]Module(this IServiceCollection services)
       {
           services.AddScoped<[Feature]Service>();
           return services;
       }
   }
   ```

8. **Create view location expander** in `[Feature]ViewLocationExpander.cs`

9. **Register in `Program.cs`:**
   ```csharp
   builder.Services.Add[Feature]Module();
   
   // In MVC options
   options.ViewLocationExpanders.Add(new [Feature]ViewLocationExpander());
   
   // In Swap.Htmx options
   options.AddEventConfig<[Feature]EventConfig>();
   ```

10. **Add .csproj entry** (if not using wildcard):
    ```xml
    <AdditionalFiles Include="Modules\[Feature]\Views\**\*.cshtml" />
    ```

### New Entity in Existing Module

1. Create entity in `Modules/[Feature]/Entities/`
2. Add `DbSet<>` to `AppDbContext.cs`
3. Add configuration in `Data/Configurations/[Feature]Configuration.cs`
4. Register configuration in `ModelBuilderExtensions.ApplyAppConfigurations()`
5. Run `dotnet ef migrations add MigrationName`
6. Create DTOs in `Modules/[Feature]/Services/`

### New Page in Existing Module

1. Add action to module's controller (inherit `SwapController`)
2. Add view in `Modules/[Feature]/Views/`
3. Add constants to `ViewSources.cs` and `ElementSources.cs`
4. Add events to `[Feature]Events.cs` if needed
5. Add handlers or update `[Feature]EventConfig.cs` if needed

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

---

## Related Documentation

- [MASTER.md](MASTER.md) — Development rules and Swap.Htmx patterns
- [ROADMAP.md](ROADMAP.md) — Feature status and implementation plan
- [swap.htmx.llms.txt](swap.htmx.llms.txt) — Swap.Htmx library reference
