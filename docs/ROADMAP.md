# Quote Builder Enhancement Roadmap

> **Goal:** Transform the Quote Builder from functional to exceptional — a tool that travel agents love using daily.

> **Guiding Principle:** Server-driven architecture via HTMX and Swap.Htmx. No client-side state management.

---

## Current State Assessment

### ✅ What Works Today
| Feature | Status |
|---------|--------|
| Rate card selection with search/filter | ✅ Working |
| Currency conversion with markup | ✅ Working |
| 6 PDF template layouts | ✅ Working |
| Display toggles (images, meal plan, footer, room descriptions) | ✅ Working |
| Client details (name, email, notes) | ✅ Working |
| Live preview with HTMX refresh | ✅ Working |
| PDF generation via Puppeteer | ✅ Working |
| Save/Edit quote functionality | ✅ Working |
| SwapState pattern for form management | ✅ Working |
| **Item ordering with drag-drop** | ✅ NEW |
| **Grouping options (Type/Destination/Custom)** | ✅ NEW |
| **Selected items panel with remove** | ✅ NEW |

### 🔴 Critical Gaps (Remaining)
| Gap | Impact | User Pain |
|-----|--------|-----------|
| ~~**No item ordering**~~ | ~~Can't control presentation order on PDF~~ | ~~High~~ ✅ FIXED |
| ~~**No per-item customization**~~ | ~~Same markup/options for all items~~ | ~~High~~ ✅ FIXED |
| ~~**No date filtering**~~ | ~~Shows all seasons, not just relevant ones~~ | ~~High~~ ✅ FIXED |
| ~~**ValidUntil not in UI**~~ | ~~Can't set quote expiration~~ | ~~Medium~~ ✅ FIXED |
| ~~**InternalNotes not in UI**~~ | ~~No private notes for agents~~ | ~~Medium~~ ✅ FIXED |

---

## Implementation Phases

### Phase 1: Item Ordering & Selected Items Panel ✅ COMPLETED

**Goal:** Let users control the exact order items appear on the PDF.

#### 1.1 Selected Items Panel ✅

Added a new section showing selected rate cards with drag-drop reordering.

**What was implemented:**
- `_SelectedRateCards.cshtml` - Beautiful animated panel showing selected items
- Drag-drop reordering with smooth animations and visual feedback
- Touch support for mobile devices
- Remove button per item with hover effects
- Sexy gradient header with sparkle animation
- Custom scrollbar styling

**State Changes:**
```csharp
// QuoteBuilderState.cs - ORDER NOW MATTERS
public string RateCardIds { get; set; } = "";  // Order preserved
public string GroupBy { get; set; } = "type";  // "type", "destination", "none"
```

**Controller Endpoints:**
- `GET /Quote/SelectedRateCards` - Returns selected items panel
- `POST /Quote/RemoveRateCard` - Removes item and triggers refresh

**Events Added:**
- `quote.selection.changed` - Triggers panel refresh
- `quote.ratecards.reordered` - For future use

#### 1.2 Grouping Options ✅

Added "Group By" selector in the selected items panel footer.

**Options:**
- 📊 **Type** - Group by inventory type (Hotels, Flights, etc.)
- 🌍 **Destination** - Group by location
- ✋ **Custom Order** - No grouping, user's drag order

**Service Changes:**
- `GroupByType()` - Default grouping by inventory type
- `GroupByDestination()` - Groups by destination with custom headers
- `NoGrouping()` - Single group preserving user's sort order

**Database Migration:**
- `AddQuoteGroupBy` - Adds `GroupBy` column to Quote table

---

### Phase 2: Per-Item Customization

**Goal:** Allow overriding markup, display options, and adding notes per rate card.

#### 2.1 Item Override State

