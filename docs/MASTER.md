# AgencyCardPro — LLM Context

> **What:** B2B rate management and booking system for DMCs (Destination Management Companies) and ground handlers. Replaces Excel with structured rate cards, supplier operations workflow, and professional PDF outputs.

> **Target Market:** Small-medium DMCs (2-15 staff) selling contracted inventory to tour operators offline.

> **Stack:** ASP.NET Core 9.0 + HTMX + Swap.Htmx + SQLite + QuestPDF

> **Icons:** Emoji icons (📊, 📅, 🏨, ⚡, ⚙️) - no icon library

**See also:**
- [PRODUCT.md](./PRODUCT.md) — Full product definition, market positioning, and value propositions
- [ROADMAP.md](./ROADMAP.md) — Development phases and timeline

---

## The Mental Model

```
User Action → Controller fires event → Handlers update partials → One HTTP response → HTMX swaps DOM
```

**This is the core Swap.Htmx pattern:**
- Controllers fire events, they don't know which UI parts update
- Distributed handlers respond, each updating ONE partial
- All updates are batched into a single HTTP response via OOB swaps
- Adding a new UI component = add a handler (no controller changes)

**No useState, no useEffect, no Redux. Just events and handlers.**

---

## Rules

### 1. Server-Driven Architecture (MANDATORY)

**All UI updates flow through the server returning HTML partials.** JavaScript is a **last resort** allowed ONLY for:
- DOM state that cannot round-trip (scroll position, focus)
- Syncing checkbox state before HTMX request
- Third-party integrations (drag-and-drop libraries)
- LocalStorage persistence (collapse states)

**NEVER use JavaScript for:**
- ❌ `fetch()` calls — use `hx-get`/`hx-post` instead
- ❌ DOM manipulation that changes content — return a partial
- ❌ Show/hide logic — use server-rendered conditionals or CSS `<details>`
- ❌ Form validation — use server validation + `.WithValidationErrors()`
- ❌ State management — use `<swap-state>` or hidden inputs
- ❌ Complex click handlers — use `hx-get` to load partials

### 2. SwapController Pattern (REQUIRED)

All controllers inherit from `SwapController`:

```csharp
public class MyController : SwapController
{
    // Full page (boosted nav) - renders with layout
    public IActionResult Index() => SwapView(model);
    
    // Partial view - auto-suppresses layout for HTMX requests
    public IActionResult Grid() => SwapView("_Grid", model);
    
    // Multiple updates via SwapResponseBuilder (ALWAYS use for actions)
    public IActionResult Create(CreateDto dto)
    {
        _service.Create(dto);
        return this.SwapResponse()
            .WithView("_Card", item)
            .WithSuccessToast("Created!")
            .WithTrigger(MyEvents.Item.Created)
            .Build();
    }
}
```

### 3. SwapResponseBuilder API

The central API for all responses. Accumulates updates and renders in one HTTP response:

```csharp
return this.SwapResponse()
    // Main response
    .WithView("_Partial", model)                    // Render partial
    .WithView("_Partial", model, "#target")         // Render to specific target
    
    // Out-of-band swaps (update multiple elements)
    .WithOobSwap("element-id", "_Partial", model)   // OOB swap with default mode
    .WithOobSwap("element-id", "_Partial", model, SwapMode.InnerHTML)
    .WithOobSwap("element-id", "_Partial", model, SwapMode.BeforeEnd)  // Append
    .WithOobSwap("element-id", SwapMode.Delete)     // Delete element
    
    // Events & triggers
    .WithTrigger(MyEvents.Item.Created)             // Fire client event
    .WithTrigger(MyEvents.Item.Created, new { id }) // With data
    
    // Toasts
    .WithSuccessToast("Item created!")
    .WithErrorToast("Something went wrong")
    .WithWarningToast("Check your input")
    
    // Validation
    .WithValidationErrors(ModelState)               // Return validation errors
    
    // Headers
    .WithHxRedirect("/path")                        // Client-side redirect
    .WithHxPushUrl("/path")                         // Push URL to history
    .WithHxRefresh()                                // Full page refresh
    
    .Build();  // Returns IActionResult
```

**SwapMode options:**
- `OuterHTML` — Replace entire element (default)
- `InnerHTML` — Replace inner content only
- `BeforeEnd` — Append to element (infinite scroll)
- `AfterEnd` — Insert after element
- `Delete` — Remove element

