# JavaScript to Server-Driven UI Refactoring Strategy

> **Purpose:** A replicable formula for identifying and refactoring vanilla JavaScript patterns to a server-driven HTMX approach.
> **Goal:** Simplicity through server-driven UI orchestration.
> **Compatible with:** Swap.HTMX v1.0.1+ / HTMX 2.x / ASP.NET Core

---

## Executive Summary

This strategy document provides a **generic, reusable framework** for analyzing any web application and systematically reducing client-side JavaScript by leveraging server-driven patterns with HTMX and Swap.HTMX.

### The Server-Driven Philosophy
1. **Server owns the UI state** - partials render based on server state
2. **Events orchestrate updates** - events trigger multi-component refreshes
3. **Minimal client-side logic** - only for things browsers can't do server-side

### Key Swap.HTMX v1.0.1 Features Used
- **`<swap-hidden>`** - Hidden fields with auto-formatting (DateTime, bool, collections)
- **`.WithNavigation()`** - SPA-style navigation preserving toasts/triggers
- **`<swap-state>`** - Server-side state management (use `<swap-hidden>` for simpler cases)
- **Distributed Handlers** - Decoupled event-driven UI updates

---

## How to Use This Strategy (Generic)

This strategy can be applied to ANY HTMX + ASP.NET Core application:

### Step 1: Audit Your JavaScript
1. Search for `<script>` tags in `.cshtml` files
2. Search for `onclick`, `onchange`, `oninput` handlers
3. Search for `hx-on:*` attributes with JavaScript
4. List all external `.js` files
5. Count lines and categorize by functionality

### Step 2: Classify Each Pattern
Use the **Pattern Classification System** below to categorize each JS block:
- **Category A:** Keep (browser-only APIs)
- **Category B:** Refactor (server can handle)
- **Category C:** Enhancement opportunity (complex but common)

### Step 3: Prioritize by Impact
Use the **Priority Matrix** to rank refactoring tasks by effort vs impact.

### Step 4: Apply the Formula
Use the **Implementation Formula** decision tree for each pattern.

---

## Pattern Classification System

### Category A: ✅ **KEEP AS-IS** (Browser-Only Capabilities)
JavaScript that MUST remain because it requires browser APIs:

| Pattern | Example | Reason |
|---------|---------|--------|
| Clipboard API | `copyToClipboard()` | Browser security model |
| File Downloads | PDF preview form submission | `window.open()` / form target |
| LocalStorage | Collapse state persistence | Client-side preference |
| Drag & Drop | Sortable items | HTML5 DnD API |
| Keyboard Shortcuts | `Ctrl++` zoom, `G+R` navigation | `keydown` events |
| Password Visibility | `togglePassword()` | Instant UI, no server needed |
| Window/Viewport | Zoom calculations, responsive sidebar | `window.innerWidth` |

**Action:** Keep but potentially consolidate into a single `app.js`.

---

### Category B: 🔄 **REFACTOR TO HTMX** (Server Can Handle)
JavaScript that duplicates what HTMX + Swap.HTMX already provides:

#### B1: Modal Close Patterns
**Current:** Multiple functions like `closeClientModal()`, `closeEmailModal()`, `closeAuditModal()`:
```javascript
function closeClientModal() {
    var modal = document.querySelector('.modal-backdrop');
    if (modal) {
        modal.classList.add('closing');
        setTimeout(() => modal.remove(), 200);
    }
}
```

**Refactor:** Create a single reusable pattern:
```html
<!-- On modal backdrop -->
<div class="modal-backdrop" 
     onclick="if(event.target === this) htmx.trigger(this, 'closeModal')"
     hx-on:closeModal="this.classList.add('closing'); setTimeout(() => this.remove(), 200)">
```
Or use a Swap.HTMX modal component with standard close behavior.

---

#### B2: Form Submission with Custom Fetch
**Current:** `submitQuickCreateClientForm()` uses `fetch()` then manually selects client:
```javascript
async function submitQuickCreateClientForm(event) {
    event.preventDefault();
    var response = await fetch(url, { method: 'POST', body: formData });
    var data = await response.json();
    if (data.success) {
        selectClient(data.id, data.name, data.email, data.phone);
        closeQuickCreateModal();
    }
}
```

**Refactor:** Use HTMX with `HX-Trigger` response header:
```html
<form hx-post="/Client/QuickCreate"
      hx-target="#modal-container"
      hx-swap="innerHTML">
```