**New Entity:**
```csharp
// QuoteRateCardOverride - stored in QuoteRateCard or separate table
public class QuoteRateCardOverride
{
    public int QuoteRateCardId { get; set; }
    
    // Pricing overrides (null = use quote default)
    public decimal? MarkupOverride { get; set; }
    
    // Display overrides (null = use quote default)
    public bool? ShowImageOverride { get; set; }
    public bool? ShowMealPlanOverride { get; set; }
    
    // Custom content
    public string? ItemNotes { get; set; }  // Appears below item on PDF
    public string? CustomDisplayName { get; set; }  // Override inventory name
    
    // Season/Room filtering (JSON arrays of IDs to include)
    public string? IncludedSeasonIds { get; set; }  // null = all
    public string? IncludedRoomTypeIds { get; set; }  // null = all
}
```

**State Changes:**
```csharp
public class QuoteBuilderState : SwapState
{
    // Existing fields...
    
    // New: Per-item overrides (JSON serialized)
    // Format: {"1":{"markup":15,"notes":"VIP client"},"5":{"showImage":false}}
    public string ItemOverrides { get; set; } = "{}";
    
    public Dictionary<int, ItemOverrideDto> GetItemOverrides()
    {
        if (string.IsNullOrEmpty(ItemOverrides)) return new();
        return JsonSerializer.Deserialize<Dictionary<int, ItemOverrideDto>>(ItemOverrides) ?? new();
    }
}

public class ItemOverrideDto
{
    public decimal? Markup { get; set; }
    public bool? ShowImage { get; set; }
    public bool? ShowMealPlan { get; set; }
    public string? Notes { get; set; }
    public string? DisplayName { get; set; }
    public List<int>? IncludedSeasonIds { get; set; }
    public List<int>? IncludedRoomTypeIds { get; set; }
}
```

#### 2.2 Item Override UI

**In Selected Items Panel - Expandable per item:**
```html
<div class="selected-item" data-id="@item.Id">
    <div class="item-header">
        <span class="drag-handle">⋮⋮</span>
        <span class="item-icon">@item.TypeIcon</span>
        <span class="item-name">@item.Name</span>
        <button class="btn-expand" 
                hx-get="@Url.Action("ItemOverridePanel", new { rateCardId = item.Id })"
                hx-target="#override-panel-@item.Id"
                hx-swap="innerHTML">
            ⚙️
        </button>
        <button class="btn-remove">✕</button>
    </div>
    <div id="override-panel-@item.Id" class="item-override-panel"></div>
</div>
```

**New Partial:** `_ItemOverridePanel.cshtml`
```html
@model ItemOverridePanelViewModel

<div class="override-form">
    <div class="form-group">
        <label>Custom Markup</label>
        <div class="input-with-toggle">
            <input type="checkbox" 
                   @(Model.HasMarkupOverride ? "checked" : "")
                   hx-on:change="toggleOverrideField(this, 'markup-@Model.RateCardId')" />
            <input type="number" id="markup-@Model.RateCardId" 
                   value="@Model.Markup" 
                   @(Model.HasMarkupOverride ? "" : "disabled")
                   hx-on:change="updateItemOverride(@Model.RateCardId, 'markup', this.value)" />
            <span>%</span>
        </div>
    </div>
    
    <div class="form-group">
        <label>Item Notes (appears on PDF)</label>
        <textarea hx-on:change="updateItemOverride(@Model.RateCardId, 'notes', this.value)"
                  hx-on:keyup="debounce(() => updateItemOverride(@Model.RateCardId, 'notes', this.value), 500)">
            @Model.Notes
        </textarea>
    </div>
    
    <!-- Season Selection (if item has multiple seasons) -->
    @if (Model.Seasons.Count > 1)
    {
        <div class="form-group">
            <label>Include Seasons</label>
            <div class="checkbox-list">
                @foreach (var season in Model.Seasons)
                {
                    <label>
                        <input type="checkbox" 
                               value="@season.Id" 
                               @(Model.IncludedSeasonIds?.Contains(season.Id) != false ? "checked" : "")
                               hx-on:change="updateItemSeasons(@Model.RateCardId)" />
                        @season.Name (@season.DateRange)
                    </label>
                }
            </div>
        </div>
    }
    
    <!-- Room Type Selection (Hotels only) -->
    @if (Model.RoomTypes.Any())
    {
        <div class="form-group">
            <label>Include Room Types</label>
            <div class="checkbox-list">
                @foreach (var rt in Model.RoomTypes)
                {
                    <label>
                        <input type="checkbox" 
                               value="@rt.Id" 
                               @(Model.IncludedRoomTypeIds?.Contains(rt.Id) != false ? "checked" : "")
                               hx-on:change="updateItemRoomTypes(@Model.RateCardId)" />
                        @rt.Code - @rt.Name
                    </label>
                }
            </div>
        </div>
    }
</div>
```