### 4. Event-Driven Updates (Distributed Handler Pattern)

**Pattern:** Controllers fire events, handlers update partials. Controllers don't know what updates.

```csharp
// Events/MyEvents.cs - Source-generated constants
[SwapEventSource]
public static partial class MyEvents
{
    public const string Item_Created = "item.created";
    // Generates: MyEvents.Item.Created → "item.created"
}

// Controller fires event - doesn't know which UI parts update
[HttpPost]
public IActionResult Create(CreateDto dto)
{
    var item = _service.Create(dto);
    return this.SwapResponse()
        .WithTrigger(MyEvents.Item.Created, new { item.Id })
        .WithSuccessToast("Created!")
        .Build();
}

// Handler 1: Update list (auto-discovered via [SwapHandler])
[SwapHandler]
public class ListHandler : ISwapEventHandler<ItemCreatedEvent>
{
    public async Task HandleAsync(SwapResponseBuilder response, ItemCreatedEvent evt)
    {
        var items = await _service.GetAllAsync();
        response.WithOobSwap(MyElements.List, "_List", items, SwapMode.InnerHTML);
    }
}

// Handler 2: Update stats widget
[SwapHandler]
public class StatsHandler : ISwapEventHandler<ItemCreatedEvent>
{
    public async Task HandleAsync(SwapResponseBuilder response, ItemCreatedEvent evt)
    {
        var stats = await _service.GetStatsAsync();
        response.WithOobSwap(MyElements.Stats, "_Stats", stats);
    }
}
```

**Why This Works:**
- Adding new UI component = add handler (no controller changes)
- Handlers are testable in isolation
- Zero coupling between handlers
- Scales to 50+ partials without complexity growth

### 5. Event Configuration (Declarative Alternative)

For simpler cases, use `ISwapEventConfig` instead of handlers:

```csharp
public class MyEventConfig : ISwapEventConfig
{
    public void Configure(SwapEvents events)
    {
        events.When(MyEvents.Item.Created)
            .RefreshTarget(MyElements.List, "/My/List");
    }
}
```

### 6. Source-Generated Constants (USE THESE)

Never hardcode strings. Use source generators:

```csharp
// Views - [SwapViewSource] attribute
return PartialView(MyViews.Partials.ItemRow, model);

// Elements - [SwapElementSource] attribute
hx-target="#@MyElements.ItemList"
response.WithOobSwap(MyElements.Grid, "_Grid", items);

// Events - [SwapEventSource] attribute
.WithTrigger(MyEvents.Item.Created)
hx-trigger="@MyEvents.Item.Created from:body"
```

### 7. SwapState (Form State Management)

Complex forms use `SwapState` for automatic hidden field serialization:

```csharp
public class MyFormState : SwapState
{
    public string SelectedIds { get; set; } = "";
    public string Currency { get; set; } = "USD";
    public decimal Markup { get; set; } = 10m;
}
```

```html
<!-- Renders hidden inputs for all properties -->
<swap-state state="Model" id="form-state" />

<!-- Include in requests -->
<button hx-post="/Save" hx-include="#form-state">Save</button>
```

```csharp
// Auto-binds from hidden fields
public IActionResult Save([FromSwapState] MyFormState state)
```

### 8. HTMX Patterns (REQUIRED)

```html
<!-- Server-loaded partials -->
<div id="@MyElements.List" 
     hx-get="/My/List" 
     hx-trigger="load" 
     hx-swap="innerHTML">
    Loading...
</div>

<!-- Event-triggered refresh -->
<div id="@MyElements.List" 
     hx-get="/My/List" 
     hx-trigger="@MyEvents.Item.Changed from:body"
     hx-swap="innerHTML">
</div>

<!-- CSS-only dropdowns (no JS) -->
<details class="dropdown">
    <summary class="btn">Menu ▾</summary>
    <div class="dropdown-menu">...</div>
</details>

<!-- Cascading dropdowns - server-driven -->
<select name="type" 
        hx-get="/My/ChildOptions" 
        hx-target="#child-select" 
        hx-swap="innerHTML">
</select>
<select id="child-select" name="itemId"></select>

<!-- Before-request state sync (when JS is truly needed) -->
<input type="checkbox"
       hx-post="/UpdateConfig"
       hx-include="#form-state"
       hx-on::before-request="document.querySelector('[name=ShowImages]').value = this.checked" />
```

