# Phase 14 — Bulk Operations

> **Status:** 🔲 Planned  
> **Priority:** Medium  
> **Modules:** `src/Modules/Quotes/`, `src/Modules/Bookings/`, `src/Modules/Invoicing/`

## Overview

Add bulk selection and batch actions for quotes, bookings, and invoices. Users should be able to select multiple items and perform actions like status changes, email sending, or deletion in one operation.

## Why This Matters

- **Efficiency**: Process multiple items without repetitive clicking
- **End-of-day workflows**: Mark multiple bookings as confirmed at once
- **Batch invoicing**: Send multiple invoices in one action
- **Cleanup**: Archive or delete old quotes in bulk

---

## Scope

### 14A — Selection Infrastructure

**Goal:** Create a reusable selection pattern for list views.

#### JavaScript Helper

Minimal JS for checkbox state management (server-driven pattern preserved):

```javascript
// wwwroot/js/bulk-select.js
window.BulkSelect = {
    // Track selected IDs per list
    selected: {},
    
    init(listId) {
        this.selected[listId] = new Set();
        this.updateUI(listId);
    },
    
    toggle(listId, id, checkbox) {
        if (checkbox.checked) {
            this.selected[listId].add(id);
        } else {
            this.selected[listId].delete(id);
        }
        this.updateUI(listId);
    },
    
    toggleAll(listId, masterCheckbox) {
        const checkboxes = document.querySelectorAll(`[data-bulk-list="${listId}"] input[type="checkbox"]`);
        checkboxes.forEach(cb => {
            cb.checked = masterCheckbox.checked;
            const id = parseInt(cb.dataset.itemId);
            if (masterCheckbox.checked) {
                this.selected[listId].add(id);
            } else {
                this.selected[listId].delete(id);
            }
        });
        this.updateUI(listId);
    },
    
    updateUI(listId) {
        const count = this.selected[listId]?.size || 0;
        const toolbar = document.querySelector(`[data-bulk-toolbar="${listId}"]`);
        const countEl = toolbar?.querySelector('.selected-count');
        
        if (toolbar) {
            toolbar.classList.toggle('visible', count > 0);
        }
        if (countEl) {
            countEl.textContent = `${count} selected`;
        }
    },
    
    getSelectedIds(listId) {
        return Array.from(this.selected[listId] || []);
    },
    
    clear(listId) {
        this.selected[listId] = new Set();
        document.querySelectorAll(`[data-bulk-list="${listId}"] input[type="checkbox"]`).forEach(cb => {
            cb.checked = false;
        });
        this.updateUI(listId);
    }
};
```

#### Reusable Partial

```html
<!-- Views/Shared/_BulkActionToolbar.cshtml -->
@model BulkActionToolbarViewModel

<div class="bulk-action-toolbar" data-bulk-toolbar="@Model.ListId">
    <span class="selected-count">0 selected</span>
    
    @foreach (var action in Model.Actions)
    {
        <button type="button" 
                class="btn btn-sm @action.CssClass"
                hx-post="@action.Url"
                hx-vals='js:{ids: BulkSelect.getSelectedIds("@Model.ListId")}'
                hx-target="@Model.ListTarget"
                hx-confirm="@action.Confirm"
                @(action.RequireConfirm ? $"hx-confirm=\"{action.Confirm}\"" : "")>
            @action.Icon @action.Label
        </button>
    }
    
    <button type="button" class="btn btn-sm btn-secondary" 
            onclick="BulkSelect.clear('@Model.ListId')">
        Clear Selection
    </button>
</div>
```

```csharp
// Models/BulkActionToolbarViewModel.cs
public class BulkActionToolbarViewModel
{
    public string ListId { get; set; }
    public string ListTarget { get; set; } = "#list-content";
    public List<BulkAction> Actions { get; set; } = new();
}

public class BulkAction
{
    public string Icon { get; set; }
    public string Label { get; set; }
    public string Url { get; set; }
    public string CssClass { get; set; } = "";
    public bool RequireConfirm { get; set; }
    public string Confirm { get; set; }
}
```

---

### 14B — Bulk Quote Actions

**Goal:** Bulk operations for quote list.

#### Quote List with Selection