**Controller Endpoint:**
```csharp
[HttpGet]
public async Task<IActionResult> ItemOverridePanel(
    [FromSwapState] QuoteBuilderState state,
    [FromQuery] int rateCardId)
{
    var overrides = state.GetItemOverrides();
    var rateCard = await _quoteService.GetRateCardForOverrideAsync(rateCardId);
    
    var model = new ItemOverridePanelViewModel
    {
        RateCardId = rateCardId,
        Markup = overrides.GetValueOrDefault(rateCardId)?.Markup ?? state.MarkupPercentage,
        HasMarkupOverride = overrides.GetValueOrDefault(rateCardId)?.Markup.HasValue ?? false,
        Notes = overrides.GetValueOrDefault(rateCardId)?.Notes,
        Seasons = rateCard.Seasons.Select(s => new SeasonSelectDto { ... }).ToList(),
        RoomTypes = rateCard.RoomTypes.Select(rt => new RoomTypeSelectDto { ... }).ToList(),
        IncludedSeasonIds = overrides.GetValueOrDefault(rateCardId)?.IncludedSeasonIds,
        IncludedRoomTypeIds = overrides.GetValueOrDefault(rateCardId)?.IncludedRoomTypeIds
    };
    
    return PartialView(QuoteViews.Partials.ItemOverridePanel, model);
}

[HttpPost]
public IActionResult UpdateItemOverride(
    [FromSwapState] QuoteBuilderState state,
    [FromForm] int rateCardId,
    [FromForm] string field,
    [FromForm] string value)
{
    var overrides = state.GetItemOverrides();
    
    if (!overrides.ContainsKey(rateCardId))
        overrides[rateCardId] = new ItemOverrideDto();
    
    // Update specific field
    switch (field)
    {
        case "markup":
            overrides[rateCardId].Markup = decimal.TryParse(value, out var m) ? m : null;
            break;
        case "notes":
            overrides[rateCardId].Notes = value;
            break;
        // ... other fields
    }
    
    state.ItemOverrides = JsonSerializer.Serialize(overrides);
    
    return SwapResponse()
        .WithTrigger(QuoteEvents.Quote.Config.Changed)
        .Build();
}
```

---

### Phase 3: Date-Based Filtering

**Goal:** Filter rate card data to show only seasons relevant to the client's travel dates.

#### 3.1 Travel Date State

```csharp
public class QuoteBuilderState : SwapState
{
    // Existing fields...
    
    // New: Travel date range
    public DateOnly? TravelStartDate { get; set; }
    public DateOnly? TravelEndDate { get; set; }
    public bool FilterByTravelDates { get; set; } = false;
}
```

#### 3.2 UI Components

**In Builder.cshtml - New section after Client Details:**
```html
<hr class="config-divider" />

<div class="config-section">
    <h4 class="config-section-title">📅 Travel Dates</h4>
    
    <div class="toggle-row">
        <span>Filter by Travel Dates</span>
        <label class="toggle-switch">
            <input type="checkbox" id="input-filter-dates"
                   @(Model.FilterByTravelDates ? "checked" : "")
                   hx-on:change="document.querySelector('[name=FilterByTravelDates]').value = this.checked; 
                                 toggleTravelDateInputs(this.checked);
                                 htmx.trigger('#quote-preview', 'configChanged')" />
            <span class="slider"></span>
        </label>
    </div>
    
    <div id="travel-date-inputs" class="@(Model.FilterByTravelDates ? "" : "hidden")">
        <div class="form-row">
            <div class="form-group">
                <label class="form-label">From</label>
                <input type="date" id="input-travel-start" class="form-input"
                       value="@Model.TravelStartDate?.ToString("yyyy-MM-dd")"
                       hx-on:change="document.querySelector('[name=TravelStartDate]').value = this.value; 
                                     htmx.trigger('#quote-preview', 'configChanged')" />
            </div>
            <div class="form-group">
                <label class="form-label">To</label>
                <input type="date" id="input-travel-end" class="form-input"
                       value="@Model.TravelEndDate?.ToString("yyyy-MM-dd")"
                       hx-on:change="document.querySelector('[name=TravelEndDate]').value = this.value; 
                                     htmx.trigger('#quote-preview', 'configChanged')" />
            </div>
        </div>
    </div>
</div>
```

