# AgencyCardPro Product Roadmap

> **Target Market**: Small-medium South African travel agencies (1-10 staff)  
> **Pricing Strategy**: R599-R1,499/month with 95%+ margin  
> **Philosophy**: High value, amazing UX, smart integrations (no cost bleed)

---

## Current State (December 2024)

### ✅ What's Built & Working

| Module | Status | Description |
|--------|--------|-------------|
| **Inventory** | ✅ Complete | Hotels, Flights, Excursions, Transfers, Visas with destinations, ratings, suppliers |
| **Rate Cards** | ✅ Complete | Seasonal pricing, room types, meal plans, validity dates, 11 pre-built templates |
| **Quote Builder** | ✅ Complete | Drag-drop selection, live preview, travel date filtering, per-item notes/markup |
| **PDF Generation** | ✅ Complete | 6 templates (Grid, List, Compact, Modern, Elegant, Executive) via QuestPDF |
| **Multi-Currency** | ✅ Complete | Frankfurter API conversion, per-currency rounding, markup calculation |
| **Email Integration** | ✅ Complete | Amazon SES, PDF attachment, branded templates, send history |
| **Client Database** | ✅ Complete | Contact management, quote history per client, quick-create |
| **User Management** | ✅ Complete | Admin/Agent roles, granular permissions, audit logging |
| **Agency Branding** | ✅ Complete | Logo, colors, footer text, PDF customization |
| **Dashboard** | ✅ Complete | Activity feed, stats, email analytics, system health |
| **Quote Versioning** | ✅ Complete | Version history, compare, restore previous versions |
| **Rate Card Templates** | ✅ Complete | 11 templates for quick setup |

### 🔴 Critical Gaps for Day-to-Day Use

| Gap | Impact | User Pain |
|-----|--------|-----------|
| **No bookings** | Quote-only tool | "I still need Excel to track confirmed bookings" |
| **No payment tracking** | Can't track deposits | "Who paid? Who owes us?" asked 10x daily |
| **No supplier tracking** | Rates exist in vacuum | "What do I owe Kruger Lodge?" - unknown |
| **No calendar view** | No date visibility | "What bookings do I have in March?" |
| **No onboarding** | Steep learning curve | New users don't know where to start |

---

## Pricing Tiers (Revised)

```
┌─────────────────────────────────────────────────────────────────────┐
│  STARTER                 R599/month                                 │
│  ───────────────────────────────────────────────────────────────    │
│  • 3 users                                                          │
│  • Rate cards + Quotes + PDF generation                             │
│  • Email quotes (unlimited via SES)                                 │
│  • Client database                                                  │
│  • Basic dashboard                                                  │
│  • WhatsApp click-to-chat links (free)                              │
│  • Guided onboarding wizard                                         │
│                                                                     │
│  YOUR COST: ~€1.50/tenant (~R30)                                    │
│  YOUR MARGIN: ~R569 (95%)                                           │
└─────────────────────────────────────────────────────────────────────┘

┌─────────────────────────────────────────────────────────────────────┐
│  PROFESSIONAL            R999/month                    ⭐ POPULAR   │
│  ───────────────────────────────────────────────────────────────    │
│  Everything in Starter PLUS:                                        │
│  • 10 users                                                         │
│  • Bookings module + Payment tracking                               │
│  • Calendar view                                                    │
│  • Invoicing (PDF)                                                  │
│  • Supplier payment tracking                                        │
│  • Quote versioning                                                 │
│  • Full audit logging                                               │
│  • WhatsApp API integration (BYOK)                                  │
│                                                                     │
│  YOUR COST: ~€2/tenant (~R40)                                       │
│  YOUR MARGIN: ~R959 (96%)                                           │
└─────────────────────────────────────────────────────────────────────┘

┌─────────────────────────────────────────────────────────────────────┐
│  AGENCY+                 R1,499/month                               │
│  ───────────────────────────────────────────────────────────────    │
│  Everything in Professional PLUS:                                   │
│  • Unlimited users                                                  │
│  • Custom PDF template builder                                      │
│  • API access                                                       │
│  • Priority support (WhatsApp direct line)                          │
│  • Early access to new features                                     │
│  • White-label option                                               │
│                                                                     │
│  YOUR COST: ~€2.50/tenant (~R50)                                    │
│  YOUR MARGIN: ~R1,449 (97%)                                         │
└─────────────────────────────────────────────────────────────────────┘
```

---

## Integration Cost Strategy

### ❌ Avoid: Direct Cost Pass-Through
Don't pay for API calls and hope to recoup. Unpredictable costs kill margins.

### ✅ Use: BYOK (Bring Your Own Key) Model
Agency provides their own API credentials. You provide the integration.

| Integration | Model | Agency Cost | Your Cost |
|-------------|-------|-------------|-----------|
| **WhatsApp Business API** | BYOK | Meta rates (~R0.40-0.80/msg) | Zero |
| **SMS (BulkSMS/Clickatell)** | BYOK | Their account rates | Zero |
| **Email (SES)** | Included | Free (included in subscription) | ~R0.01/email |

### Alternative: Pre-Purchased Credits
For agencies who don't want BYOK complexity:
- 100 WhatsApp credits: R150 (R1.50 each)
- 500 WhatsApp credits: R600 (R1.20 each)
- 1000 WhatsApp credits: R900 (R0.90 each)

You buy bulk from provider at R0.50, sell at R0.90-1.50. Protected margin.

---

## Phase 0: UX Excellence (2-3 weeks)
**Priority**: 🔴 Critical  
**Goal**: Make existing features discoverable and delightful

### 0.1 Onboarding Wizard
First-time users see a step-by-step setup wizard.

