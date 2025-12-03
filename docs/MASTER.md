# AgencyCardPro — LLM Context

> **What:** Travel agency rate management system. Replaces Excel with structured rate cards and generates professional PDF quotes.

> **Stack:** ASP.NET Core 9.0 + HTMX + Swap.Htmx 1.0.1 + SQLite + PuppeteerSharp (PDF)

> **Icons:** Emoji icons (📊, 📅, 🏨, ⚡, ⚙️) - no icon library

---

## Rules

### 1. Server-Driven Architecture (MANDATORY)

**All UI updates flow through the server returning HTML partials.** JavaScript is allowed ONLY for:
- DOM state that cannot round-trip (e.g., scroll position, focus)
- Syncing checkbox state before HTMX request
- Third-party integrations (PDF preview, drag-and-drop)
- LocalStorage persistence (collapse states)

**NEVER use JavaScript for:**
- ❌ `fetch()` calls - use `hx-get`/`hx-post` instead
- ❌ DOM manipulation that changes content - return a partial
- ❌ Show/hide logic - use server-rendered conditionals or CSS `<details>`
- ❌ Form validation - use server validation + `<swap-validation>`
- ❌ State management - use `<swap-state>` or hidden inputs

### 2. Swap.Htmx Patterns (REQUIRED)

See [swap.htmx.llms.txt](swap.htmx.llms.txt) for full API.

**Controllers:**
```csharp
public class MyController : SwapController  // Always inherit
{
    // Full page (boosted nav)
    public IActionResult Index() => SwapView(model);
    
    // Partial updates - ALWAYS use SwapResponse builder
    public IActionResult GetPartial() => SwapResponse()
        .WithView("_Partial", model)
        .WithTrigger(MyEvents.Something.Changed)  // Source-generated
        .WithSuccessToast("Done!")
        .Build();
}
```

**Source-Generated Constants (USE THESE):**
```csharp
// Views - auto-generated from [SwapViewSource] attribute
return PartialView(MyViews.Partials.ItemRow, model);

// Elements - auto-generated from [SwapElementSource] attribute  
hx-target="#@MyElements.ItemList"

// Events - auto-generated from [SwapEventSource] attribute
.WithTrigger(MyEvents.Item.Created)
hx-trigger="@MyEvents.Item.Created from:body"
```

**Event-Driven Refreshes:**
```csharp
// In EventConfig - declarative refresh rules
public class MyEventConfig : ISwapEventConfiguration
{
    public void Configure(SwapEventBusOptions events)
    {
        events.When(MyEvents.Item.Created)
            .RefreshTarget(MyElements.ItemList, "/My/List");
    }
}
```

### 3. HTMX Patterns (REQUIRED)

See [htmx.llms.txt](htmx.llms.txt) for attribute reference.

**Always prefer:**
```html
<!-- Server-loaded partials -->
<div hx-get="/My/Partial" hx-trigger="load" hx-swap="innerHTML">
    Loading...
</div>

<!-- Event-triggered refresh -->
<div hx-get="/My/List" 
     hx-trigger="@MyEvents.Item.Changed from:body"
     hx-swap="innerHTML">
</div>

<!-- Inline handlers for simple state sync -->
<input hx-on:change="document.querySelector('[name=X]').value = this.value; 
                     htmx.trigger('#preview', 'configChanged')" />

<!-- CSS-only dropdowns (no JS) -->
<details class="dropdown">
    <summary class="btn">Menu ▾</summary>
    <div class="dropdown-menu">...</div>
</details>
```

**Cascading dropdowns - ALWAYS server-driven:**
```html
<!-- Parent dropdown triggers server reload of child options -->
<select name="type" 
        hx-get="/My/ChildOptions" 
        hx-target="#child-select" 
        hx-swap="innerHTML">
</select>
<select id="child-select" name="itemId">
    <!-- Options loaded from server partial -->
</select>
```

### 4. Partial Views Strategy

**Break UI into small, reloadable partials:**
```
Views/
├── Index.cshtml          # Full page shell
├── _Filters.cshtml       # Filter controls (reload on reset)
├── _List.cshtml          # Data list (reload on filter/CRUD)
├── _ListItem.cshtml      # Single row (reload on edit)
├── _Modal.cshtml         # Modal container
├── _Pagination.cshtml    # Page controls
└── _Empty.cshtml         # Empty state
```