#### 3.3 Service Changes

```csharp
// QuoteService.cs
private List<QuoteSeasonDto> FilterSeasons(
    List<QuoteSeasonDto> seasons, 
    DateOnly? travelStart, 
    DateOnly? travelEnd,
    bool filterEnabled)
{
    if (!filterEnabled || !travelStart.HasValue || !travelEnd.HasValue)
        return seasons;
    
    // Include seasons that overlap with travel dates
    return seasons.Where(s => 
        s.StartDate <= travelEnd.Value && 
        s.EndDate >= travelStart.Value
    ).ToList();
}
```

---

### Phase 4: Quote Metadata & Business Fields

**Goal:** Expose existing entity fields that aren't in the UI yet.

#### 4.1 State Changes

```csharp
public class QuoteBuilderState : SwapState
{
    // Existing fields...
    
    // New: Business fields
    public DateOnly? ValidUntil { get; set; }
    public string? InternalNotes { get; set; }  // Not shown on PDF
    public string? ClientPhone { get; set; }
}
```

#### 4.2 UI Updates

**In Builder.cshtml - Update Client Details section:**
```html
<div class="config-section">
    <h4 class="config-section-title">👤 Client Details</h4>
    
    <div class="form-group">
        <label class="form-label">Client Name <span class="text-danger">*</span></label>
        <input type="text" id="input-client-name" class="form-input" 
               placeholder="Enter client name..."
               value="@Model.ClientName"
               hx-on:change="..." />
    </div>
    
    <div class="form-group">
        <label class="form-label">Client Email</label>
        <input type="email" id="input-client-email" class="form-input" 
               placeholder="client@example.com"
               value="@Model.ClientEmail"
               hx-on:change="..." />
    </div>
    
    <div class="form-group">
        <label class="form-label">Client Phone</label>
        <input type="tel" id="input-client-phone" class="form-input" 
               placeholder="+27 XX XXX XXXX"
               value="@Model.ClientPhone"
               hx-on:change="document.querySelector('[name=ClientPhone]').value = this.value" />
    </div>
    
    <div class="form-group">
        <label class="form-label">Quote Valid Until</label>
        <div class="input-with-presets">
            <input type="date" id="input-valid-until" class="form-input"
                   value="@Model.ValidUntil?.ToString("yyyy-MM-dd")"
                   hx-on:change="document.querySelector('[name=ValidUntil]').value = this.value; 
                                 htmx.trigger('#quote-preview', 'configChanged')" />
            <div class="preset-buttons">
                <button type="button" class="btn btn-xs btn-outline"
                        onclick="setValidityPreset(7)">7 days</button>
                <button type="button" class="btn btn-xs btn-outline"
                        onclick="setValidityPreset(14)">14 days</button>
                <button type="button" class="btn btn-xs btn-outline"
                        onclick="setValidityPreset(30)">30 days</button>
            </div>
        </div>
    </div>
    
    <div class="form-group">
        <label class="form-label">Notes (appears on PDF)</label>
        <textarea id="input-notes" class="form-input" rows="2"
                  placeholder="Special terms, validity period, etc."
                  hx-on:change="...">@Model.Notes</textarea>
    </div>
    
    <div class="form-group">
        <label class="form-label">
            Internal Notes 
            <span class="text-muted" style="font-weight: normal;">(not shown on PDF)</span>
        </label>
        <textarea id="input-internal-notes" class="form-input" rows="2"
                  placeholder="Agent notes, follow-up reminders..."
                  style="background: #FFFBEB; border-color: #FCD34D;"
                  hx-on:change="document.querySelector('[name=InternalNotes]').value = this.value">@Model.InternalNotes</textarea>
    </div>
</div>
```