```
┌─────────────────────────────────────────────────────────────────────┐
│  ONBOARDING WIZARD (5 steps, ~10 minutes)                           │
├─────────────────────────────────────────────────────────────────────┤
│                                                                     │
│  Step 1: Welcome & Agency Setup                                     │
│  ────────────────────────────────                                   │
│  • Agency name                                                      │
│  • Upload logo (drag-drop or click)                                 │
│  • Primary brand color (color picker)                               │
│  • Contact details (phone, email, address)                          │
│  • "This will appear on your quotes"                                │
│                                                                     │
│  Step 2: Your First Supplier                                        │
│  ────────────────────────────────                                   │
│  • Add one supplier to understand the concept                       │
│  • Name, contact person, email                                      │
│  • "You can add more later"                                         │
│                                                                     │
│  Step 3: Your First Inventory Item                                  │
│  ────────────────────────────────                                   │
│  • Choose type: Hotel / Flight / Excursion                          │
│  • Add one item (e.g., "Kruger Safari Lodge")                       │
│  • Link to supplier                                                 │
│  • Destination, star rating                                         │
│                                                                     │
│  Step 4: Your First Rate Card                                       │
│  ────────────────────────────────                                   │
│  • Create rate card for the inventory item                          │
│  • Choose a template (e.g., "Safari Lodge 4-Season")                │
│  • Enter sample rates                                               │
│  • "Rates can be updated anytime"                                   │
│                                                                     │
│  Step 5: Generate Your First Quote                                  │
│  ────────────────────────────────                                   │
│  • Select the rate card just created                                │
│  • Set client name, travel dates                                    │
│  • Preview PDF                                                      │
│  • 🎉 "Congratulations! Your first quote is ready"                  │
│                                                                     │
│  [Skip Onboarding] [← Back] [Next →]                                │
│                                                                     │
└─────────────────────────────────────────────────────────────────────┘
```

**Technical Implementation**:
- `OnboardingStep` enum in AgencySettings
- Server tracks progress via SwapState, resumes where user left off
- Each step is a partial loaded via `hx-get`, form submits via `hx-post`
- Progress saved on each step completion (no client-side state)
- Can be skipped but shows "Complete Setup" reminder in sidebar
- Completion triggers `OnboardingEvents.Completed` → handlers update dashboard

### 0.2 Interactive Feature Tours
Contextual tooltips that highlight features when user first visits a page.

```
┌─────────────────────────────────────────────────────────────────────┐
│  TOUR: Quote Builder (first visit)                                  │
├─────────────────────────────────────────────────────────────────────┤
│                                                                     │
│  Tooltip 1 (Rate Card Selector):                                    │
│  "Search and filter rate cards here. Drag items to the quote."      │
│  [Got it] [Skip tour]                                               │
│                                                                     │
│  Tooltip 2 (Quote Preview):                                         │
│  "See your quote update in real-time as you add items."             │
│  [Got it] [Skip tour]                                               │
│                                                                     │
│  Tooltip 3 (Travel Dates):                                          │
│  "Set travel dates to only show rates valid for those dates."       │
│  [Got it] [Skip tour]                                               │
│                                                                     │
│  Tooltip 4 (Generate PDF):                                          │
│  "When ready, generate a professional PDF to send to your client."  │
│  [Finish tour]                                                      │
│                                                                     │
└─────────────────────────────────────────────────────────────────────┘
```

**Tours for**:
- Dashboard (first login after onboarding)
- Rate Card Editor (first rate card edit)
- Quote Builder (first quote)
- Client Database (first client view)
- Settings (first settings visit)

**Technical Implementation**:
- `TourProgress` JSON field in User entity (tracks completed tours)
- Tours load via HTMX partial: `hx-get="/Tour/Current" hx-trigger="load"`
- Each tooltip step is server-rendered, "Got it" posts to advance
- No JS library needed — pure HTMX + CSS positioning
- User can restart tours from Settings via `hx-post="/Tour/Reset"`

### 0.3 Empty States with Actions
Every empty list shows helpful guidance, not just "No items found".

```
┌─────────────────────────────────────────────────────────────────────┐
│  EMPTY STATE: No Rate Cards                                         │
├─────────────────────────────────────────────────────────────────────┤
│                                                                     │
│                        📋                                           │
│                                                                     │
│              No rate cards yet                                      │
│                                                                     │
│   Rate cards store your supplier pricing. Create one to start       │
│   generating professional quotes.                                   │
│                                                                     │
│   [+ Create Your First Rate Card]                                   │
│                                                                     │
│   ─────────────────────────────────────────────                     │
│   💡 Tip: Use a template for faster setup                           │
│   We have 11 templates for hotels, flights, and more.               │
│                                                                     │
└─────────────────────────────────────────────────────────────────────┘
```

**Empty states for**:
- Rate Cards → "Create your first rate card"
- Quotes → "Build your first quote"
- Clients → "Add your first client"
- Inventory → "Add your first hotel/excursion"
- Suppliers → "Add your first supplier"

### 0.4 Contextual Help
Help icons (?) next to complex fields that show inline explanations.

```html
<!-- Help trigger loads tooltip partial -->
<label>
  Markup Percentage
  <button class="help-trigger" 
          hx-get="/Help/Markup" 
          hx-target="#help-popup"
          hx-swap="innerHTML">?</button>
</label>

<!-- Popup container in layout -->
<div id="help-popup" class="help-tooltip"></div>
```

```csharp
// HelpController returns partials
public IActionResult Markup() => SwapView("_HelpMarkup");
```

**Help topics**:
- Markup vs Commission
- Rate Card Activation modes
- Currency conversion
- Season date overlaps
- Quote status workflow

### 0.5 Keyboard Shortcuts
Power users love shortcuts.

| Shortcut | Action |
|----------|--------|
| `Ctrl+N` | New quote |
| `Ctrl+S` | Save current form |
| `Ctrl+K` | Quick search (spotlight) |
| `Escape` | Close modal |
| `?` | Show shortcuts help |

