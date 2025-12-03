# Quick Wins: Immediate Refactoring Opportunities

> **Swap.HTMX Version:** 1.0.1+
> **Applicability:** These patterns are generic and can be applied to any HTMX + ASP.NET Core project.

These are low-effort, high-impact refactors that can be done immediately without changing functionality.

---

## Generic Pattern Reference

Before diving into specific refactors, here are the key Swap.HTMX 1.0.1 features to use:

### Hidden Fields (NEW in 1.0.1)
```html
<!-- Use <swap-hidden> for auto-formatted hidden inputs -->
<swap-hidden name="ValidUntil" value="@Model.ValidUntil" />  <!-- DateTime → yyyy-MM-dd -->
<swap-hidden name="IsActive" value="@Model.IsActive" />      <!-- bool → "true"/"false" -->
<swap-hidden name="Ids" value="@Model.Ids" />                <!-- List → "1,2,3" -->

<!-- Custom date format -->
<swap-hidden name="Created" value="@Model.Created" date-format="yyyy-MM-ddTHH:mm:ss" />
```

### Navigation with Toasts (NEW in 1.0.1)
```csharp
// Instead of Redirect() which loses toasts:
return this.SwapResponse()
    .WithNavigation("/orders")
    .WithCreatedToast("Order", order.Number)
    .Build();
```

---

## 1. Cascading Dropdowns in RateCards ⭐ HIGH IMPACT

### Current (Index.cshtml + rate-cards.js)
```javascript
// Inline script renders server data as JSON
window.itemsByType = @Html.Raw(JsonSerializer.Serialize(itemsByType...));

// External JS rebuilds options
function updateFilterItems(type) {
    var items = itemsByType[type] || [];
    itemSelect.innerHTML = '<option value="">All ' + type + '</option>';
    items.forEach(item => {
        const option = document.createElement('option');
        option.value = item.Id;
        option.textContent = item.Name;
        itemSelect.appendChild(option);
    });
    htmx.trigger(itemSelect.closest('form'), 'submit');
}
```

### Refactored (HTMX)
```html
<!-- Type dropdown triggers item options load -->
<select name="type" id="filter-type-select"
        hx-get="/RateCard/ItemOptions"
        hx-target="#filter-item-select"
        hx-swap="innerHTML"
        hx-trigger="change"
        hx-include="[name='page']">
    <option value="">📦 All Types</option>
    @foreach (InventoryType type in Enum.GetValues(typeof(InventoryType)))
    {
        <option value="@type">@GetTypeIcon(type) @type</option>
    }
</select>

<!-- Item dropdown - options loaded from server -->
<select name="itemId" id="filter-item-select">
    <option value="">Select a type first</option>
</select>
```

```csharp
// New controller action
public IActionResult ItemOptions(InventoryType? type)
{
    if (type == null)
    {
        return Content("<option value=\"\">Select a type first</option>");
    }
    
    var items = _inventoryService.GetItemsByType(type.Value);
    return PartialView("_ItemOptions", new ItemOptionsViewModel 
    { 
        Type = type.Value, 
        Items = items 
    });
}
```

```html
<!-- _ItemOptions.cshtml -->
@model ItemOptionsViewModel
<option value="">All @Model.Type</option>
@foreach (var item in Model.Items)
{
    <option value="@item.Id">@item.Name</option>
}
```

**Removes:** ~40 lines of JavaScript + inline JSON serialization

---

## 2. Permission Toggle in UserModal ⭐ QUICK WIN

### Current
```html
<input type="checkbox" name="IsAdmin" onchange="togglePermissions(this)" />
```
```javascript
function togglePermissions(checkbox) {
    var section = document.getElementById('permissions-section');
    section.classList.toggle('hidden', checkbox.checked);
}
```

### Refactored (Pure CSS)
```html
<input type="checkbox" name="IsAdmin" id="is-admin-checkbox" />
<!-- ... -->
<div id="permissions-section">...</div>
```

```css
/* In your CSS file */
#is-admin-checkbox:checked ~ * #permissions-section,
#is-admin-checkbox:checked + * + * + #permissions-section {
    display: none;
}
```

**Or with HTMX inline (simpler):**
```html
<input type="checkbox" name="IsAdmin"
       hx-on:change="document.getElementById('permissions-section').classList.toggle('hidden', this.checked)" />
```

**Removes:** External JS function, just move to `hx-on` attribute.

---

## 3. Consolidate Modal Close Functions ⭐ DRY

### Current (Multiple identical functions)
```javascript
// clients.js
function closeClientModal() { /* same code */ }
function closeDetailsModal() { /* same code */ }
function closeQuickCreateModal() { /* same code */ }

// email.js
function closeEmailModal() { /* same code */ }
function closeHistoryModal() { /* same code */ }

// audit.js
function closeAuditModal() { /* same code */ }
```