Controller returns:
```csharp
return this.SwapResponse()
    .WithView("_Empty")  // Or closes modal
    .WithTrigger(ClientEvents.Client.Selected, new { id, name, email, phone })
    .WithSuccessToast("Client created")
    .Build();
```

Client selector listens to event:
```csharp
// In ISwapEventConfiguration
events.When(ClientEvents.Client.Selected)
    .RefreshPartial("selected-client-badge", "_SelectedClientBadge", ctx => ctx.Payload);
```

---

#### B3: State Management with Hidden Fields
**Current:** Pattern of syncing hidden inputs before requests:
```html
<button hx-on::before-request="
    document.querySelector('[name=Search]').value = document.getElementById('search-input').value;
    document.querySelector('[name=Page]').value = '1';">
```

**Refactor Options:**

1. **Simple hidden fields** - Use `<swap-hidden>` tag helper (v1.0.1):
```html
<!-- Auto-formats: DateTime → yyyy-MM-dd, bool → lowercase, collections → CSV -->
<swap-hidden name="Page" value="@Model.Page" />
<swap-hidden name="Search" value="@Model.Search" />
<swap-hidden name="ValidUntil" value="@Model.ValidUntil" />

<!-- Include in HTMX requests -->
<button hx-get="/Search" hx-include="[name='Page'], [name='Search']">
```

2. **Complex state** - Use `<swap-state>` for strongly-typed state containers:
```html
<swap-state state="Model.State" />
<button hx-get="/Search" hx-include="#my-state">
```

**When to use which:**
- `<swap-hidden>` - Simple values, no state class needed, auto-formatting
- `<swap-state>` - Complex multi-property state, change tracking, OOB sync

---

#### B4: Cascading Dropdowns
**Current:** JavaScript renders JSON data inline, then JS updates options:
```javascript
window.itemsByType = @Html.Raw(JsonSerializer.Serialize(itemsByType));
function updateFilterItems(type) {
    var items = itemsByType[type] || [];
    itemSelect.innerHTML = items.map(i => `<option value="${i.Id}">${i.Name}</option>`).join('');
}
```

**Refactor:** Load options from server partial:
```html
<select id="type-select"
        hx-get="/RateCard/ItemOptions"
        hx-target="#item-select"
        hx-swap="innerHTML"
        hx-trigger="change"
        hx-include="this">
</select>

<select id="item-select">
    <option>Select type first</option>
</select>
```

Controller returns just the `<option>` elements:
```csharp
public IActionResult ItemOptions(InventoryType? type)
{
    var items = _service.GetItemsByType(type);
    return PartialView("_ItemOptions", items);
}
```

---

#### B5: Toggle Visibility Patterns
**Current:** JavaScript shows/hides sections:
```javascript
function togglePermissions(checkbox) {
    var section = document.getElementById('permissions-section');
    section.classList.toggle('hidden', checkbox.checked);
}
```

**Refactor Options:**

1. **CSS-only** (if adjacent):
```css
input[name="IsAdmin"]:checked ~ #permissions-section { display: none; }
```

2. **HTMX swap** (if needs server logic):
```html
<input type="checkbox" name="IsAdmin"
       hx-get="/Settings/PermissionsSection"
       hx-target="#permissions-section"
       hx-swap="outerHTML"
       hx-include="this" />
```

3. **Inline HTMX** (simplest):
```html
<input type="checkbox" 
       hx-on:change="document.getElementById('permissions-section').classList.toggle('hidden', this.checked)" />
```

---

#### B6: Tab Switching
**Current:**
```javascript
function switchAuditTab(tabId, button) {
    document.querySelectorAll('.audit-tab-content').forEach(el => el.style.display = 'none');
    document.getElementById('tab-' + tabId).style.display = 'block';
    // ...
}
```

**Refactor:** Use HTMX tab pattern:
```html
<button class="audit-tab"
        hx-get="/Audit/Tab/changes"
        hx-target="#tab-content"
        hx-swap="innerHTML"
        hx-push-url="false">
    Data Changes
</button>
```

Tab content loads from server, making it bookmarkable and reducing JS.

---

#### B7: Live Preview Updates
**Current:** Pattern of debounced input → trigger HTMX:
```html
<input hx-on:change="document.querySelector('[name=ClientName]').value = this.value; 
                      htmx.trigger('#quote-preview', 'configChanged')"
       hx-on:keyup="clearTimeout(window._debounce); 
                    window._debounce = setTimeout(() => { ... }, 500)" />
```