**Spotlight Search** (`Ctrl+K`):
```html
<!-- Spotlight modal loaded via HTMX -->
<div id="spotlight-container"></div>

<!-- Keyboard handler in layout.js triggers load -->
<script>
document.addEventListener('keydown', e => {
    if (e.ctrlKey && e.key === 'k') {
        e.preventDefault();
        htmx.ajax('GET', '/Search/Spotlight', '#spotlight-container');
    }
});
</script>
```

```html
<!-- _Spotlight.cshtml partial -->
<div class="spotlight-backdrop" onclick="if(event.target === this) this.remove()">
    <div class="spotlight-dialog">
        <input type="text" 
               name="q" 
               placeholder="Search anything..."
               hx-get="/Search/Results"
               hx-trigger="keyup changed delay:200ms"
               hx-target="#spotlight-results"
               autofocus />
        <div id="spotlight-results"></div>
    </div>
</div>
```

### 0.6 Progress Indicators
Show setup completeness to encourage full configuration.

```
┌─────────────────────────────────────────────────────────────────────┐
│  DASHBOARD: Setup Progress Widget                                   │
├─────────────────────────────────────────────────────────────────────┤
│                                                                     │
│  🚀 Complete Your Setup                     75% Complete            │
│  ████████████████████░░░░░░░                                        │
│                                                                     │
│  ✅ Agency branding configured                                      │
│  ✅ First supplier added                                            │
│  ✅ First inventory item created                                    │
│  ⬜ Upload your logo                        [Upload Now]            │
│  ⬜ Create your first quote                 [Create Quote]          │
│                                                                     │
│  [Dismiss]                                                          │
│                                                                     │
└─────────────────────────────────────────────────────────────────────┘
```

### 0.7 Success Celebrations
Micro-animations that reward users.

- **First quote created**: Confetti animation + "Your first quote! 🎉"
- **First email sent**: "Quote sent successfully! ✉️"
- **First client added**: "Client database started! 👥"
- **Milestone: 10 quotes**: "You've created 10 quotes! You're a pro! 🏆"
- **Milestone: First month**: "1 month with AgencyCardPro! Thanks for being with us 💚"

---

## Phase 1: Bookings Module (4-6 weeks)
**Priority**: 🔴 Critical  
**Goal**: Convert quotes to tracked bookings

### 1.1 Quote → Booking Conversion

```
┌─────────────────────────────────────────────────────────────────────┐
│  QUOTE DETAIL PAGE                                                  │
├─────────────────────────────────────────────────────────────────────┤
│                                                                     │
│  Quote QT-2025-0042                         Status: Sent            │
│  Client: Safari Adventures Ltd                                      │
│  Created: 5 Dec 2025                                                │
│                                                                     │
│  [📧 Resend Email] [📄 Download PDF] [✅ Convert to Booking]        │
│                                                                     │
│  ───────────────────────────────────────────────────────────────    │
│  When "Convert to Booking" is clicked:                              │
│                                                                     │
│  ┌─────────────────────────────────────────────────────────────┐    │
│  │  Convert to Booking                                         │    │
│  │                                                             │    │
│  │  This quote will become booking: BK-2025-0018              │    │
│  │                                                             │    │
│  │  Travel Dates: 15 Mar 2025 → 22 Mar 2025                   │    │
│  │  Client: Safari Adventures Ltd                              │    │
│  │  Total: R45,500                                            │    │
│  │                                                             │    │
│  │  ⚠️ This action cannot be undone.                          │    │
│  │                                                             │    │
│  │  [Cancel] [Convert to Booking]                             │    │
│  └─────────────────────────────────────────────────────────────┘    │
│                                                                     │
└─────────────────────────────────────────────────────────────────────┘
```

### 1.2 Booking Entity & Module Structure

```
Modules/Bookings/
├── Entities/
│   ├── Booking.cs
│   ├── BookingItem.cs
│   └── BookingPayment.cs
├── Services/
│   ├── BookingDtos.cs
│   └── BookingService.cs
├── Events/
│   ├── BookingEvents.cs        # [SwapEventSource]
│   ├── BookingEventConfig.cs   # ISwapEventConfig
│   └── BookingHandlers.cs      # [SwapHandler] classes
├── Controllers/
│   └── BookingController.cs    # Inherits SwapController
├── Views/
│   ├── Index.cshtml
│   ├── Detail.cshtml
│   ├── _BookingList.cshtml
│   ├── _BookingCard.cshtml
│   ├── _BookingItems.cshtml
│   ├── _PaymentList.cshtml
│   ├── _AddPaymentModal.cshtml
│   ├── ViewSources.cs
│   └── ElementSources.cs
├── BookingsModule.cs
└── BookingsViewLocationExpander.cs
```

```csharp
public class Booking
{
    public int Id { get; set; }
    public int QuoteId { get; set; }
    public Quote Quote { get; set; }
    
    public string BookingRef { get; set; }  // BK-2025-0001
    public BookingStatus Status { get; set; }
    
    // Client (copied from quote, can be edited)
    public int? ClientId { get; set; }
    public Client? Client { get; set; }
    public string ClientName { get; set; }
    public string? ClientEmail { get; set; }
    public string? ClientPhone { get; set; }
    
    // Travel dates
    public DateTime TravelStartDate { get; set; }
    public DateTime TravelEndDate { get; set; }
    
    // Financials
    public decimal TotalCost { get; set; }
    public decimal TotalSelling { get; set; }
    public string CurrencyCode { get; set; }
    
    // Notes
    public string? InternalNotes { get; set; }
    public string? ClientNotes { get; set; }
    
    // Timestamps
    public DateTime CreatedAt { get; set; }
    public DateTime? ConfirmedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public DateTime? CancelledAt { get; set; }
    
    // Navigation
    public List<BookingItem> Items { get; set; }
    public List<BookingPayment> Payments { get; set; }
}

public enum BookingStatus
{
    Pending,
    Confirmed,
    InProgress,
    Completed,
    Cancelled
}
```