#### 4.3 PDF Template Update

**Add ValidUntil to PDF header:**
```html
<div class="quote-info">
    <h2 class="quote-title">QUOTE</h2>
    <div class="quote-ref">#@Model.ReferenceNumber</div>
    <div class="quote-date">Date: @Model.CreatedAt.ToString("dd MMM yyyy")</div>
    @if (Model.ValidUntil.HasValue)
    {
        <div class="quote-valid">Valid Until: @Model.ValidUntil.Value.ToString("dd MMM yyyy")</div>
    }
    <div class="quote-client">Prepared for: <strong>@Model.ClientName</strong></div>
</div>
```

---

### Phase 5: Preview Enhancements

**Goal:** Improve the preview experience for better accuracy and usability.

#### 5.1 Preview Zoom

```html
<div class="preview-toolbar">
    <label class="zoom-label">Zoom:</label>
    <select id="preview-zoom" class="form-input" style="width: auto;"
            onchange="setPreviewZoom(this.value)">
        <option value="0.75">75%</option>
        <option value="1" selected>100%</option>
        <option value="1.25">125%</option>
        <option value="1.5">150%</option>
    </select>
    <button class="btn btn-outline btn-sm" onclick="setPreviewZoom('fit')">Fit Width</button>
</div>

<style>
.paper-container {
    transform-origin: top center;
    transition: transform 0.2s ease;
}
.paper-container[data-zoom="0.75"] { transform: scale(0.75); }
.paper-container[data-zoom="1"] { transform: scale(1); }
.paper-container[data-zoom="1.25"] { transform: scale(1.25); }
.paper-container[data-zoom="1.5"] { transform: scale(1.5); }
</style>
```

#### 5.2 Page Break Indicators

```css
/* Show page break lines in preview */
.paper::after {
    content: "— Page Break —";
    display: block;
    text-align: center;
    color: #9CA3AF;
    font-size: 10px;
    padding: 1rem 0;
    border-top: 1px dashed #E5E7EB;
    margin-top: auto;
}

/* Position at A4 page height intervals */
.paper {
    position: relative;
}
.page-break-indicator {
    position: absolute;
    left: 0;
    right: 0;
    border-top: 1px dashed #EF4444;
    opacity: 0.5;
}
.page-break-indicator::after {
    content: "Page " attr(data-page);
    position: absolute;
    right: 0;
    top: -10px;
    font-size: 9px;
    color: #EF4444;
    background: white;
    padding: 0 4px;
}
```

---

### Phase 6: UX Polish

**Goal:** Small improvements that add up to a delightful experience.

#### 6.1 Collapsible Config Sections

```html
<div class="config-section collapsible">
    <h4 class="config-section-title" onclick="toggleSection(this)">
        <span class="collapse-icon">▼</span>
        📋 Select Rate Cards
    </h4>
    <div class="config-section-content">
        <!-- Content here -->
    </div>
</div>

<style>
.config-section.collapsed .config-section-content {
    display: none;
}
.config-section.collapsed .collapse-icon {
    transform: rotate(-90deg);
}
</style>
```

#### 6.2 Rate Card Selector Improvements

- [ ] **Recent rate cards** — Show last 5 used at top
- [ ] **Favorites** — Star icon to pin frequently used
- [ ] **Destination filter** — Dropdown to filter by location
- [ ] **Bulk select** — "Select all Hotels" button

#### 6.3 Keyboard Shortcuts

Already implemented globally. Ensure Quote Builder integrates:
- `N` — Focus first rate card checkbox
- `/` — Focus rate card search
- `Ctrl+S` — Save quote

#### 6.4 Auto-Save Draft

```javascript
// Auto-save every 60 seconds if changes detected
let lastState = '';
setInterval(() => {
    const currentState = document.getElementById('quote-builder-state').innerHTML;
    if (currentState !== lastState) {
        htmx.ajax('POST', '/Quote/AutoSave', {
            source: document.getElementById('quote-config-form'),
            swap: 'none'
        });
        lastState = currentState;
    }
}, 60000);
```