### Refactored (Single global function)
```javascript
// layout.js - one function for all
function closeModal(modalElement) {
    var modal = modalElement || document.querySelector('.modal-backdrop, .modal-overlay');
    if (modal) {
        modal.classList.add('closing');
        setTimeout(() => modal.remove(), 200);
    }
}

// Call from modal backdrop
// onclick="if(event.target === this) closeModal(this)"
```

**Alternative: Self-closing modal pattern in HTML:**
```html
<div class="modal-backdrop" 
     onclick="if(event.target === this) { this.classList.add('closing'); setTimeout(() => this.remove(), 200); }">
```

**Removes:** 5 redundant functions across multiple files.

---

## 4. Tab Switching to HTMX ⭐ MEDIUM IMPACT

### Current (audit.js)
```javascript
function switchAuditTab(tabId, button) {
    document.querySelectorAll('.audit-tab-content').forEach(el => {
        el.style.display = 'none';
        el.classList.remove('active');
    });
    document.querySelectorAll('.audit-tab').forEach(el => {
        el.classList.remove('active');
    });
    document.getElementById('tab-' + tabId).style.display = 'block';
    button.classList.add('active');
}
```

### Refactored (HTMX)
```html
<!-- Tab buttons -->
<div class="audit-tabs" hx-target="#tab-content" hx-swap="innerHTML">
    <button class="audit-tab active" 
            hx-get="/Audit/DataChanges"
            hx-on::after-request="document.querySelectorAll('.audit-tab').forEach(t => t.classList.remove('active')); this.classList.add('active')">
        Data Changes
    </button>
    <button class="audit-tab"
            hx-get="/Audit/LoginHistory"
            hx-on::after-request="document.querySelectorAll('.audit-tab').forEach(t => t.classList.remove('active')); this.classList.add('active')">
        Login History
    </button>
</div>

<!-- Tab content loaded from server -->
<div id="tab-content">
    @* Initial content *@
</div>
```

**Benefits:** 
- Tabs are bookmarkable if you add `hx-push-url`
- Server decides what to render
- Less JS

---

## 5. Quick Create Client → HTMX + Events ⭐ HIGH IMPACT

### Current
```javascript
async function submitQuickCreateClientForm(event) {
    event.preventDefault();
    var response = await fetch(url, { method: 'POST', body: formData });
    var data = await response.json();
    if (data.success) {
        selectClient(data.id, data.name, data.email, data.phone);
        closeQuickCreateModal();
        showToast('Client created', 'success');
    }
}
```

### Refactored

**View (_QuickCreateModal.cshtml):**
```html
<form hx-post="@Url.Action("QuickCreate", "Client")"
      hx-target="#quick-create-modal"
      hx-swap="delete"
      hx-disabled-elt="find button[type='submit']">
    <!-- form fields -->
</form>
```

**Controller:**
```csharp
[HttpPost]
public IActionResult QuickCreate(ClientFormDto dto)
{
    if (!ModelState.IsValid)
        return this.SwapValidationErrors(ModelState)
            .WithView("_QuickCreateModal", dto)
            .Build();
    
    var client = _service.Create(dto);
    
    return this.SwapResponse()
        .WithView("_Empty") // Or don't render anything, hx-swap="delete" removes the modal
        .WithTrigger(ClientEvents.Client.Selected, new { 
            id = client.Id, 
            name = client.Name, 
            email = client.Email, 
            phone = client.Phone 
        })
        .WithCreatedToast("Client", client.Name)
        .Build();
}
```

**Event Handler (new file in Quotes module):**
```csharp
[SwapHandler]
public class ClientSelectedHandler : ISwapEventHandler<ClientSelectedPayload>
{
    public Task HandleAsync(ClientSelectedPayload payload, SwapResponseBuilder builder, CancellationToken ct)
    {
        // This triggers the client badge update
        builder.AlsoUpdate("selected-client-badge", "_SelectedClientBadge", payload);
        return Task.CompletedTask;
    }
}
```

**Or use event configuration:**
```csharp
public class ClientEventConfig : ISwapEventConfiguration
{
    public void Configure(SwapEventBusOptions events)
    {
        events.When(ClientEvents.Client.Selected)
            .RefreshPartial("selected-client-badge", "_SelectedClientBadge", ctx => ctx.Payload);
    }
}
```

**Removes:** Entire `submitQuickCreateClientForm` function and the `selectClient` JS function.

---

## 6. Rate Card Create Modal - Cascading Items ⭐ SAME AS #1

Apply the same HTMX pattern for the create modal's type → items cascade.

---