### 1.3 Booking Events (Distributed Handlers)

```csharp
// Events/BookingEvents.cs
[SwapEventSource]
public static partial class BookingEvents
{
    public const string Booking_Created = "booking.created";
    public const string Booking_Status_Changed = "booking.status.changed";
    public const string Booking_Item_Confirmed = "booking.item.confirmed";
    public const string Booking_Payment_Added = "booking.payment.added";
}

// Events/BookingHandlers.cs
[SwapHandler]
public class BookingListHandler : ISwapEventHandler<BookingCreatedEvent>
{
    public async Task HandleAsync(SwapResponseBuilder response, BookingCreatedEvent evt)
    {
        var bookings = await _service.GetRecentAsync();
        response.WithOobSwap(BookingElements.List, "_BookingList", bookings, SwapMode.InnerHTML);
    }
}

[SwapHandler]
public class DashboardStatsHandler : ISwapEventHandler<BookingCreatedEvent>
{
    public async Task HandleAsync(SwapResponseBuilder response, BookingCreatedEvent evt)
    {
        var stats = await _dashboardService.GetStatsAsync();
        response.WithOobSwap(DashboardElements.Stats, "_DashboardStats", stats);
    }
}

[SwapHandler]
public class PaymentSummaryHandler : ISwapEventHandler<BookingPaymentAddedEvent>
{
    public async Task HandleAsync(SwapResponseBuilder response, BookingPaymentAddedEvent evt)
    {
        var booking = await _service.GetByIdAsync(evt.BookingId);
        response.WithOobSwap(BookingElements.PaymentSummary, "_PaymentSummary", booking);
    }
}
```

### 1.4 Bookings List View (HTMX Patterns)

```html
<!-- Index.cshtml -->
<div class="page-header">
    <h1>📅 Bookings</h1>
    <button hx-get="/Booking/CreateModal" 
            hx-target="#modal-container">+ New from Quote</button>
</div>

<!-- Filters partial - refreshes list on change -->
<div id="@BookingElements.Filters"
     hx-get="/Booking/Filters"
     hx-trigger="load">
</div>

<!-- List refreshes on filter change and CRUD events -->
<div id="@BookingElements.List"
     hx-get="/Booking/List"
     hx-trigger="load, @BookingEvents.Booking.Created from:body, @BookingEvents.Booking.Status.Changed from:body"
     hx-include="#@BookingElements.Filters">
    Loading...
</div>

<!-- Pagination -->
<div id="@BookingElements.Pagination"
     hx-get="/Booking/Pagination"
     hx-trigger="@BookingEvents.Booking.Created from:body">
</div>
```

### 1.5 Booking Detail View (Event-Driven)

```html
<!-- Detail.cshtml -->
<div class="booking-detail">
    <!-- Status dropdown - server-driven -->
    <div class="status-section">
        <span class="status-badge @Model.Status.ToLower()">@Model.Status</span>
        <details class="dropdown">
            <summary class="btn-link">Change Status</summary>
            <div class="dropdown-menu">
                <button hx-post="/Booking/@Model.Id/Status/Confirmed" 
                        hx-swap="none">Mark Confirmed</button>
                <button hx-post="/Booking/@Model.Id/Status/Completed" 
                        hx-swap="none">Mark Completed</button>
            </div>
        </details>
    </div>
    
    <!-- Items section - refreshes on item events -->
    <div id="@BookingElements.Items"
         hx-get="/Booking/@Model.Id/Items"
         hx-trigger="load, @BookingEvents.Booking.Item.Confirmed from:body">
    </div>
    
    <!-- Payments section - refreshes on payment events -->
    <div id="@BookingElements.Payments"
         hx-get="/Booking/@Model.Id/Payments"
         hx-trigger="load, @BookingEvents.Booking.Payment.Added from:body">
    </div>
    
    <!-- Payment summary - updated by handler -->
    <div id="@BookingElements.PaymentSummary">
        @await Html.PartialAsync("_PaymentSummary", Model)
    </div>
</div>
```

```csharp
// BookingController.cs
public class BookingController : SwapController
{
    [HttpPost("{id}/Status/{status}")]
    public async Task<IActionResult> ChangeStatus(int id, BookingStatus status)
    {
        await _service.ChangeStatusAsync(id, status);
        
        return this.SwapResponse()
            .WithTrigger(BookingEvents.Booking.Status.Changed, new { id, status })
            .WithSuccessToast($"Status changed to {status}")
            .Build();
    }
    
    [HttpPost("{id}/AddPayment")]
    public async Task<IActionResult> AddPayment(int id, AddPaymentDto dto)
    {
        if (!ModelState.IsValid)
            return this.SwapResponse()
                .WithValidationErrors(ModelState)
                .Build();
        
        await _service.AddPaymentAsync(id, dto);
        
        return this.SwapResponse()
            .WithTrigger(BookingEvents.Booking.Payment.Added, new { BookingId = id })
            .WithSuccessToast("Payment recorded")
            .Build();
        // PaymentSummaryHandler will update the summary via OOB swap
    }
}
```

---

## Phase 2: Payment Tracking (2-3 weeks)
**Priority**: 🔴 Critical  
**Goal**: Track deposits and payments per booking

### 2.1 Payment Entity