```html
<!-- Quotes/Index.cshtml -->
<div class="page-header">
    <h1>📋 Quotes</h1>
</div>

<!-- Bulk action toolbar (hidden until selection) -->
<partial name="_BulkActionToolbar" model="new BulkActionToolbarViewModel
{
    ListId = \"quotes\",
    Actions = new List<BulkAction>
    {
        new() { Icon = \"📧\", Label = \"Send Selected\", Url = \"/Quotes/BulkSend\" },
        new() { Icon = \"📋\", Label = \"Duplicate\", Url = \"/Quotes/BulkDuplicate\" },
        new() { Icon = \"🗑️\", Label = \"Delete\", Url = \"/Quotes/BulkDelete\", 
                CssClass = \"btn-danger\", RequireConfirm = true, 
                Confirm = \"Delete selected quotes? This cannot be undone.\" }
    }
}" />

<table class="data-table" data-bulk-list="quotes">
    <thead>
        <tr>
            <th class="checkbox-col">
                <input type="checkbox" onchange="BulkSelect.toggleAll('quotes', this)" />
            </th>
            <th>Reference</th>
            <th>Client</th>
            <th>Total</th>
            <th>Status</th>
            <th>Actions</th>
        </tr>
    </thead>
    <tbody id="quotes-list">
        @foreach (var quote in Model.Quotes)
        {
            <tr id="quote-@quote.Id">
                <td>
                    <input type="checkbox" 
                           data-item-id="@quote.Id"
                           onchange="BulkSelect.toggle('quotes', @quote.Id, this)" />
                </td>
                <td>@quote.Reference</td>
                <td>@quote.ClientName</td>
                <td>@quote.Total.ToString("C")</td>
                <td>@quote.Status</td>
                <td><!-- individual actions --></td>
            </tr>
        }
    </tbody>
</table>

@section Scripts {
    <script src="/js/bulk-select.js"></script>
    <script>BulkSelect.init('quotes');</script>
}
```

#### Bulk Controller Actions

```csharp
// src/Modules/Quotes/Controllers/QuotesController.cs

[HttpPost("BulkSend")]
public async Task<IActionResult> BulkSend([FromBody] BulkActionRequest request)
{
    var results = new List<BulkActionResult>();
    
    foreach (var id in request.Ids)
    {
        try
        {
            await _emailService.SendQuoteAsync(id);
            results.Add(new BulkActionResult { Id = id, Success = true });
        }
        catch (Exception ex)
        {
            results.Add(new BulkActionResult { Id = id, Success = false, Error = ex.Message });
        }
    }
    
    var successCount = results.Count(r => r.Success);
    var failCount = results.Count(r => !r.Success);
    
    return this.SwapResponse()
        .Toast($"Sent {successCount} quote(s). {(failCount > 0 ? $"{failCount} failed." : "")}", 
               failCount > 0 ? ToastType.Warning : ToastType.Success)
        .Build();
}

[HttpPost("BulkDuplicate")]
public async Task<IActionResult> BulkDuplicate([FromBody] BulkActionRequest request)
{
    var duplicated = new List<Quote>();
    
    foreach (var id in request.Ids)
    {
        var newQuote = await _quoteService.DuplicateAsync(id);
        duplicated.Add(newQuote);
    }
    
    return this.SwapResponse()
        .Refresh() // Reload list to show new quotes
        .Toast($"Duplicated {duplicated.Count} quote(s)", ToastType.Success)
        .Build();
}

[HttpPost("BulkDelete")]
[RequirePermission(Permission.DeleteQuotes)]
public async Task<IActionResult> BulkDelete([FromBody] BulkActionRequest request)
{
    await _quoteService.DeleteManyAsync(request.Ids);
    
    // Remove rows from DOM
    var response = this.SwapResponse();
    foreach (var id in request.Ids)
    {
        response.Remove($"#quote-{id}");
    }
    
    return response
        .Toast($"Deleted {request.Ids.Count} quote(s)", ToastType.Success)
        .Build();
}
```

```csharp
// Models/BulkActionRequest.cs
public class BulkActionRequest
{
    public List<int> Ids { get; set; } = new();
}

public class BulkActionResult
{
    public int Id { get; set; }
    public bool Success { get; set; }
    public string Error { get; set; }
}
```

---

### 14C — Bulk Booking Actions

**Goal:** Bulk status changes and email operations for bookings.

#### Booking Bulk Actions

```html
<partial name="_BulkActionToolbar" model="new BulkActionToolbarViewModel
{
    ListId = \"bookings\",
    Actions = new List<BulkAction>
    {
        new() { Icon = \"✅\", Label = \"Mark Confirmed\", Url = \"/Bookings/BulkConfirm\" },
        new() { Icon = \"📧\", Label = \"Send Vouchers\", Url = \"/Bookings/BulkSendVouchers\" },
        new() { Icon = \"🔄\", Label = \"Request Confirmation\", Url = \"/Bookings/BulkRequestConfirmation\" },
        new() { Icon = \"❌\", Label = \"Cancel\", Url = \"/Bookings/BulkCancel\", 
                CssClass = \"btn-danger\", RequireConfirm = true, 
                Confirm = \"Cancel selected bookings?\" }
    }
}" />
```