**Refactor:** Use HTMX directly with `hx-trigger="input changed delay:500ms"`:
```html
<input name="ClientName"
       hx-get="/Quote/Preview"
       hx-target="#quote-preview"
       hx-trigger="input changed delay:500ms"
       hx-include="#quote-builder-state" />
```

No manual state sync needed - input IS the value.

---

### Category C: 🆕 **NEEDS SWAP.HTMX ENHANCEMENT**
Patterns that work but could benefit from library-level support:

#### C1: Client Selector Dropdown
Complex pattern with:
- Focus/blur handlers to show/hide
- Click-outside to close
- Search with HTMX results
- Select action populates multiple fields

**Potential Enhancement:** `<swap-autocomplete>` component in Swap.HTMX.

---

#### C2: Auto-Save Draft
Current: Polling interval checks state hash, POSTs if changed.

**Potential Enhancement:** `SwapAutoSave` behavior or attribute:
```html
<form swap-auto-save="/Quote/AutoSave" 
      swap-auto-save-delay="60000"
      swap-auto-save-indicator="#autosave-indicator">
```

---

#### C3: Page Break Indicators (PDF Preview)
DOM measurement for A4 page heights - must be client-side.

**Keep as-is** but consider moving to a dedicated `pdf-preview.js`.

---

## Refactoring Priority Matrix

| Priority | Category | Pattern | Effort | Impact |
|----------|----------|---------|--------|--------|
| 🔴 HIGH | B2 | Quick Create fetch → HTMX | Medium | High - removes async/await pattern |
| 🔴 HIGH | B4 | Cascading dropdowns | Low | High - removes inline JSON |
| 🔴 HIGH | B5 | Toggle visibility | Low | Medium - simplifies interactions |
| 🟡 MED | B1 | Modal close consolidation | Low | Medium - DRY |
| 🟡 MED | B6 | Tab switching | Medium | Medium - server-driven tabs |
| 🟡 MED | B7 | Live preview debounce | Medium | High - cleaner code |
| 🟢 LOW | B3 | State sync cleanup | Low | Medium - uses SwapState properly |

---

## Implementation Formula

### Step 1: Identify the Pattern
Ask these questions:
1. Does this require a browser API? → Keep JS
2. Does this update UI based on server data? → Use HTMX
3. Does this coordinate multiple components? → Use Swap.HTMX events
4. Is this form submission? → Use `hx-post` with response triggers

### Step 2: Choose the Approach
```
IF requires browser API (clipboard, file, window, drag-drop)
  → Keep as minimal JavaScript
  
ELSE IF updates single element from server
  → Use hx-get/hx-post with hx-target
  
ELSE IF updates multiple elements
  → Use SwapResponse.AlsoUpdate() or distributed event handlers
  
ELSE IF show/hide based on local state
  → Use CSS :checked selector if possible, else hx-on:change
  
ELSE IF needs coordination across components
  → Define event, create handlers, use SwapEvent()

ELSE IF redirect after action with toast
  → Use .WithNavigation() instead of Redirect()
```

### Step 2b: Navigation Pattern (v1.0.1)
Use `.WithNavigation()` instead of `Redirect()` to preserve toasts:

```csharp
// ❌ Wrong - toast is lost because redirect discards headers
return Redirect("/orders");

// ✅ Correct - SPA-style navigation preserves toast
return this.SwapResponse()
    .WithNavigation("/orders")
    .WithCreatedToast("Order", order.Number)
    .Build();

// With target for partial page updates
return this.SwapResponse()
    .WithNavigation("/wizard/step2", target: "#wizard-content")
    .WithInfoToast("Step 1 complete!")
    .Build();
```

### Step 3: Refactor Pattern

**Before (JS):**
```javascript
async function saveAndRefresh() {
    const response = await fetch('/save', { method: 'POST', body: data });
    if (response.ok) {
        document.getElementById('list').innerHTML = await fetch('/list').text();
        document.getElementById('stats').innerHTML = await fetch('/stats').text();
        showToast('Saved!');
    }
}
```

**After (Swap.HTMX):**
```csharp
// Controller
[HttpPost]
public IActionResult Save(Model model)
{
    _service.Save(model);
    
    return this.SwapResponse()
        .WithView("_List", _service.GetList())
        .AlsoUpdate("stats", "_Stats", _service.GetStats())
        .WithSavedToast("Item")
        .Build();
}
```
```html
<!-- View -->
<form hx-post="/save" hx-target="#list">
    <button type="submit">Save</button>
</form>
```

---

## Module-Specific Recommendations