```csharp
public class BookingPayment
{
    public int Id { get; set; }
    public int BookingId { get; set; }
    public Booking Booking { get; set; }
    
    public PaymentType Type { get; set; }
    public PaymentMethod Method { get; set; }
    
    public decimal Amount { get; set; }
    public string CurrencyCode { get; set; }
    
    public DateTime PaymentDate { get; set; }
    public string? Reference { get; set; }  // EFT reference, card auth, etc.
    public string? Notes { get; set; }
    
    public DateTime CreatedAt { get; set; }
    public string CreatedByUserId { get; set; }
}

public enum PaymentType
{
    Deposit,
    PartPayment,
    FinalPayment,
    FullPayment,
    Refund
}

public enum PaymentMethod
{
    EFT,
    CreditCard,
    DebitCard,
    Cash,
    PayFast,
    Other
}
```

### 2.2 Add Payment Modal (HTMX Pattern)

```html
<!-- _AddPaymentModal.cshtml -->
<div class="modal-backdrop" onclick="if(event.target === this) this.remove()">
    <div class="modal-dialog">
        <h2>Add Payment</h2>
        <p>Booking: @Model.BookingRef - @Model.ClientName</p>
        <p>Outstanding: @Model.Outstanding.ToString("C")</p>
        
        <form hx-post="/Booking/@Model.BookingId/AddPayment" 
              hx-swap="none"
              hx-on::after-request="if(event.detail.successful) this.closest('.modal-backdrop').remove()">
            
            <div class="form-group">
                <label>Payment Type</label>
                <select name="Type">
                    <option value="Deposit">Deposit</option>
                    <option value="PartPayment">Part Payment</option>
                    <option value="FinalPayment">Final Payment</option>
                    <option value="FullPayment">Full Payment</option>
                </select>
            </div>
            
            <div class="form-group">
                <label>Amount</label>
                <input type="number" name="Amount" step="0.01" required />
            </div>
            
            <div class="form-group">
                <label>Payment Method</label>
                <select name="Method">
                    <option value="EFT">EFT</option>
                    <option value="CreditCard">Credit Card</option>
                    <option value="Cash">Cash</option>
                </select>
            </div>
            
            <div class="form-group">
                <label>Payment Date</label>
                <input type="date" name="PaymentDate" value="@DateTime.Today.ToString("yyyy-MM-dd")" />
            </div>
            
            <div class="form-group">
                <label>Reference (optional)</label>
                <input type="text" name="Reference" />
            </div>
            
            <div class="form-actions">
                <button type="button" onclick="this.closest('.modal-backdrop').remove()">Cancel</button>
                <button type="submit" class="btn-primary">Save Payment</button>
            </div>
        </form>
    </div>
</div>
```

### 2.3 Payment Dashboard Widget (Event-Driven)

```html
<!-- Dashboard payment widget - auto-refreshes on payment events -->
<div id="@DashboardElements.PaymentWidget"
     hx-get="/Dashboard/PaymentWidget"
     hx-trigger="load, @BookingEvents.Booking.Payment.Added from:body">
</div>
```

```csharp
// Distributed handler updates dashboard when payment added anywhere
[SwapHandler]
public class DashboardPaymentHandler : ISwapEventHandler<BookingPaymentAddedEvent>
{
    public async Task HandleAsync(SwapResponseBuilder response, BookingPaymentAddedEvent evt)
    {
        var widget = await _dashboardService.GetPaymentWidgetAsync();
        response.WithOobSwap(DashboardElements.PaymentWidget, "_PaymentWidget", widget);
    }
}
```

---

## Phase 3: Calendar View (2 weeks)
**Priority**: 🟡 High  
**Goal**: Visual overview of bookings by travel date

### 3.1 Calendar Module (Server-Rendered)

```
Modules/Calendar/
├── Controllers/
│   └── CalendarController.cs
├── Services/
│   └── CalendarService.cs
├── Events/
│   └── CalendarEventConfig.cs
├── Views/
│   ├── Index.cshtml
│   ├── _MonthGrid.cshtml
│   ├── _WeekSidebar.cshtml
│   ├── _BookingCell.cshtml
│   ├── ViewSources.cs
│   └── ElementSources.cs
├── CalendarModule.cs
└── CalendarViewLocationExpander.cs
```

```html
<!-- Calendar/Index.cshtml -->
<div class="calendar-page">
    <div class="calendar-header">
        <button hx-get="/Calendar/Month?date=@Model.PrevMonth" 
                hx-target="#@CalendarElements.MonthGrid"
                hx-swap="outerHTML">◀</button>
        <h2>@Model.CurrentMonth.ToString("MMMM yyyy")</h2>
        <button hx-get="/Calendar/Month?date=@Model.NextMonth" 
                hx-target="#@CalendarElements.MonthGrid"
                hx-swap="outerHTML">▶</button>
    </div>
    
    <!-- Month grid - refreshes on booking events -->
    <div id="@CalendarElements.MonthGrid"
         hx-get="/Calendar/Month"
         hx-trigger="@BookingEvents.Booking.Created from:body, @BookingEvents.Booking.Status.Changed from:body">
        @await Html.PartialAsync("_MonthGrid", Model)
    </div>
    
    <!-- Week sidebar -->
    <div id="@CalendarElements.WeekSidebar"
         hx-get="/Calendar/WeekSidebar"
         hx-trigger="load">
    </div>
</div>
```

### 3.2 iCal Export
```csharp
public IActionResult Export()
{
    var calendar = _service.GenerateICalendar();
    return File(calendar, "text/calendar", "bookings.ics");
}
```

---

## Phase 4: WhatsApp Integration (2-3 weeks)
**Priority**: 🟡 High  
**Goal**: Send quotes/booking confirmations via WhatsApp

### 4.1 Implementation Options

**Option A: Click-to-Chat (Free, Zero Integration)**
```
Generate: wa.me/27831234567?text=Hi%20John!%20Here%20is%20your%20quote...

User clicks → Opens WhatsApp → Pre-filled message → User sends manually
```
- Zero API cost
- Works immediately
- User must have WhatsApp installed
- Can't track delivery