```csharp
// src/Modules/Bookings/Controllers/BookingsController.cs

[HttpPost("BulkConfirm")]
public async Task<IActionResult> BulkConfirm([FromBody] BulkActionRequest request)
{
    var updated = 0;
    
    foreach (var id in request.Ids)
    {
        var booking = await _bookingService.GetByIdAsync(id);
        if (booking != null && booking.Status != BookingStatus.Confirmed)
        {
            await _bookingService.UpdateStatusAsync(id, BookingStatus.Confirmed);
            updated++;
        }
    }
    
    return this.SwapResponse()
        .Refresh()
        .Toast($"Confirmed {updated} booking(s)", ToastType.Success)
        .Build();
}

[HttpPost("BulkSendVouchers")]
public async Task<IActionResult> BulkSendVouchers([FromBody] BulkActionRequest request)
{
    var results = new List<BulkActionResult>();
    
    foreach (var id in request.Ids)
    {
        try
        {
            await _voucherService.GenerateAndSendAsync(id);
            results.Add(new BulkActionResult { Id = id, Success = true });
        }
        catch (Exception ex)
        {
            results.Add(new BulkActionResult { Id = id, Success = false, Error = ex.Message });
        }
    }
    
    return BuildBulkResultResponse(results, "voucher(s) sent");
}

[HttpPost("BulkRequestConfirmation")]
public async Task<IActionResult> BulkRequestConfirmation([FromBody] BulkActionRequest request)
{
    // Send supplier confirmation request emails for all selected bookings
    var sent = 0;
    
    foreach (var id in request.Ids)
    {
        await _supplierEmailService.SendConfirmationRequestAsync(id);
        sent++;
    }
    
    return this.SwapResponse()
        .Toast($"Sent {sent} confirmation request(s)", ToastType.Success)
        .Build();
}
```

---

### 14D — Bulk Invoice Actions

**Goal:** Batch invoice sending and status updates.

#### Invoice Bulk Actions

```html
<partial name="_BulkActionToolbar" model="new BulkActionToolbarViewModel
{
    ListId = \"invoices\",
    Actions = new List<BulkAction>
    {
        new() { Icon = \"📧\", Label = \"Send Selected\", Url = \"/Invoicing/BulkSend\" },
        new() { Icon = \"✅\", Label = \"Mark Paid\", Url = \"/Invoicing/BulkMarkPaid\" },
        new() { Icon = \"📥\", Label = \"Download PDFs\", Url = \"/Invoicing/BulkDownload\" }
    }
}" />
```

```csharp
// src/Modules/Invoicing/Controllers/InvoicingController.cs

[HttpPost("BulkSend")]
public async Task<IActionResult> BulkSend([FromBody] BulkActionRequest request)
{
    var sent = 0;
    
    foreach (var id in request.Ids)
    {
        try
        {
            await _invoiceEmailService.SendAsync(id);
            await _invoicingService.UpdateStatusAsync(id, InvoiceStatus.Sent);
            sent++;
        }
        catch { /* log and continue */ }
    }
    
    return this.SwapResponse()
        .Refresh()
        .Toast($"Sent {sent} invoice(s)", ToastType.Success)
        .Build();
}

[HttpPost("BulkMarkPaid")]
public async Task<IActionResult> BulkMarkPaid([FromBody] BulkActionRequest request)
{
    foreach (var id in request.Ids)
    {
        await _invoicingService.UpdateStatusAsync(id, InvoiceStatus.Paid);
    }
    
    return this.SwapResponse()
        .Refresh()
        .Toast($"Marked {request.Ids.Count} invoice(s) as paid", ToastType.Success)
        .Build();
}

[HttpGet("BulkDownload")]
public async Task<IActionResult> BulkDownload([FromQuery] List<int> ids)
{
    // Create ZIP file with all PDFs
    using var memoryStream = new MemoryStream();
    using (var archive = new ZipArchive(memoryStream, ZipArchiveMode.Create, true))
    {
        foreach (var id in ids)
        {
            var invoice = await _invoicingService.GetByIdAsync(id);
            var pdfBytes = await _invoicePdfService.GenerateAsync(id);
            
            var entry = archive.CreateEntry($"{invoice.InvoiceNumber}.pdf");
            using var entryStream = entry.Open();
            await entryStream.WriteAsync(pdfBytes);
        }
    }
    
    memoryStream.Position = 0;
    return File(memoryStream.ToArray(), "application/zip", $"invoices-{DateTime.Now:yyyy-MM-dd}.zip");
}
```