## 7. Export Dropdown Toggle ⭐ QUICK WIN

### Current
```html
<button onclick="toggleExportDropdown(event)">Export ▾</button>
```
```javascript
function toggleExportDropdown(event) {
    event.stopPropagation();
    var dropdown = document.getElementById('export-dropdown');
    dropdown.style.display = dropdown.style.display === 'none' ? 'block' : 'none';
}
```

### Refactored (CSS Details/Summary or minimal JS)
```html
<details class="dropdown">
    <summary class="btn btn-outline">📤 Export ▾</summary>
    <div class="dropdown-menu">
        <a href="/RateCard/ExportAllCsv">📊 Export All to CSV</a>
        <a href="/RateCard/ExportAll">📁 Export All to JSON</a>
    </div>
</details>
```

```css
details.dropdown {
    position: relative;
    display: inline-block;
}
details.dropdown[open] > .dropdown-menu {
    display: block;
}
.dropdown-menu {
    display: none;
    position: absolute;
    right: 0;
    /* ... styling ... */
}
```

**Removes:** `toggleExportDropdown` function entirely.

---

## 8. Simplify Quote Builder State with swap-hidden ⭐ MEDIUM IMPACT

### Current (Pattern repeated ~15 times)
```html
<input hx-on:change="document.querySelector('[name=ClientName]').value = this.value; htmx.trigger('#quote-preview', 'configChanged')" />
```

### Problem
The view has both visible inputs AND hidden state inputs, requiring JS to sync between them.

### Refactored Options

**Option A: Use `<swap-hidden>` for state fields (Swap.HTMX 1.0.1)**
```html
<!-- Explicit hidden fields with auto-formatting -->
<swap-hidden name="ClientId" value="@Model.ClientId" />
<swap-hidden name="ValidUntil" value="@Model.ValidUntil" />
<swap-hidden name="FilterByTravelDates" value="@Model.FilterByTravelDates" />
<swap-hidden name="RateCardIds" value="@Model.RateCardIds" />

<!-- Visible inputs trigger preview directly -->
<input name="ClientName" value="@Model.ClientName"
       hx-get="/Quote/Preview"
       hx-target="#quote-preview"
       hx-trigger="change, keyup changed delay:500ms"
       hx-include="[name='ClientId'], [name='ValidUntil'], [name='RateCardIds']" />
```

**Option B: Use `<swap-state>` for complex state**
```html
<swap-state state="Model" id="quote-builder-state" />

<input name="ClientName" 
       hx-get="/Quote/Preview"
       hx-target="#quote-preview"
       hx-trigger="change, keyup changed delay:500ms"
       hx-include="#quote-builder-state" />
```

**Key Insight:** The inputs should BE the state source, not sync to hidden copies.

### When to Use Which
| Approach | Use When |
|----------|----------|
| `<swap-hidden>` | Simple values, custom formatting needs, no state class |
| `<swap-state>` | Complex multi-property state, need change tracking, OOB sync |
| Direct inputs | Input values ARE the state (no hidden fields needed) |

---

## Implementation Order

1. **Day 1:** #2 (Permission toggle), #3 (Modal consolidation), #7 (Export dropdown)
2. **Day 2:** #1 (Cascading dropdowns), #6 (Create modal cascade)
3. **Day 3:** #4 (Tab switching)
4. **Day 4-5:** #5 (Quick create events), #8 (Quote builder simplification)

---

## Files to Modify

| File | Changes |
|------|---------|
| `RateCards/Views/Index.cshtml` | Remove inline JSON, update selects |
| `RateCards/Controllers/RateCardController.cs` | Add `ItemOptions` action |
| `Settings/Views/_UserModal.cshtml` | Change permission toggle |
| `wwwroot/js/rate-cards.js` | Remove cascading dropdown functions |
| `wwwroot/js/settings.js` | Remove `togglePermissions` |
| `wwwroot/js/clients.js` | Remove modal close functions |
| `wwwroot/js/email.js` | Remove modal close functions |
| `wwwroot/js/audit.js` | Remove tab/modal functions |
| `wwwroot/js/layout.js` | Add consolidated `closeModal` |
| `Audit/Views/Index.cshtml` | Convert tabs to HTMX |
| `Clients/Views/_QuickCreateModal.cshtml` | Convert to HTMX form |
| `Clients/Controllers/ClientController.cs` | Return SwapResponse |
| `Clients/Events/` | Add `ClientSelectedPayload` |

---

## Validation Checklist

After each refactor:
- [ ] Feature works exactly as before
- [ ] No JavaScript console errors
- [ ] HTMX requests show in Network tab
- [ ] Toasts still appear
- [ ] Modal animations still work
- [ ] Keyboard shortcuts still work (Escape to close)