**Option B: WhatsApp Business API (BYOK)**
```
Agency provides their Meta Business API credentials
System sends via API directly
Track delivery status
Template messages (pre-approved)
```
- Agency pays Meta rates (~R0.40-0.80/message)
- Professional, trackable
- Requires Meta approval process

### 4.2 WhatsApp Message Templates

```
QUOTE_SENT:
"Hi {{clientName}}! 

Your travel quote is ready. 

Reference: {{quoteRef}}
Total: {{currency}} {{total}}

View your quote: {{quoteLink}}

Questions? Reply to this message.

{{agencyName}}"

─────────────────────────────────────

BOOKING_CONFIRMED:
"Great news, {{clientName}}! 🎉

Your booking is confirmed!

Reference: {{bookingRef}}
Travel: {{startDate}} - {{endDate}}

Details: {{bookingLink}}

{{agencyName}}"

─────────────────────────────────────

PAYMENT_REMINDER:
"Hi {{clientName}},

Friendly reminder: Your balance of {{currency}} {{amount}} for booking {{bookingRef}} is due on {{dueDate}}.

Pay via EFT: {{bankDetails}}
Reference: {{bookingRef}}

{{agencyName}}"
```

### 4.3 WhatsApp Settings UI

```
┌─────────────────────────────────────────────────────────────────────┐
│  ⚙️ WhatsApp Integration                                            │
├─────────────────────────────────────────────────────────────────────┤
│                                                                     │
│  Integration Type                                                   │
│  ○ Click-to-Chat Links (Free, no setup)                            │
│  ● WhatsApp Business API (Recommended)                              │
│                                                                     │
│  ─────────────────────────────────────────────────────────────      │
│                                                                     │
│  WhatsApp Business API Settings                                     │
│                                                                     │
│  Phone Number ID                                                    │
│  [123456789012345     ]                                             │
│                                                                     │
│  Access Token                                                       │
│  [••••••••••••••••••••]  [Show]                                    │
│                                                                     │
│  Business Account ID                                                │
│  [987654321098765     ]                                             │
│                                                                     │
│  [Test Connection]                    Status: ✅ Connected          │
│                                                                     │
│  ─────────────────────────────────────────────────────────────      │
│                                                                     │
│  📖 Setup Guide: How to get your WhatsApp Business API credentials  │
│                                                                     │
│  [Save Settings]                                                    │
│                                                                     │
└─────────────────────────────────────────────────────────────────────┘
```

---

## Phase 5: Invoicing (3 weeks)
**Priority**: 🟡 High  
**Goal**: Generate professional PDF invoices from bookings

### 5.1 Invoice Entity

```csharp
public class Invoice
{
    public int Id { get; set; }
    public int BookingId { get; set; }
    public Booking Booking { get; set; }
    
    public string InvoiceNumber { get; set; }  // INV-2025-0001
    public InvoiceType Type { get; set; }
    public InvoiceStatus Status { get; set; }
    
    public DateTime IssueDate { get; set; }
    public DateTime DueDate { get; set; }
    
    // Amounts
    public decimal SubTotal { get; set; }
    public decimal VatAmount { get; set; }
    public decimal TotalAmount { get; set; }
    public string CurrencyCode { get; set; }
    
    // Payment info snapshot
    public decimal AmountPaid { get; set; }
    public decimal AmountDue { get; set; }
    
    public DateTime CreatedAt { get; set; }
    public DateTime? SentAt { get; set; }
    public DateTime? PaidAt { get; set; }
}

public enum InvoiceType
{
    Deposit,      // 50% deposit request
    Balance,      // Remaining balance
    Full,         // Full amount
    Proforma      // Quotation/proforma
}

public enum InvoiceStatus
{
    Draft,
    Sent,
    Viewed,
    Paid,
    Overdue,
    Cancelled
}
```

### 5.2 Invoice PDF Template

```
┌─────────────────────────────────────────────────────────────────────┐
│                                                                     │
│  [AGENCY LOGO]                                    TAX INVOICE       │
│                                                                     │
│  Safari Travel Agency                                               │
│  123 Main Road, Cape Town                                           │
│  VAT No: 4123456789                                                 │
│                                                                     │
│  ─────────────────────────────────────────────────────────────      │
│                                                                     │
│  Invoice: INV-2025-0042              Date: 7 December 2025          │
│  Booking: BK-2025-0042               Due: 14 December 2025          │
│                                                                     │
│  Bill To:                                                           │
│  Safari Adventures Ltd                                              │
│  john@safari.co.za                                                  │
│                                                                     │
│  ─────────────────────────────────────────────────────────────      │
│                                                                     │
│  Description                              Qty     Rate      Amount  │
│  ─────────────────────────────────────────────────────────────      │
│  Kruger Safari Lodge                                                │
│  Luxury Suite, Breakfast included         3 nights  R6,000  R18,000 │
│  15-18 March 2025                                                   │
│                                                                     │
│  Cape Grace Hotel                                                   │
│  Deluxe Room, Bed & Breakfast             4 nights  R6,875  R27,500 │
│  18-22 March 2025                                                   │
│                                                                     │
│  ─────────────────────────────────────────────────────────────      │
│                                              Subtotal:    R45,500   │
│                                              VAT (15%):    R6,825   │
│                                              TOTAL:       R52,325   │
│                                                                     │
│                                              Paid:        R26,162   │
│                                              AMOUNT DUE:  R26,163   │
│                                                                     │
│  ─────────────────────────────────────────────────────────────      │
│                                                                     │
│  BANKING DETAILS                                                    │
│  Bank: First National Bank                                          │
│  Account: Safari Travel Agency                                      │
│  Account No: 62123456789                                            │
│  Branch Code: 250655                                                │
│  Reference: INV-2025-0042                                           │
│                                                                     │
│  ─────────────────────────────────────────────────────────────      │
│  Terms & Conditions Apply. Thank you for your business.             │
│                                                                     │
└─────────────────────────────────────────────────────────────────────┘
```