---

### 14E — Archive/Restore Pattern

**Goal:** Soft-delete with bulk archive capability.

#### Archive Infrastructure

```csharp
// Add to existing entities
public interface IArchivable
{
    bool IsArchived { get; set; }
    DateTime? ArchivedAt { get; set; }
}

// In Quote.cs, Booking.cs
public class Quote : IAuditableEntity, IArchivable
{
    // ... existing properties
    public bool IsArchived { get; set; }
    public DateTime? ArchivedAt { get; set; }
}
```

```csharp
// Bulk archive action
[HttpPost("BulkArchive")]
public async Task<IActionResult> BulkArchive([FromBody] BulkActionRequest request)
{
    await _quoteService.ArchiveManyAsync(request.Ids);
    
    var response = this.SwapResponse();
    foreach (var id in request.Ids)
    {
        response.Remove($"#quote-{id}");
    }
    
    return response
        .Toast($"Archived {request.Ids.Count} quote(s)", ToastType.Success)
        .Build();
}

// In service
public async Task ArchiveManyAsync(List<int> ids)
{
    await _db.Quotes
        .Where(q => ids.Contains(q.Id))
        .ExecuteUpdateAsync(s => s
            .SetProperty(q => q.IsArchived, true)
            .SetProperty(q => q.ArchivedAt, DateTime.UtcNow));
}
```

#### Filter for Archived

```html
<!-- Add to list filters -->
<div class="list-filters">
    <select hx-get="/Quotes" hx-target="#quotes-list" name="showArchived">
        <option value="false">Active Only</option>
        <option value="true">Include Archived</option>
    </select>
</div>
```

---

## CSS Styles

```css
/* Bulk action toolbar */
.bulk-action-toolbar {
    display: none;
    align-items: center;
    gap: 12px;
    padding: 12px 16px;
    background: var(--color-primary-light);
    border-radius: 8px;
    margin-bottom: 16px;
}

.bulk-action-toolbar.visible {
    display: flex;
}

.selected-count {
    font-weight: 600;
    color: var(--color-primary);
}

/* Checkbox column */
.checkbox-col {
    width: 40px;
    text-align: center;
}

/* Row selection highlight */
tr:has(input[type="checkbox"]:checked) {
    background: var(--color-primary-light);
}
```

---

## Acceptance Criteria

- [ ] Select individual items with checkbox
- [ ] Select all with header checkbox
- [ ] Bulk toolbar appears when items selected
- [ ] Selected count updates in real-time
- [ ] Clear selection button works
- [ ] Bulk send quotes via email
- [ ] Bulk duplicate quotes
- [ ] Bulk delete quotes (with permission)
- [ ] Bulk confirm bookings
- [ ] Bulk send vouchers
- [ ] Bulk send invoices
- [ ] Bulk mark invoices paid
- [ ] Bulk download invoice PDFs as ZIP
- [ ] Archive/restore functionality
- [ ] Filter to show/hide archived items

---

## Test Coverage

Add bulk operation tests:

```csharp
public class BulkOperationsTests
{
    [Fact] public async Task BulkDelete_RemovesAllSelectedQuotes() { }
    [Fact] public async Task BulkConfirm_UpdatesAllBookingStatuses() { }
    [Fact] public async Task BulkSend_SendsEmailsForAllInvoices() { }
    [Fact] public async Task BulkArchive_SetsArchivedFlag() { }
    [Fact] public async Task BulkDownload_ReturnsZipWithAllPdfs() { }
}
```

---

## Files to Create/Modify

| Action | File |
|--------|------|
| Create | `src/wwwroot/js/bulk-select.js` |
| Create | `src/Views/Shared/_BulkActionToolbar.cshtml` |
| Create | `src/Models/BulkActionRequest.cs` |
| Modify | `src/Modules/Quotes/Controllers/QuotesController.cs` (add bulk actions) |
| Modify | `src/Modules/Quotes/Views/Quotes/Index.cshtml` (add checkboxes) |
| Modify | `src/Modules/Bookings/Controllers/BookingsController.cs` (add bulk actions) |
| Modify | `src/Modules/Bookings/Views/Bookings/Index.cshtml` (add checkboxes) |
| Modify | `src/Modules/Invoicing/Controllers/InvoicingController.cs` (add bulk actions) |
| Modify | `src/Modules/Invoicing/Views/Invoicing/Index.cshtml` (add checkboxes) |
| Create | `tests/BulkOperationsTests.cs` |

---

*Phase 14 dramatically improves efficiency for high-volume agencies.*