---

## Implementation Priority

### Sprint 1 (Week 1-2): Core Ordering ✅ COMPLETED
| Task | Effort | Status |
|------|--------|--------|
| Selected Items Panel | Medium | ✅ Done |
| Drag-drop reordering | Medium | ✅ Done |
| Group By option | Low | ✅ Done |
| Remove item from selection | Low | ✅ Done |

### Sprint 2 (Week 3-4): Business Fields ✅ COMPLETED
| Task | Effort | Status |
|------|--------|--------|
| ValidUntil in UI | Low | ✅ Done |
| InternalNotes in UI | Low | ✅ Done |
| Client Phone field | Low | ✅ Done |
| Validity presets (7/14/30 days) | Low | ✅ Done |
| Update PDF templates | Low | ✅ Done (all 4 templates) |
| Live preview updated | Low | ✅ Done |

**What was implemented:**
- `Builder.cshtml` - New Client Phone field, Quote Validity section with sexy preset buttons (7d/14d/30d), Internal Notes with private badge styling
- `QuoteBuilderState.cs` - Added ClientPhone, ValidUntil, InternalNotes fields with ToConfigDto/FromConfigDto mapping
- `QuoteConfigDto` / `QuotePdfViewModel` - Updated with new fields
- `QuoteService.cs` - SaveQuoteAsync and BuildPreviewViewModelAsync updated to use new fields
- `QuoteController.cs` - Builder action loads fields from existing quote
- `_QuotePreview.cshtml` - Shows ValidUntil and ClientPhone in live preview
- `quote-builder.css` - Styles for validity presets, internal notes yellow highlight, private badge

**UX Polish:**
- Validity presets with smooth hover animations and gradient backgrounds
- Internal notes with yellow background + "🔒 Private" badge
- Days remaining hint under validity date
- Clear button to reset validity date

### Sprint 3 (Week 5-6): Date Filtering ✅ COMPLETED
| Task | Effort | Status |
|------|--------|--------|
| Travel date inputs | Low | ✅ Done |
| Season filtering logic | Medium | ✅ Done |
| Filter toggle | Low | ✅ Done |
| Database migration | Low | ✅ Done |

**What was implemented:**
- `QuoteBuilderState.cs` - Added TravelStartDate, TravelEndDate, FilterByTravelDates fields
- `QuoteConfigDto` - Updated with travel date fields
- `Quote.cs` entity - Added TravelStartDate, TravelEndDate, FilterByTravelDates columns
- `QuoteService.cs` - FilterSeasonsByTravelDates() method filters seasons overlapping travel dates
- `Builder.cshtml` - Travel Dates section with toggle, date inputs, nights calculator
- `quote-builder.css` - Styles for collapsed state, travel hints, nights display
- Migration: `AddTravelDatesAndItemOverrides`

**UX Features:**
- Toggle to enable/disable travel date filtering
- Collapsible date input section with smooth animation
- Automatic nights calculation (🌙 X nights)
- Validation hint for invalid date ranges
- Seasons automatically filtered in preview when enabled

### Sprint 4 (Week 7-8): Per-Item Customization ✅ COMPLETED
| Task | Effort | Status |
|------|--------|--------|
| Override state structure | Medium | ✅ Done |
| Override panel UI | High | ✅ Done |
| Apply overrides in preview | Medium | ✅ Done |
| Custom markup per item | Medium | ✅ Done |
| Item notes on PDF | Low | ✅ Done |
| Custom display name | Low | ✅ Done |