### 5.3 Invoice Settings

```csharp
// Add to AgencySettings
public string? VatNumber { get; set; }
public decimal VatRate { get; set; } = 15m;
public bool ShowVatOnInvoices { get; set; } = true;
public string? BankName { get; set; }
public string? BankAccountName { get; set; }
public string? BankAccountNumber { get; set; }
public string? BankBranchCode { get; set; }
public string? InvoiceFooterText { get; set; }
public int DefaultPaymentTermsDays { get; set; } = 7;

// Invoice numbering
public string InvoicePrefix { get; set; } = "INV";
public string InvoiceNumberFormat { get; set; } = "{PREFIX}-{YEAR}-{SEQ:4}";
public int NextInvoiceSequence { get; set; } = 1;
```

---

## Phase 6: Supplier Payment Tracking (2-3 weeks)
**Priority**: 🟢 Medium  
**Goal**: Track what you owe to suppliers

### 6.1 Supplier Ledger

```
┌─────────────────────────────────────────────────────────────────────┐
│  💰 Supplier Payments                              [Export CSV]     │
├─────────────────────────────────────────────────────────────────────┤
│                                                                     │
│  Filter: [All Suppliers ▾] [This Month ▾] [Unpaid Only ☑]          │
│                                                                     │
│  ───────────────────────────────────────────────────────────────    │
│                                                                     │
│  Kruger Safari Lodge                                                │
│  ┌─────────────────────────────────────────────────────────────┐    │
│  │  Owed: R54,000 (3 bookings)              [View] [Mark Paid] │    │
│  │                                                             │    │
│  │  BK-2025-0042  Safari Adventures   15-18 Mar    R18,000    │    │
│  │  BK-2025-0039  Thompson Family     10-12 Mar    R12,000    │    │
│  │  BK-2025-0035  Williams Family     22-25 Mar    R24,000    │    │
│  └─────────────────────────────────────────────────────────────┘    │
│                                                                     │
│  Cape Grace Hotel                                                   │
│  ┌─────────────────────────────────────────────────────────────┐    │
│  │  Owed: R27,500 (1 booking)               [View] [Mark Paid] │    │
│  │                                                             │    │
│  │  BK-2025-0042  Safari Adventures   18-22 Mar    R27,500    │    │
│  └─────────────────────────────────────────────────────────────┘    │
│                                                                     │
│  ───────────────────────────────────────────────────────────────    │
│  TOTAL OWED: R81,500                                                │
│                                                                     │
└─────────────────────────────────────────────────────────────────────┘
```

### 6.2 Supplier Payment Recording

```csharp
public class SupplierPayment
{
    public int Id { get; set; }
    public int SupplierId { get; set; }
    public Supplier Supplier { get; set; }
    
    public decimal Amount { get; set; }
    public string CurrencyCode { get; set; }
    public DateTime PaymentDate { get; set; }
    public string? Reference { get; set; }
    public string? Notes { get; set; }
    
    // Link to specific booking items paid
    public List<SupplierPaymentItem> Items { get; set; }
    
    public DateTime CreatedAt { get; set; }
    public string CreatedByUserId { get; set; }
}
```

---

## Future Phases (Backlog)

### Phase 7: Reports & Analytics
- Quote conversion rate
- Revenue by client/destination/supplier
- Booking trends
- Agent performance

### Phase 8: Bulk Excel Import
- Upload existing rate sheets
- Column mapping wizard
- Validation and preview
- Merge with existing data

### Phase 9: Client Portal (Optional Add-on)
- Clients log in to view their quotes/bookings
- Accept quotes online
- Download documents
- Payment status visibility

### Phase 10: API Access
- REST API for integrations
- Webhook notifications
- Third-party connections

---

## What We're NOT Building

| Feature | Reason |
|---------|--------|
| **Online payment processing** | Agencies prefer EFT; processing fees eat margin |
| **GDS integration** | Only IATA agencies need it; massive complexity |
| **Sage/Xero integration** | Small agencies use basic accounting; not worth ROI |
| **Full supplier portal** | Small agencies have 20-50 suppliers; manual is fine |
| **Native mobile app** | PWA is sufficient; app stores are maintenance burden |
| **SMS notifications** | WhatsApp is free/cheap; SMS is expensive and declining |
| **Complex itinerary builder** | Let Wetu handle that; we do rates and bookings |

---

## Timeline Summary

```
DEC 2024 ──────────────────────────────────────────────────────────────
│
├── Phase 0: UX Excellence (2-3 weeks)
│   ├── Onboarding wizard
│   ├── Feature tours
│   ├── Empty states
│   ├── Contextual help
│   └── Keyboard shortcuts
│
JAN 2025 ──────────────────────────────────────────────────────────────
│
├── Phase 1: Bookings (4-6 weeks)
│   ├── Quote → Booking conversion
│   ├── Booking management
│   └── Supplier confirmation tracking
│
FEB 2025 ──────────────────────────────────────────────────────────────
│
├── Phase 2: Payment Tracking (2-3 weeks)
│   ├── Record payments
│   ├── Payment status
│   └── Dashboard widget
│
MAR 2025 ──────────────────────────────────────────────────────────────
│
├── Phase 3: Calendar View (2 weeks)
│   ├── Monthly calendar
│   ├── Booking visualization
│   └── iCal export
│
├── Phase 4: WhatsApp (2-3 weeks)
│   ├── Click-to-chat (free)
│   ├── Business API (BYOK)
│   └── Message templates
│
APR 2025 ──────────────────────────────────────────────────────────────
│
├── Phase 5: Invoicing (3 weeks)
│   ├── Invoice generation
│   ├── PDF templates
│   └── VAT handling
│
├── Phase 6: Supplier Tracking (2-3 weeks)
│   ├── Supplier ledger
│   └── Payment recording
│
MAY 2025 ──────────────────────────────────────────────────────────────
│
└── 🎉 Complete Day-to-Day Solution
```

