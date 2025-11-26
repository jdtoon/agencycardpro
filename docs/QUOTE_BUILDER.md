# Quote Builder — Design Specification

> **Status:** Specification Document  
> **Last Updated:** November 26, 2025  
> **Related:** [ROADMAP.md](../ROADMAP.md) Phase 4

---

## Executive Summary

The Quote Builder is the **primary value delivery mechanism** of AgencyCardPro. It transforms raw rate card data into professional, branded PDF documents that agencies send to their clients. This is where hours of manual Excel/Word formatting become seconds of automated generation.

### Why It Matters

| Without Quote Builder | With Quote Builder |
|----------------------|-------------------|
| Copy rates from Excel to Word | Select rate cards, click generate |
| Manual currency conversion | Automatic conversion with markup |
| 30+ minutes per quote | 30 seconds per quote |
| Inconsistent formatting | Branded, professional output |
| Calculation errors | Accurate, auditable pricing |

---

## Table of Contents

1. [User Journey](#user-journey)
2. [Interface Design](#interface-design)
3. [Configuration Options](#configuration-options)
4. [Template System](#template-system)
5. [Live Preview](#live-preview)
6. [PDF Generation](#pdf-generation)
7. [Data Model](#data-model)
8. [Implementation Checklist](#implementation-checklist)

---

## User Journey

### The 5-Step Quote Flow

```
┌──────────────────────────────────────────────────────────────────────────┐
│                        QUOTE BUILDER WORKFLOW                             │
├──────────────────────────────────────────────────────────────────────────┤
│                                                                           │
│  STEP 1: Select Rate Cards                                                │
│  ─────────────────────────                                                │
│  User chooses which hotel rate cards to include in this quote.            │
│  Can select multiple hotels for a package deal.                           │
│                                                                           │
│      ┌─────────────────────────────────────────────────────┐             │
│      │ ☑ Grand Makkah Hotel - Summer 2025                  │             │
│      │ ☑ Pullman ZamZam - Summer 2025                      │             │
│      │ ☐ Hilton Madinah - Ramadan Package                  │             │
│      └─────────────────────────────────────────────────────┘             │
│                              ↓                                            │
│  STEP 2: Configure Output                                                 │
│  ────────────────────────                                                 │
│  Set currency, markup, and display preferences.                           │
│                                                                           │
│      Currency: [USD ▼]    Markup: [10% ▼]                                │
│      Template: [Grid View ▼]                                              │
│                                                                           │
│      Display Options:                                                     │
│      ☑ Show Hotel Images     ☐ Show Meal Plan Column                     │
│      ☑ Show Agency Footer    ☑ Show Room Descriptions                    │
│                              ↓                                            │
│  STEP 3: Personalize                                                      │
│  ───────────────────                                                      │
│  Add client details and custom notes.                                     │
│                                                                           │
│      Client Name: [Al-Falah Travels________________]                     │
│      Reference #: [QT-2025-0042]  (auto-generated)                       │
│      Notes:       [Special group rate - valid 30 days]                   │
│                              ↓                                            │
│  STEP 4: Preview                                                          │
│  ───────────────                                                          │
│  See exactly what the PDF will look like. Updates live.                   │
│                                                                           │
│      ┌─────────────────────────────────────────────────────┐             │
│      │  ┌─────────────────────────────────────────────┐   │             │
│      │  │          [LIVE PDF PREVIEW]                  │   │             │
│      │  │                                              │   │             │
│      │  │   AGENCY LOGO        QUOTE #QT-2025-0042   │   │             │
│      │  │   ────────────────────────────────────────  │   │             │
│      │  │   Grand Makkah Hotel                        │   │             │
│      │  │   Season    | Quad  | Triple | Double       │   │             │
│      │  │   01-15 Jun | $132  | $165   | $220         │   │             │
│      │  │   ...                                        │   │             │
│      │  └─────────────────────────────────────────────┘   │             │
│      └─────────────────────────────────────────────────────┘             │
│                              ↓                                            │
│  STEP 5: Download                                                         │
│  ────────────────                                                         │
│  One click to get the PDF file.                                           │
│                                                                           │
│      [💾 Download PDF]   [📧 Email to Client]   [💾 Save Draft]          │
│                                                                           │
└──────────────────────────────────────────────────────────────────────────┘
```

### User Stories

| As a... | I want to... | So that... |
|---------|--------------|------------|
| Agent | Select multiple rate cards | I can create package quotes |
| Agent | See live preview while configuring | I know exactly what I'm sending |
| Agent | Change markup % and see prices update | I can adjust margins per client |
| Agent | Save quotes for later | I can track what I sent |
| Admin | Set default template | Team output is consistent |
| Admin | Upload agency logo | PDFs look branded |

---

## Interface Design

### Split-View Layout

The Quote Builder uses a **split-view** design with configuration on the left and live preview on the right:

```
┌─────────────────────────────────────────────────────────────────────────────┐
│  Quote Builder: Summer 2025 Promo              [Save Draft] [Download PDF]  │
├──────────────────────────┬──────────────────────────────────────────────────┤
│                          │                                                   │
│  CONFIGURATION PANEL     │           LIVE PREVIEW                           │
│  (Scrollable)            │           (A4 Paper Simulation)                  │
│                          │                                                   │
│  ┌────────────────────┐  │     ┌─────────────────────────────────────┐     │
│  │ 📋 Rate Cards      │  │     │                                     │     │
│  ├────────────────────┤  │     │     ┌───────────────────────┐      │     │
│  │ ☑ Grand Makkah    │  │     │     │   AGENCY LOGO         │      │     │
│  │ ☐ Pullman ZamZam  │  │     │     └───────────────────────┘      │     │
│  └────────────────────┘  │     │                                     │     │
│                          │     │     QUOTE #QT-2025-0042             │     │
│  ┌────────────────────┐  │     │     Prepared for: Al-Falah Travels  │     │
│  │ 💱 Currency & Price │  │     │     Date: Nov 25, 2025              │     │
│  ├────────────────────┤  │     │                                     │     │
│  │ Currency: USD  ▼   │  │     │     ─────────────────────────────   │     │
│  │ Markup:   10%  ▼   │  │     │                                     │     │
│  └────────────────────┘  │     │     Grand Makkah Hotel ★★★★★       │     │
│                          │     │     Makkah, Saudi Arabia            │     │
│  ┌────────────────────┐  │     │                                     │     │
│  │ 📄 Template        │  │     │     ┌───────┬───────┬───────┐      │     │
│  ├────────────────────┤  │     │     │ Season│ Quad  │Triple │      │     │
│  │ Layout: Grid  ▼    │  │     │     ├───────┼───────┼───────┤      │     │
│  └────────────────────┘  │     │     │ 01-15 │ $132  │ $165  │      │     │
│                          │     │     │ Jun   │       │       │      │     │
│  ┌────────────────────┐  │     │     └───────┴───────┴───────┘      │     │
│  │ 🎛️ Display Options │  │     │                                     │     │
│  ├────────────────────┤  │     │     ─────────────────────────────   │     │
│  │ ☑ Hotel Images    │  │     │     Terms & Conditions Apply        │     │
│  │ ☑ Meal Plan Column│  │     │     © 2025 My Travel Agency         │     │
│  │ ☑ Agency Footer   │  │     │                                     │     │
│  └────────────────────┘  │     └─────────────────────────────────────┘     │
│                          │                                                   │
│  ┌────────────────────┐  │          Page 1 of 2    [◀] [▶]                  │
│  │ 👤 Client Details  │  │                                                   │
│  ├────────────────────┤  │                                                   │
│  │ Name: [________]   │  │                                                   │
│  │ Email: [________]  │  │                                                   │
│  │ Ref #: QT-2025-42  │  │                                                   │
│  └────────────────────┘  │                                                   │
│                          │                                                   │
├──────────────────────────┴──────────────────────────────────────────────────┤
│                          Width: 350px                    Flex: 1            │
└─────────────────────────────────────────────────────────────────────────────┘
```

### Responsive Behavior

- **Desktop (>1200px):** Side-by-side as shown
- **Tablet (768-1200px):** Stacked vertically (config → preview)
- **Mobile (<768px):** Not prioritized (B2B desktop users)

---

## Configuration Options

### 1. Rate Card Selection

```html
<div class="config-section">
    <h4>📋 Select Rate Cards</h4>
    
    <!-- Search/Filter -->
    <input type="search" placeholder="Search hotels...">
    
    <!-- Rate Card List (HTMX-loaded) -->
    <div id="rate-card-list" hx-get="/Quote/RateCards" hx-trigger="load">
        <!-- Each item -->
        <label class="rate-card-item">
            <input type="checkbox" name="RateCardIds" value="1">
            <div class="rate-card-info">
                <strong>Grand Makkah Hotel</strong>
                <span class="meta">Summer 2025 • 4 seasons • USD</span>
            </div>
        </label>
        <!-- ... more items -->
    </div>
</div>
```

**Behavior:**
- Checkbox selection (multi-select allowed)
- Shows hotel name, rate card name, season count, currency
- Filter by hotel name or destination
- Changes trigger preview update

### 2. Currency & Pricing

```html
<div class="config-section">
    <h4>💱 Output Currency</h4>
    
    <div class="form-group">
        <label>Currency</label>
        <select name="Currency" hx-get="/Quote/Preview" hx-trigger="change">
            <option value="USD">USD - United States Dollar</option>
            <option value="EUR">EUR - Euro</option>
            <option value="GBP">GBP - British Pound</option>
        </select>
    </div>
    
    <div class="form-group">
        <label>Markup %</label>
        <input type="range" name="Markup" min="0" max="50" value="10"
               hx-get="/Quote/Preview" hx-trigger="change">
        <output>10%</output>
    </div>
    
    <!-- Conversion Preview -->
    <div class="conversion-preview">
        <small>Example: 100 SAR → <strong>$29.00</strong> (incl. 10% markup)</small>
    </div>
</div>
```

**Behavior:**
- Currency dropdown (from Currency master data)
- Markup slider with live percentage display
- Shows conversion example
- Changes trigger preview update

### 3. Template Selection

```html
<div class="config-section">
    <h4>📄 Template Layout</h4>
    
    <div class="template-options">
        <label class="template-option selected">
            <input type="radio" name="Template" value="grid" checked>
            <div class="template-preview">
                <img src="/img/template-grid.svg" alt="Grid">
                <span>Grid View</span>
            </div>
            <small>Best for multi-season contracts</small>
        </label>
        
        <label class="template-option">
            <input type="radio" name="Template" value="list">
            <div class="template-preview">
                <img src="/img/template-list.svg" alt="List">
                <span>List View</span>
            </div>
            <small>Best for simple quotes</small>
        </label>
        
        <label class="template-option">
            <input type="radio" name="Template" value="compact">
            <div class="template-preview">
                <img src="/img/template-compact.svg" alt="Compact">
                <span>Compact</span>
            </div>
            <small>One-page summary</small>
        </label>
    </div>
</div>
```

### 4. Display Options

```html
<div class="config-section">
    <h4>🎛️ Display Options</h4>
    
    <div class="toggle-row">
        <label class="toggle">
            <input type="checkbox" name="ShowImages" checked
                   hx-get="/Quote/Preview" hx-trigger="change">
            <span class="slider"></span>
        </label>
        <span>Show Hotel Images</span>
    </div>
    
    <div class="toggle-row">
        <label class="toggle">
            <input type="checkbox" name="ShowMealPlan" checked>
            <span class="slider"></span>
        </label>
        <span>Show Meal Plan Column</span>
    </div>
    
    <div class="toggle-row">
        <label class="toggle">
            <input type="checkbox" name="ShowFooter" checked>
            <span class="slider"></span>
        </label>
        <span>Show Agency Footer</span>
    </div>
    
    <div class="toggle-row">
        <label class="toggle">
            <input type="checkbox" name="ShowRoomDescriptions">
            <span class="slider"></span>
        </label>
        <span>Show Room Descriptions</span>
    </div>
</div>
```

### 5. Client Details

```html
<div class="config-section">
    <h4>👤 Client Details</h4>
    
    <div class="form-group">
        <label>Client Name</label>
        <input type="text" name="ClientName" 
               placeholder="e.g., Al-Falah Travels"
               hx-get="/Quote/Preview" hx-trigger="keyup changed delay:500ms">
    </div>
    
    <div class="form-group">
        <label>Client Email</label>
        <input type="email" name="ClientEmail" 
               placeholder="contact@client.com">
    </div>
    
    <div class="form-group">
        <label>Reference Number</label>
        <input type="text" name="ReferenceNumber" 
               value="QT-2025-0042" readonly>
        <small>Auto-generated. Click to customize.</small>
    </div>
    
    <div class="form-group">
        <label>Notes (appears on PDF)</label>
        <textarea name="Notes" rows="3"
                  placeholder="Special terms, validity period, etc."></textarea>
    </div>
</div>
```

---

## Template System

### Template Types

#### 1. Grid Template (Default)

**Best for:** Multi-season contracts, comprehensive rate sheets

```
┌─────────────────────────────────────────────────────────────┐
│  [LOGO]                           QUOTE #QT-2025-0042       │
│  Agency Name                      Date: Nov 25, 2025        │
│  123 Travel St, London            For: Al-Falah Travels     │
├─────────────────────────────────────────────────────────────┤
│                                                              │
│  GRAND MAKKAH HOTEL ★★★★★                                   │
│  Makkah, Saudi Arabia                                        │
│  [Hotel Image]  Bed & Breakfast Included                    │
│                                                              │
│  ┌──────────────────┬─────────┬─────────┬─────────┐        │
│  │ Season           │  Quad   │ Triple  │ Double  │        │
│  ├──────────────────┼─────────┼─────────┼─────────┤        │
│  │ Early Summer     │   $132  │   $165  │   $220  │        │
│  │ 01 Jun - 15 Jun  │         │         │         │        │
│  ├──────────────────┼─────────┼─────────┼─────────┤        │
│  │ Mid Summer       │   $143  │   $176  │   $231  │        │
│  │ 16 Jun - 30 Jun  │         │         │         │        │
│  ├──────────────────┼─────────┼─────────┼─────────┤        │
│  │ Peak Summer      │   $165  │   $198  │   $264  │        │
│  │ 01 Jul - 31 Jul  │         │         │         │        │
│  └──────────────────┴─────────┴─────────┴─────────┘        │
│                                                              │
│  * All rates per room, per night, in USD                    │
│                                                              │
├─────────────────────────────────────────────────────────────┤
│  Terms & Conditions Apply. Rates subject to availability.   │
│  © 2025 My Travel Agency | www.myagency.com | +1234567890   │
└─────────────────────────────────────────────────────────────┘
```

**Razor Template Structure:**
```cshtml
@model QuotePdfViewModel

<div class="pdf-page">
    <header class="pdf-header">
        <div class="agency-info">
            <img src="@Model.AgencyLogoUrl" class="agency-logo">
            <div>@Model.AgencyName</div>
            <div>@Model.AgencyAddress</div>
        </div>
        <div class="quote-info">
            <h2>QUOTE #@Model.ReferenceNumber</h2>
            <div>Date: @Model.CreatedAt.ToShortDateString()</div>
            <div>Prepared for: @Model.ClientName</div>
        </div>
    </header>
    
    @foreach(var hotel in Model.Hotels)
    {
        <section class="hotel-section">
            <div class="hotel-header">
                @if(Model.ShowImages && hotel.ImageUrl != null)
                {
                    <img src="@hotel.ImageUrl" class="hotel-image">
                }
                <div class="hotel-info">
                    <h3>@hotel.Name @(new string('★', hotel.Rating))</h3>
                    <div>@hotel.Destination</div>
                    @if(Model.ShowMealPlan)
                    {
                        <span class="meal-badge">@hotel.MealPlan</span>
                    }
                </div>
            </div>
            
            <table class="rate-grid">
                <thead>
                    <tr>
                        <th>Season / Dates</th>
                        @foreach(var roomType in hotel.RoomTypes)
                        {
                            <th>@roomType.Name</th>
                        }
                    </tr>
                </thead>
                <tbody>
                    @foreach(var season in hotel.Seasons)
                    {
                        <tr>
                            <td class="season-cell">
                                <strong>@season.Name</strong><br>
                                <small>@season.StartDate - @season.EndDate</small>
                            </td>
                            @foreach(var rate in season.Rates)
                            {
                                <td class="rate-cell">
                                    @Model.FormatPrice(rate.SellingPrice)
                                </td>
                            }
                        </tr>
                    }
                </tbody>
            </table>
        </section>
    }
    
    @if(Model.Notes != null)
    {
        <section class="notes">
            <strong>Notes:</strong> @Model.Notes
        </section>
    }
    
    @if(Model.ShowFooter)
    {
        <footer class="pdf-footer">
            @Html.Raw(Model.AgencyFooterText)
        </footer>
    }
</div>
```

#### 2. List Template

**Best for:** Simple quotes, single-season, few room types

```
┌─────────────────────────────────────────────────────────────┐
│  [LOGO]                           QUOTE #QT-2025-0042       │
├─────────────────────────────────────────────────────────────┤
│                                                              │
│  GRAND MAKKAH HOTEL                                         │
│  Makkah • ★★★★★ • Bed & Breakfast                          │
│                                                              │
│  ┌─────────────────────────────────────────────────────┐    │
│  │  QUAD ROOM                                          │    │
│  │  ─────────────────────────────────────────────────  │    │
│  │  01 Jun - 15 Jun ............................ $132  │    │
│  │  16 Jun - 30 Jun ............................ $143  │    │
│  │  01 Jul - 31 Jul ............................ $165  │    │
│  └─────────────────────────────────────────────────────┘    │
│                                                              │
│  ┌─────────────────────────────────────────────────────┐    │
│  │  TRIPLE ROOM                                        │    │
│  │  ─────────────────────────────────────────────────  │    │
│  │  01 Jun - 15 Jun ............................ $165  │    │
│  │  16 Jun - 30 Jun ............................ $176  │    │
│  │  01 Jul - 31 Jul ............................ $198  │    │
│  └─────────────────────────────────────────────────────┘    │
│                                                              │
└─────────────────────────────────────────────────────────────┘
```

#### 3. Compact Template

**Best for:** Quick reference, email attachments, summary sheets

```
┌─────────────────────────────────────────────────────────────┐
│  MY TRAVEL AGENCY              Rate Card Summary            │
├─────────────────────────────────────────────────────────────┤
│                                                              │
│  Grand Makkah Hotel            Summer 2025                  │
│  ────────────────────────────────────────────────────────   │
│  Quad: $132 - $165 | Triple: $165 - $198 | Double: $220+   │
│                                                              │
│  Pullman ZamZam                Summer 2025                  │
│  ────────────────────────────────────────────────────────   │
│  Quad: $150 - $180 | Triple: $185 - $220 | Double: $250+   │
│                                                              │
│  * Rates per room/night in USD. B&B included.              │
│  * Valid: Jun 1 - Aug 31, 2025. Subject to availability.   │
│                                                              │
└─────────────────────────────────────────────────────────────┘
```

---

## Live Preview

### HTMX-Powered Updates

The preview updates automatically when any configuration changes:

```html
<!-- Preview Container -->
<div id="preview-container" class="preview-pane">
    <div class="paper-container">
        <div id="pdf-preview" 
             hx-get="/Quote/Preview"
             hx-trigger="configChanged from:body"
             hx-include="[name^='Quote']"
             hx-swap="innerHTML">
            <!-- Rendered PDF preview HTML -->
        </div>
    </div>
    
    <!-- Page Navigation (for multi-page) -->
    <div class="page-nav">
        <span>Page <span id="currentPage">1</span> of <span id="totalPages">2</span></span>
        <button onclick="prevPage()">◀</button>
        <button onclick="nextPage()">▶</button>
    </div>
</div>
```

### Event Flow

```
User changes config
       ↓
Input fires hx-trigger
       ↓
HTMX sends GET /Quote/Preview
       ↓
Server renders preview HTML
(with converted prices)
       ↓
Response swaps into #pdf-preview
       ↓
User sees updated preview
```

### Preview Controller Action

```csharp
[HttpGet]
public async Task<IActionResult> Preview(QuoteConfigDto config)
{
    var viewModel = await BuildPreviewViewModel(config);
    
    return SwapView("_QuotePreview", viewModel);
}

private async Task<QuotePdfViewModel> BuildPreviewViewModel(QuoteConfigDto config)
{
    // 1. Load selected rate cards
    var rateCards = await _context.RateCards
        .Include(r => r.InventoryItem)
        .Include(r => r.Seasons)
            .ThenInclude(s => s.Rates)
        .Where(r => config.RateCardIds.Contains(r.Id))
        .ToListAsync();
    
    // 2. Load currency data
    var outputCurrency = await _context.Currencies
        .FindAsync(config.Currency);
    
    // 3. Load agency settings
    var agency = await _context.AgencySettings.FirstAsync();
    
    // 4. Build view model with converted prices
    return new QuotePdfViewModel
    {
        ClientName = config.ClientName,
        ReferenceNumber = config.ReferenceNumber ?? GenerateRef(),
        Template = config.Template,
        ShowImages = config.ShowImages,
        ShowMealPlan = config.ShowMealPlan,
        ShowFooter = config.ShowFooter,
        AgencyName = agency.AgencyName,
        AgencyLogoUrl = agency.LogoUrl,
        AgencyFooterText = agency.PdfFooterText,
        Hotels = rateCards.Select(rc => MapToHotelDto(rc, config.Markup, outputCurrency)).ToList()
    };
}
```

---

## PDF Generation

### Generation Flow

```
┌─────────────────┐     ┌─────────────────┐     ┌─────────────────┐
│  User clicks    │────▶│  Server builds  │────▶│  Puppeteer      │
│  "Download PDF" │     │  full HTML page │     │  renders PDF    │
└─────────────────┘     └─────────────────┘     └─────────────────┘
                                                        │
                                                        ▼
                                               ┌─────────────────┐
                                               │  Browser        │
                                               │  downloads file │
                                               └─────────────────┘
```

### PDF Service Enhancement

```csharp
public class QuotePdfService
{
    private readonly BrowserService _browserService;
    private readonly ViewRenderService _viewRenderService;
    private readonly IWebHostEnvironment _env;
    
    public async Task<byte[]> GenerateQuotePdfAsync(QuotePdfViewModel model)
    {
        // 1. Select template based on type
        var templateName = model.Template switch
        {
            "grid" => "PdfTemplateGrid",
            "list" => "PdfTemplateList",
            "compact" => "PdfTemplateCompact",
            _ => "PdfTemplateGrid"
        };
        
        // 2. Render Razor template to HTML string
        var html = await _viewRenderService.RenderToStringAsync(
            $"Quote/{templateName}", 
            model
        );
        
        // 3. Inject base URL for images
        html = html.Replace("src=\"/", $"src=\"{_env.WebRootPath}/");
        
        // 4. Generate PDF with Puppeteer
        var pdfBytes = await _browserService.GeneratePdfAsync(html, new PdfOptions
        {
            Format = PaperFormat.A4,
            PrintBackground = true,
            MarginOptions = new MarginOptions
            {
                Top = "10mm",
                Bottom = "10mm",
                Left = "10mm",
                Right = "10mm"
            }
        });
        
        return pdfBytes;
    }
}
```

### PDF Styling Considerations

Since Puppeteer renders HTML to PDF, the templates need print-specific CSS:

```css
/* _QuotePdf.css - Included in all PDF templates */

@page {
    size: A4;
    margin: 10mm;
}

@media print {
    .no-print { display: none; }
    
    .pdf-page {
        width: 190mm;
        min-height: 277mm;
        padding: 0;
        margin: 0;
        font-family: 'Inter', sans-serif;
        font-size: 10pt;
        color: #1F2937;
    }
    
    .page-break {
        page-break-after: always;
    }
    
    .pdf-header {
        display: flex;
        justify-content: space-between;
        border-bottom: 2px solid var(--primary-color, #10B981);
        padding-bottom: 10px;
        margin-bottom: 20px;
    }
    
    .agency-logo {
        max-height: 50px;
        max-width: 150px;
    }
    
    .rate-grid {
        width: 100%;
        border-collapse: collapse;
        margin: 15px 0;
    }
    
    .rate-grid th {
        background-color: #1F2937;
        color: white;
        padding: 8px 10px;
        text-align: center;
        font-weight: 600;
    }
    
    .rate-grid td {
        padding: 8px 10px;
        border-bottom: 1px solid #E5E7EB;
    }
    
    .rate-cell {
        text-align: center;
        font-weight: 500;
    }
    
    .pdf-footer {
        position: fixed;
        bottom: 0;
        left: 0;
        right: 0;
        padding: 10px 0;
        border-top: 1px solid #E5E7EB;
        font-size: 8pt;
        color: #6B7280;
        text-align: center;
    }
}
```

---

## Data Model

### Updated Quote Entity

```csharp
public class Quote
{
    public int Id { get; set; }
    
    // Client Info
    public required string ClientName { get; set; }
    public string? ClientEmail { get; set; }
    public required string ReferenceNumber { get; set; }
    
    // Pricing
    public required string OutputCurrency { get; set; }  // FK to Currency
    public decimal MarkupPercentage { get; set; } = 10m;
    
    // Display Options
    public string TemplateType { get; set; } = "grid";  // grid, list, compact
    public bool ShowImages { get; set; } = true;
    public bool ShowMealPlan { get; set; } = true;
    public bool ShowFooter { get; set; } = true;
    public bool ShowRoomDescriptions { get; set; } = false;
    
    // Custom Content
    public string? Notes { get; set; }
    public string? CustomHeaderHtml { get; set; }
    
    // Metadata
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public int? CreatedByUserId { get; set; }
    
    // Navigation
    public ICollection<QuoteRateCard> RateCards { get; set; } = new List<QuoteRateCard>();
    public ApplicationUser? CreatedBy { get; set; }
}

// Junction table for many-to-many Quote <-> RateCard
public class QuoteRateCard
{
    public int QuoteId { get; set; }
    public int RateCardId { get; set; }
    public int SortOrder { get; set; }
    
    public Quote? Quote { get; set; }
    public RateCard? RateCard { get; set; }
}
```

### QuotePdfViewModel (for rendering)

```csharp
public class QuotePdfViewModel
{
    // Quote Info
    public string ReferenceNumber { get; set; }
    public string ClientName { get; set; }
    public string? ClientEmail { get; set; }
    public DateTime CreatedAt { get; set; }
    public string? Notes { get; set; }
    
    // Display Options
    public string Template { get; set; }
    public bool ShowImages { get; set; }
    public bool ShowMealPlan { get; set; }
    public bool ShowFooter { get; set; }
    
    // Agency Branding
    public string AgencyName { get; set; }
    public string? AgencyLogoUrl { get; set; }
    public string? AgencyAddress { get; set; }
    public string? AgencyFooterText { get; set; }
    public string PrimaryColor { get; set; } = "#10B981";
    
    // Currency
    public string CurrencyCode { get; set; }
    public string CurrencySymbol { get; set; }
    
    // Rate Data (with converted prices)
    public List<QuoteHotelDto> Hotels { get; set; }
    
    public string FormatPrice(decimal amount) 
        => $"{CurrencySymbol}{amount:N0}";
}

public class QuoteHotelDto
{
    public string Name { get; set; }
    public string? Destination { get; set; }
    public string? ImageUrl { get; set; }
    public int Rating { get; set; }
    public string? MealPlan { get; set; }
    
    public List<QuoteRoomTypeDto> RoomTypes { get; set; }
    public List<QuoteSeasonDto> Seasons { get; set; }
}

public class QuoteSeasonDto
{
    public string Name { get; set; }
    public string StartDate { get; set; }
    public string EndDate { get; set; }
    public List<QuoteRateDto> Rates { get; set; }
}

public class QuoteRateDto
{
    public string RoomTypeName { get; set; }
    public decimal CostPrice { get; set; }      // Original
    public decimal SellingPrice { get; set; }   // Converted + markup
}
```

---

## Implementation Checklist

### Phase 4.1: Quote Entity Updates
- [ ] Add `ReferenceNumber` field with auto-generation
- [ ] Add `TemplateType` enum/string field
- [ ] Add `Notes` field
- [ ] Create `QuoteRateCard` junction entity
- [ ] Remove old `QuoteLineItem` (or keep for backwards compat)
- [ ] Migration: Update database schema

### Phase 4.2: Rate Card Selector
- [ ] Create `_RateCardSelector.cshtml` partial
- [ ] Add checkbox list with hotel info display
- [ ] Add search/filter functionality
- [ ] Wire up to trigger preview updates

### Phase 4.3: Configuration Panel
- [ ] Build currency dropdown (from Currency table)
- [ ] Build markup slider with live display
- [ ] Build template radio buttons with visual previews
- [ ] Build display option toggles
- [ ] Build client details form

### Phase 4.4: Live Preview
- [ ] Create `_QuotePreview.cshtml` partial
- [ ] Add `Preview` action to QuoteController
- [ ] Wire all config inputs to trigger preview refresh
- [ ] Implement page navigation for multi-page previews

### Phase 4.5: PDF Templates
- [ ] Create `PdfTemplateGrid.cshtml`
- [ ] Create `PdfTemplateList.cshtml`
- [ ] Create `PdfTemplateCompact.cshtml`
- [ ] Create shared `_QuotePdf.css` stylesheet
- [ ] Test print rendering with various data sizes

### Phase 4.6: PDF Generation
- [ ] Create `QuotePdfService` class
- [ ] Update `QuoteController.DownloadPdf` to use new service
- [ ] Add agency branding injection
- [ ] Test PDF output quality

### Phase 4.7: Events & Polish
- [ ] Add `AppEvents.Quote.Created`
- [ ] Add `AppEvents.Quote.Downloaded`
- [ ] Add loading states during preview generation
- [ ] Add error handling for missing rate cards
- [ ] Add "Save Draft" functionality

---

## Success Criteria

1. **Speed:** Generate a 3-hotel quote in under 30 seconds
2. **Accuracy:** All prices correctly converted and marked up
3. **Quality:** PDF looks professional on print
4. **Flexibility:** All 3 templates render correctly
5. **Branding:** Agency logo/colors appear in output
6. **UX:** Preview updates in under 500ms

---

## Future Enhancements (Post-MVP)

- [ ] **Email Integration:** Send PDF directly to client email
- [ ] **Quote History:** View/duplicate past quotes
- [ ] **Template Designer:** Drag-and-drop PDF layout editor
- [ ] **Watermarks:** "DRAFT" or "TRIAL VERSION" overlays
- [ ] **Digital Signature:** Sign quotes electronically
- [ ] **Validity Tracking:** Auto-expire quotes after X days

---

*Document Version: 1.0*  
*Author: AgencyCardPro Team*