**What was implemented:**
- `QuoteBuilderState.cs` - Added ItemOverrides (JSON), GetItemOverrides(), SetItemOverride() methods
- `QuoteConfigDto` - Added ItemOverrides field with GetItemOverrides() helper
- `ItemOverrideDto` - New DTO for per-item customization (Markup, Notes, DisplayName, ShowImage, etc.)
- `Quote.cs` entity - Added ItemOverrides JSON column
- `QuoteService.cs` - MapToQuoteItem() applies per-item overrides (markup, display name)
- `QuoteService.cs` - GetSelectedRateCardsAsync() accepts item overrides for visual indicators
- `_SelectedRateCards.cshtml` - Gear icon to expand override panel, "✨ Custom" badge for items with overrides
- `QuoteItemDto` - Added ItemNotes, CustomMarkup, HasOverride fields
- `_QuotePreview.cshtml` / `PdfTemplateGrid.cshtml` - Display item custom notes with purple styling
- `quote-builder.css` - Styles for override panels, badges, purple accents

**UX Features:**
- ⚙️ gear button on each item to expand customization panel
- Custom markup override (checkbox to enable, percentage input)
- Custom item notes (appears on PDF with purple styling)
- Custom display name (overrides inventory name)
- "✨ Custom" badge shows on items with any override
- Purple left border on items with overrides
- JSON state persisted in hidden field for server sync

### Sprint 5 (Week 9-10): Polish
| Task | Effort | Status |
|------|--------|--------|
| Preview zoom | Low | ✅ Done |
| 3-panel layout redesign | Medium | ✅ Done |
| Hide sidebar in builder | Low | ✅ Done |
| Collapsible sections | Low | ✅ Done |
| Page break indicators | Medium | ✅ Done |
| Auto-save draft | Low | ✅ Done |
| Rate card selector improvements | Medium | ✅ Done |

**What was implemented (3-Panel Layout & Preview Zoom):**

**Layout Structure:**
- **Left Panel (380px):** Settings/Configuration with header + scrollable form
- **Middle Panel (flex):** Preview canvas with dark background and dot-grid pattern
- **Right Panel (180px):** Zoom controls panel

**Files Changed:**
- `Builder.cshtml` - 3-panel structure with separate zoom panel
- `quote-builder.css` - Complete rewrite for 3-panel layout
- `layout.css` - Settings panel flex structure, hide-sidebar support
- `responsive.css` - Mobile/tablet responsive handling (zoom panel hidden on small screens)
- `_Layout.cshtml` - Added `hide-sidebar` body class support