---

## Success Metrics

| Metric | Target |
|--------|--------|
| **Onboarding completion** | >80% complete wizard |
| **Feature tour engagement** | >60% complete at least one tour |
| **Quote → Booking conversion** | Track in-app conversion rate |
| **Payment tracking adoption** | >70% of bookings have payments recorded |
| **WhatsApp usage** | Track messages sent per agency |
| **Churn rate** | <5% monthly |
| **NPS score** | >50 |

---

## Technical Notes

### Database Migrations Required
- `Bookings` table
- `BookingItems` table
- `BookingPayments` table
- `Invoices` table
- `SupplierPayments` table
- `SupplierPaymentItems` table
- Updates to `AgencySettings` for invoice/VAT settings
- Updates to `Users` for tour progress tracking

### New Modules Structure (Swap.Htmx Pattern)

Each new module follows the standard structure:

```
Modules/
├── Bookings/
│   ├── Controllers/
│   │   └── BookingController.cs       # Inherits SwapController
│   ├── Entities/
│   │   ├── Booking.cs
│   │   ├── BookingItem.cs
│   │   └── BookingPayment.cs
│   ├── Services/
│   │   ├── BookingDtos.cs
│   │   └── BookingService.cs
│   ├── Events/
│   │   ├── BookingEvents.cs           # [SwapEventSource]
│   │   ├── BookingEventConfig.cs      # ISwapEventConfig
│   │   └── BookingHandlers.cs         # [SwapHandler] distributed handlers
│   ├── Views/
│   │   ├── Index.cshtml
│   │   ├── Detail.cshtml
│   │   ├── _BookingList.cshtml
│   │   ├── _BookingCard.cshtml
│   │   ├── _BookingItems.cshtml
│   │   ├── _PaymentList.cshtml
│   │   ├── _AddPaymentModal.cshtml
│   │   ├── ViewSources.cs             # [SwapViewSource]
│   │   └── ElementSources.cs          # [SwapElementSource]
│   ├── BookingsModule.cs
│   └── BookingsViewLocationExpander.cs
│
├── Calendar/
│   ├── Controllers/
│   │   └── CalendarController.cs
│   ├── Services/
│   │   └── CalendarService.cs
│   ├── Views/
│   │   ├── Index.cshtml
│   │   ├── _MonthGrid.cshtml
│   │   ├── _WeekSidebar.cshtml
│   │   ├── ViewSources.cs
│   │   └── ElementSources.cs
│   ├── CalendarModule.cs
│   └── CalendarViewLocationExpander.cs
│
├── Invoicing/
│   ├── Controllers/
│   │   └── InvoiceController.cs
│   ├── Entities/
│   │   └── Invoice.cs
│   ├── Services/
│   │   ├── InvoiceDtos.cs
│   │   └── InvoiceService.cs
│   ├── Events/
│   │   ├── InvoiceEvents.cs
│   │   └── InvoiceEventConfig.cs
│   ├── Views/
│   │   ├── _InvoiceList.cshtml
│   │   ├── _InvoiceModal.cshtml
│   │   ├── PdfTemplate.cshtml
│   │   ├── ViewSources.cs
│   │   └── ElementSources.cs
│   ├── InvoicingModule.cs
│   └── InvoicingViewLocationExpander.cs
│
├── WhatsApp/
│   ├── Controllers/
│   │   └── WhatsAppController.cs
│   ├── Services/
│   │   └── WhatsAppService.cs
│   ├── Views/
│   │   ├── _SettingsForm.cshtml
│   │   ├── ViewSources.cs
│   │   └── ElementSources.cs
│   ├── WhatsAppModule.cs
│   └── WhatsAppViewLocationExpander.cs
│
└── Onboarding/
    ├── Controllers/
    │   └── OnboardingController.cs
    ├── Services/
    │   └── OnboardingService.cs
    ├── Events/
    │   ├── OnboardingEvents.cs
    │   └── OnboardingEventConfig.cs
    ├── Views/
    │   ├── _Step1Welcome.cshtml
    │   ├── _Step2Supplier.cshtml
    │   ├── _Step3Inventory.cshtml
    │   ├── _Step4RateCard.cshtml
    │   ├── _Step5Quote.cshtml
    │   ├── ViewSources.cs
    │   └── ElementSources.cs
    ├── OnboardingModule.cs
    └── OnboardingViewLocationExpander.cs
```

### Event-Driven Cross-Module Updates

When a booking is created, multiple modules need to update:

```csharp
// Bookings/Events/BookingEvents.cs
[SwapEventSource]
public static partial class BookingEvents
{
    public const string Booking_Created = "booking.created";
    public const string Booking_Payment_Added = "booking.payment.added";
}

// Distributed handlers across modules respond to events:

// Dashboard module handler
[SwapHandler]
public class DashboardBookingHandler : ISwapEventHandler<BookingCreatedEvent>
{
    public async Task HandleAsync(SwapResponseBuilder response, BookingCreatedEvent evt)
    {
        var stats = await _service.GetDashboardStatsAsync();
        response.WithOobSwap(DashboardElements.Stats, "_DashboardStats", stats);
    }
}

// Calendar module handler
[SwapHandler]
public class CalendarBookingHandler : ISwapEventHandler<BookingCreatedEvent>
{
    public async Task HandleAsync(SwapResponseBuilder response, BookingCreatedEvent evt)
    {
        // Calendar refreshes via hx-trigger in the view, no handler needed
        // Or explicitly refresh if needed:
        // response.WithOobSwap(CalendarElements.MonthGrid, "_MonthGrid", calendar);
    }
}
```

---

*Last updated: December 2024*