**Each partial should be independently refreshable via HTMX.**

### 5. Modal Pattern

```html
<!-- Modal container in layout -->
<div id="modal-container"></div>

<!-- Trigger loads modal partial -->
<button hx-get="/My/EditModal/5" 
        hx-target="#modal-container" 
        hx-swap="innerHTML">
    Edit
</button>

<!-- Modal partial uses standard structure -->
<div class="modal-backdrop" onclick="if(event.target === this) closeModal(this)">
    <div class="modal-dialog">
        <form hx-post="/My/Save" hx-swap="none">
            ...
        </form>
    </div>
</div>
```

### 6. Form Submissions

**Always use HTMX for forms:**
```html
<form hx-post="/My/Save" 
      hx-swap="none"
      hx-on::before-request="this.querySelector('button').disabled = true"
      hx-on::after-request="this.querySelector('button').disabled = false">
```

**Controller returns toast + event:**
```csharp
public async Task<IActionResult> Save(MyDto dto)
{
    await _service.SaveAsync(dto);
    
    return SwapResponse()
        .WithSuccessToast("Saved!")
        .WithTrigger(MyEvents.Item.Changed)
        .Build();
}
```

### 7. File Organization

```
Modules/[Feature]/
├── Controllers/
│   └── [Feature]Controller.cs
├── Views/
│   ├── Index.cshtml
│   ├── _*.cshtml              # Partials (underscore prefix)
│   ├── ViewSources.cs         # [SwapViewSource] constants
│   └── ElementSources.cs      # [SwapElementSource] constants
├── Events/
│   ├── [Feature]Events.cs     # [SwapEventSource] constants
│   └── [Feature]EventConfig.cs
├── Services/
│   └── [Feature]Service.cs
└── Entities/
    └── [Entity].cs
```

### 8. CSS Guidelines

**Use CSS for UI state when possible:**
```css
/* Dropdown via <details> */
details.dropdown > .dropdown-menu { display: none; }
details.dropdown[open] > .dropdown-menu { display: block; }

/* Toggle visibility via class */
.collapsed .config-section-content { display: none; }
```

**Close dropdowns on outside click (layout.js):**
```javascript
document.addEventListener('click', function(e) {
    if (!e.target.closest('details.dropdown')) {
        document.querySelectorAll('details.dropdown[open]').forEach(d => d.removeAttribute('open'));
    }
});
```

---

## Anti-Patterns to AVOID

| ❌ Don't | ✅ Do Instead |
|----------|---------------|
| `fetch()` in JS | `hx-get`/`hx-post` |
| `onclick="doSomething()"` complex logic | `hx-get` loads partial OR `hx-on:click` inline |
| `document.getElementById().innerHTML = ...` | Return partial from server |
| Client-side templates | Razor partials |
| JS state management | `<swap-state>` or hidden inputs |
| Manual event wiring | `ISwapEventConfiguration` |
| Hardcoded element IDs | Source-generated `[Feature]Elements` |
| Hardcoded view paths | Source-generated `[Feature]Views` |
| Hardcoded event names | Source-generated `[Feature]Events` |

---

## Development Process

1. **Check [ROADMAP.md](ROADMAP.md)** for current status
2. **Follow [PROJECT_STRUCTURE.md](PROJECT_STRUCTURE.md)** for file locations
3. **LLM implements** using these strict guidelines
4. **LLM builds** solution to confirm (does NOT run it)
5. **Dev tests** and confirms
6. **Update ROADMAP.md** when complete

---

## Quick Reference

```
Architecture  → Modular monolith (Modules/ folder)
Controllers   → Modules/[Feature]/Controllers/ (inherit SwapController)
Views         → Modules/[Feature]/Views/ (partials prefixed with _)
Entities      → Modules/[Feature]/Entities/
Services      → Modules/[Feature]/Services/
Events        → Modules/[Feature]/Events/ ([Feature]Events.cs + [Feature]EventConfig.cs)
Shared        → Views/Shared/, Services/, Infrastructure/
CSS           → wwwroot/css/ (base, layout, components, forms)
JS            → wwwroot/js/ (minimal, layout.js for global handlers)
```