**Zoom Features:**
- Zoom levels: 50%, 75%, 100%, 125%, 150%, 200%
- "Fit Width" calculates optimal zoom for preview panel
- "Reset 100%" quick action
- Keyboard shortcuts displayed in panel
- Zoom applies only to preview canvas (doesn't overflow other panels)
- Preview canvas has independent horizontal/vertical scrolling

**UX Improvements:**
- Sidebar hidden in Quote Builder for maximum screen real estate
- Back button (←) returns to Quotes list
- Dark preview canvas with dot-grid background
- All panels have consistent headers
- Preview scrolls independently with both scrollbars visible

**What was implemented (Sprint 5 Polish - Final):**

**Collapsible Sections:**
- All config sections are now collapsible with smooth animations
- Click section headers to expand/collapse
- Collapse state persists in localStorage
- Some sections start collapsed (Quote Validity, Travel Dates) for cleaner initial view
- Collapse icon rotates to indicate state

**Page Break Indicators:**
- Visual dashed red lines show where PDF page breaks will occur
- Labels show "✂️ Page X" at each break point
- Calculated based on A4 page height (~1122px)
- Auto-updates when preview content changes or zoom changes
- Hidden at very small zoom levels

**Auto-Save Draft:**
- Automatically saves quote every 60 seconds if changes detected
- Visual indicator in header shows "💾 Saving..." / "✓ Saved"
- Only saves if client name is filled in
- Silent background POST to `/Quote/AutoSave`
- Returns JSON with quoteId for newly created quotes
- No page navigation or toast interruption

**Rate Card Selector Improvements:**
- **Destination Filter:** New dropdown to filter by destination
- **Bulk Select Buttons:** Quick buttons to select all items by type (🏨 Hotels, ✈️ Flights, etc.)
- Toggle behavior: click to select all, click again to deselect all
- Shows count in button labels (e.g., "Hotels (5)")
- Items have `data-type` and `data-destination` attributes for filtering
- Improved empty state message when filters return no results

**Files Changed:**
- `Builder.cshtml` - Collapsible sections, auto-save JS, page break JS, destination filter
- `_RateCardSelector.cshtml` - Bulk select buttons, data attributes, improved empty state
- `QuoteController.cs` - `AutoSave` endpoint, destination filter in `RateCardSelector`
- `QuoteService.cs` - `GetDistinctDestinationsAsync()`, destination filter in selector query
- `quote-builder.css` - Styles for collapsible, auto-save indicator, page breaks, bulk buttons

---

## File Inventory

### New Files to Create
| File | Purpose |
|------|---------|
| `Views/Quote/_SelectedRateCards.cshtml` | Ordered list of selected items |
| `Views/Quote/_ItemOverridePanel.cshtml` | Per-item customization form |
| `Services/QuoteBuilderDtos.cs` | New DTOs for override panels |

### Files to Modify
| File | Changes |
|------|---------|
| `Views/Quote/Builder.cshtml` | Add selected items panel, travel dates, validity, internal notes |
| `Services/QuoteBuilderState.cs` | Add new state fields |
| `Services/QuoteDtos.cs` | Add ItemOverrideDto, update QuoteConfigDto |
| `Services/QuoteService.cs` | Add ordering, filtering, override application logic |
| `Controllers/QuoteController.cs` | Add new endpoints |
| `Views/Quote/ElementSources.cs` | Add new element IDs |
| `Views/Quote/ViewSources.cs` | Add new partial references |
| `Events/QuoteEvents.cs` | Add new events |
| `wwwroot/css/quote-builder.css` | Styles for new components |
| All `PdfTemplate*.cshtml` | Add ValidUntil, item notes |

### Database Changes
| Change | Migration Name |
|--------|---------------|
| Add `ValidUntil`, `InternalNotes`, `ClientPhone` to Quote | `QuoteBuilderEnhancements2` |
| Add `GroupBy`, `TravelStartDate`, `TravelEndDate` to Quote | Same migration |
| Add `ItemOverrides` JSON column to Quote | Same migration |

---

## Success Criteria

| Feature | Acceptance Test |
|---------|----------------|
| Item Ordering | User can drag items to reorder, PDF reflects new order |
| Grouping | "No Grouping" option shows items in exact user order |
| Travel Dates | Only relevant seasons appear when filter enabled |
| ValidUntil | Date appears on PDF header |
| Internal Notes | Saved but NOT visible on PDF |
| Per-Item Markup | Different markups visible in preview per item |
| Item Notes | Custom note appears below item on PDF |
| Season Selection | Unchecked seasons don't appear on PDF |

---

## Technical Guidelines

### HTMX Patterns to Use
- `hx-get`/`hx-post` for all server interactions
- `hx-trigger` with events for component coordination
- `hx-include` for state inclusion
- `hx-vals` for explicit values
- `hx-on::before-request` for pre-request state sync

### State Management
- All state in `QuoteBuilderState` (SwapState pattern)
- Hidden fields rendered via `<swap-state state="Model" />`
- JSON serialization for complex nested state (overrides)

### Events
- Use `QuoteEvents` constants (source-generated)
- Trigger via `SwapResponse().WithTrigger(...)`
- Listen via `hx-trigger="eventName from:body"`

### CSS
- Use existing CSS variables (`--primary`, `--border`, etc.)
- Add new styles to `quote-builder.css`
- Mobile-responsive by default

---

*Last Updated: November 30, 2025*

---

## ✅ SPRINT 5 COMPLETED - Quote Builder Enhancement Complete!

All planned features for the Quote Builder enhancement have been implemented:

| Sprint | Focus | Status |
|--------|-------|--------|
| Sprint 1 | Item Ordering & Selected Items Panel | ✅ Complete |
| Sprint 2 | Business Fields (ValidUntil, InternalNotes, etc.) | ✅ Complete |
| Sprint 3 | Travel Date Filtering | ✅ Complete |
| Sprint 4 | Per-Item Customization | ✅ Complete |
| Sprint 5 | Polish (Collapsible, Page Breaks, Auto-Save, Selector) | ✅ Complete |

The Quote Builder is now a fully-featured, polished tool for travel agents!