### 9. Partial Views Strategy

Break UI into small, independently refreshable partials:

```
Views/
├── Index.cshtml          # Full page shell
├── _Filters.cshtml       # Filter controls
├── _List.cshtml          # Data list
├── _ListItem.cshtml      # Single row
├── _Modal.cshtml         # Modal container
├── _Pagination.cshtml    # Page controls
└── _Empty.cshtml         # Empty state
```

Each partial should be independently refreshable via HTMX.

### 10. Modal Pattern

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

```html
<!-- Modal partial -->
<div class="modal-backdrop" onclick="if(event.target === this) closeModal(this)">
    <div class="modal-dialog">
        <form hx-post="/My/Save" hx-swap="none">
            ...
        </form>
    </div>
</div>
```

### 11. Form Submissions

```html
<form hx-post="/My/Save" 
      hx-swap="none"
      hx-on::before-request="this.querySelector('button').disabled = true"
      hx-on::after-request="this.querySelector('button').disabled = false">
```

```csharp
public async Task<IActionResult> Save(MyDto dto)
{
    if (!ModelState.IsValid)
        return this.SwapResponse()
            .WithValidationErrors(ModelState)
            .Build();
    
    await _service.SaveAsync(dto);
    
    return this.SwapResponse()
        .WithSuccessToast("Saved!")
        .WithTrigger(MyEvents.Item.Changed)
        .Build();
}
```

### 12. CSS Guidelines

**Use CSS for UI state when possible:**
```css
/* Dropdown via <details> - no JS needed */
details.dropdown > .dropdown-menu { display: none; }
details.dropdown[open] > .dropdown-menu { display: block; }

/* Toggle visibility via class */
.collapsed .content { display: none; }
```

---

## Anti-Patterns to AVOID

| ❌ Don't | ✅ Do Instead |
|----------|---------------|
| `fetch()` in JS | `hx-get`/`hx-post` |
| `onclick="doSomething()"` complex logic | `hx-get` loads partial |
| `document.getElementById().innerHTML = ...` | Return partial from server |
| Client-side templates | Razor partials |
| JS state management | `<swap-state>` or hidden inputs |
| Manual event wiring | `ISwapEventConfig` or `[SwapHandler]` |
| Hardcoded element IDs | Source-generated `[Feature]Elements` |
| Hardcoded view paths | Source-generated `[Feature]Views` |
| Hardcoded event names | Source-generated `[Feature]Events` |
| Controller knows all UI targets | Distributed handlers |

---

## File Organization

```
Modules/[Feature]/
├── Controllers/
│   └── [Feature]Controller.cs      # Inherits SwapController
├── Views/
│   ├── Index.cshtml
│   ├── _*.cshtml                   # Partials (underscore prefix)
│   ├── ViewSources.cs              # [SwapViewSource]
│   └── ElementSources.cs           # [SwapElementSource]
├── Events/
│   ├── [Feature]Events.cs          # [SwapEventSource]
│   ├── [Feature]EventConfig.cs     # ISwapEventConfig
│   └── *Handler.cs                 # [SwapHandler] classes
├── Services/
│   └── [Feature]Service.cs
└── Entities/
    └── [Entity].cs
```

---

## Quick Reference

```
Architecture  → Modular monolith (Modules/ folder)
Controllers   → Inherit SwapController, use SwapResponse()
Views         → Partials prefixed with _, use source-generated constants
Events        → [SwapEventSource] → fire with .WithTrigger()
Handlers      → [SwapHandler] + ISwapEventHandler<T>
State         → <swap-state> + [FromSwapState]
CSS           → wwwroot/css/, prefer CSS for UI state
JS            → wwwroot/js/, LAST RESORT only
```

---

## Development Process

1. **Check [ROADMAP.md](ROADMAP.md)** for current status
2. **Follow [PROJECT_STRUCTURE.md](PROJECT_STRUCTURE.md)** for file locations
3. **Reference [swap.htmx.llms.txt](swap.htmx.llms.txt)** for full API
4. **LLM implements** using these strict guidelines
5. **LLM builds** solution to confirm (does NOT run it)
6. **Dev tests** and confirms
7. **Update ROADMAP.md** when complete