### Quotes Module (Highest JS Usage: ~250 lines)
| Pattern | Action |
|---------|--------|
| Rate card checkbox sync | Simplify with proper `hx-include` |
| Client selector dropdown | Consider Swap.HTMX autocomplete |
| Zoom controls | Keep (viewport calculations) |
| Drag-drop sorting | Keep (HTML5 API) |
| Auto-save | Consider library enhancement |
| PDF preview | Keep (window.open pattern) |
| Section collapse | Keep (localStorage preference) |

### RateCards Module (~80 lines)
| Pattern | Action |
|---------|--------|
| Cascading dropdowns | Refactor to HTMX |
| Pagination `setPage()` | Replace with `hx-vals` |
| Export dropdown toggle | CSS or minimal JS |
| Escape key modal close | Consolidate to global handler |

### Clients Module (~50 lines)
| Pattern | Action |
|---------|--------|
| Quick create fetch | Refactor to HTMX + events |
| Modal management | Consolidate |
| Search clear | Keep (simple DOM) |

### Settings Module (~30 lines)
| Pattern | Action |
|---------|--------|
| Permission toggle | CSS `:checked` selector |
| Country search autocomplete | Consider Swap.HTMX component |
| Color preview sync | Keep (instant feedback) |

---

## Files to Consolidate

**Merge into single `app.js`:**
- `auth.js` (just `togglePassword`)
- `branding.js` (just event listener + toggle)

**Keep separate (module-specific):**
- `quote-builder.js` - Complex, module-specific
- `rate-cards.js` - After refactor, may merge
- `settings.js` - After refactor, may merge

**Remove after refactor:**
- `audit.js` - Tab/modal can be HTMX
- `clients.js` - Quick create → HTMX events
- `email.js` - Modal/overlay → HTMX

---

## Swap.HTMX v1.0.1 Features to Leverage

### Already Available
| Feature | Usage | Replaces |
|---------|-------|----------|
| `<swap-hidden>` | Hidden fields with auto-formatting | Manual hidden input rendering |
| `.WithNavigation()` | SPA navigation with toasts | `Redirect()` losing headers |
| `<swap-state>` | Strongly-typed state containers | Manual state sync JS |
| `swap-include-state` | Auto hx-include expansion | Manual hx-include attributes |
| Distributed Handlers | Decoupled UI updates | Fat controllers |

### Potential Future Enhancements
Based on common patterns found in analysis:

1. **`<swap-modal>`** - Standard modal with escape key, backdrop click, animation
2. **`<swap-autocomplete>`** - Search input with dropdown results  
3. **`<swap-tabs>`** - Server-driven tab navigation
4. **`[swap-auto-save]`** - Auto-save behavior for forms

---

## Metrics for Success

Track these to measure refactoring impact:

| Metric | Current | Target |
|--------|---------|--------|
| External JS files | 10 | 3-4 |
| Total JS lines | ~600 | ~200 |
| `fetch()` calls | ~5 | 0 |
| `onclick` handlers | ~50 | ~15 |
| `hx-on:*` with JS | ~30 | ~10 |

---

## Next Steps

1. **Phase 1 (Quick Wins):**
   - Consolidate modal close functions
   - Refactor cascading dropdowns in RateCards
   - Convert permission toggle to CSS

2. **Phase 2 (Medium Effort):**
   - Refactor Quick Create to use events
   - Convert tab switching to HTMX
   - Simplify Quote Builder state sync

3. **Phase 3 (Library Enhancements):**
   - Design autocomplete component for Swap.HTMX
   - Implement standard modal behavior
   - Add auto-save support

---

## Appendix: Full JS Audit

| File | Lines | Keep | Refactor | Notes |
|------|-------|------|----------|-------|
| `layout.js` | 120 | 90% | 10% | Sidebar, shortcuts - mostly keep |
| `quote-builder.js` | 380 | 60% | 40% | Complex but some redundant |
| `rate-cards.js` | 70 | 20% | 80% | Most can be HTMX |
| `settings.js` | 140 | 40% | 60% | Country search, toggles |
| `clients.js` | 80 | 30% | 70% | Quick create → events |
| `email.js` | 100 | 30% | 70% | Overlays → HTMX |
| `audit.js` | 50 | 20% | 80% | Tabs, modal → HTMX |
| `branding.js` | 40 | 60% | 40% | Event listener keep, toggle refactor |
| `auth.js` | 15 | 100% | 0% | Just password toggle |
| `ratecards-import.js` | ~30 | 80% | 20% | File upload - mostly keep |
