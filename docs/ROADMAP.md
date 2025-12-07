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
- Server tracks progress, resumes where user left off
- Can be skipped but shows "Complete Setup" reminder in sidebar
- Completion unlocks confetti animation 🎉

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
- `TourProgress` JSON field in User entity
- Lightweight JS library (Shepherd.js or custom with HTMX)
- Tours load via HTMX partial based on current page + tour state
- User can restart tours from Settings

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
<label>
  Markup Percentage
  <button class="help-trigger" hx-get="/Help/Markup" hx-target="#help-popup">
    ?
  </button>
</label>

<!-- Popup -->
<div id="help-popup" class="help-tooltip">
  <strong>Markup Percentage</strong>
  <p>This percentage is added to the base rate to calculate your selling price.</p>
  <p><strong>Example:</strong> A R1,000 rate with 15% markup = R1,150 selling price.</p>
  <p>Your margin would be R150.</p>
</div>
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
```
┌─────────────────────────────────────────────────────────────────────┐
│  🔍 Search anything...                                              │
├─────────────────────────────────────────────────────────────────────┤
│  RECENT                                                             │
│  📋 Quote QT-2025-0042 - Safari Adventures                          │
│  🏨 Kruger Safari Lodge                                             │
│                                                                     │
│  ACTIONS                                                            │
│  + New Quote                                                        │
│  + New Rate Card                                                    │
│  + Add Client                                                       │
│                                                                     │
│  Type to search quotes, clients, rate cards...                      │
└─────────────────────────────────────────────────────────────────────┘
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

### 1.2 Booking Entity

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
    public decimal TotalCost { get; set; }      // What you pay suppliers
    public decimal TotalSelling { get; set; }   // What client pays
    public string CurrencyCode { get; set; }
    
    // Notes
    public string? InternalNotes { get; set; }
    public string? ClientNotes { get; set; }
    
    // Timestamps
    public DateTime CreatedAt { get; set; }
    public DateTime? ConfirmedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public DateTime? CancelledAt { get; set; }
    
    // Items
    public List<BookingItem> Items { get; set; }
    public List<BookingPayment> Payments { get; set; }
}

public enum BookingStatus
{
    Pending,      // Created, awaiting supplier confirmation
    Confirmed,    // All suppliers confirmed
    InProgress,   // Travel has started
    Completed,    // Travel finished
    Cancelled     // Booking cancelled
}
```

### 1.3 Booking Items

```csharp
public class BookingItem
{
    public int Id { get; set; }
    public int BookingId { get; set; }
    public Booking Booking { get; set; }
    
    // Reference to original rate card
    public int? RateCardId { get; set; }
    public RateCard? RateCard { get; set; }
    
    // Snapshot of item details (in case rate card changes)
    public string ItemName { get; set; }
    public string ItemType { get; set; }  // Hotel, Flight, etc.
    public string? SupplierName { get; set; }
    
    // Supplier confirmation
    public string? SupplierConfirmationRef { get; set; }
    public BookingItemStatus Status { get; set; }
    
    // Pricing
    public decimal CostAmount { get; set; }
    public decimal SellingAmount { get; set; }
    
    // Dates
    public DateTime? CheckInDate { get; set; }
    public DateTime? CheckOutDate { get; set; }
    
    public string? Notes { get; set; }
    public int SortOrder { get; set; }
}

public enum BookingItemStatus
{
    Pending,      // Awaiting supplier confirmation
    Confirmed,    // Supplier confirmed
    Cancelled     // Item cancelled
}
```

### 1.4 Bookings List View

```
┌─────────────────────────────────────────────────────────────────────┐
│  📅 Bookings                                    [+ New from Quote]  │
├─────────────────────────────────────────────────────────────────────┤
│                                                                     │
│  Filters: [All Statuses ▾] [All Dates ▾] [Search...        ] 🔍    │
│                                                                     │
│  ───────────────────────────────────────────────────────────────    │
│                                                                     │
│  BK-2025-0042        Safari Adventures Ltd              Confirmed   │
│  🏨 Kruger Safari Lodge, Cape Grace Hotel               15-22 Mar   │
│  R45,500 total • R22,750 paid • R22,750 outstanding               │
│  [View] [Add Payment]                                               │
│                                                                     │
│  ───────────────────────────────────────────────────────────────    │
│                                                                     │
│  BK-2025-0041        Thompson Family                    Pending     │
│  🏨 Sun City Resort                                     10-14 Mar   │
│  R28,000 total • R0 paid • R28,000 outstanding                    │
│  [View] [Add Payment]                                               │
│                                                                     │
│  ───────────────────────────────────────────────────────────────    │
│                                                                     │
│  Showing 1-10 of 42 bookings                      [< Prev] [Next >] │
│                                                                     │
└─────────────────────────────────────────────────────────────────────┘
```

### 1.5 Booking Detail View

```
┌─────────────────────────────────────────────────────────────────────┐
│  📅 Booking BK-2025-0042                                            │
├─────────────────────────────────────────────────────────────────────┤
│                                                                     │
│  Status: ● Confirmed                [Change Status ▾]               │
│                                                                     │
│  ┌─────────────────────────────┐  ┌─────────────────────────────┐   │
│  │ CLIENT                      │  │ TRAVEL DATES                │   │
│  │ Safari Adventures Ltd       │  │ 15 Mar 2025 → 22 Mar 2025   │   │
│  │ john@safari.co.za          │  │ 7 nights                    │   │
│  │ +27 83 123 4567            │  │                             │   │
│  │ [View Client]              │  │                             │   │
│  └─────────────────────────────┘  └─────────────────────────────┘   │
│                                                                     │
│  ───────────────────────────────────────────────────────────────    │
│  ITEMS                                                              │
│  ───────────────────────────────────────────────────────────────    │
│                                                                     │
│  🏨 Kruger Safari Lodge                               ● Confirmed   │
│     Supplier Ref: KSL-2025-1234                                     │
│     15-18 Mar • Luxury Suite • R18,000                             │
│     [Edit] [Mark Confirmed]                                         │
│                                                                     │
│  🏨 Cape Grace Hotel                                  ○ Pending     │
│     Awaiting supplier confirmation                                  │
│     18-22 Mar • Deluxe Room • R27,500                              │
│     [Edit] [Add Supplier Ref]                                       │
│                                                                     │
│  ───────────────────────────────────────────────────────────────    │
│  PAYMENTS                                           [+ Add Payment] │
│  ───────────────────────────────────────────────────────────────    │
│                                                                     │
│  5 Dec 2025    Deposit (50%)    EFT    Ref: ABC123    R22,750      │
│                                                                     │
│  Total: R45,500 | Paid: R22,750 | Outstanding: R22,750             │
│                                                                     │
│  ───────────────────────────────────────────────────────────────    │
│  ACTIONS                                                            │
│  ───────────────────────────────────────────────────────────────    │
│                                                                     │
│  [📄 Generate Invoice] [📧 Email Client] [💬 WhatsApp] [🗑️ Cancel] │
│                                                                     │
└─────────────────────────────────────────────────────────────────────┘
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

### 2.2 Add Payment Modal

```
┌─────────────────────────────────────────────────────────────────────┐
│  Add Payment                                                   ✕    │
├─────────────────────────────────────────────────────────────────────┤
│                                                                     │
│  Booking: BK-2025-0042 - Safari Adventures Ltd                      │
│  Outstanding: R22,750                                               │
│                                                                     │
│  Payment Type                                                       │
│  [Deposit ▾]                                                        │
│                                                                     │
│  Amount                                                             │
│  [R ] [22750        ]  [= 50% of total]                            │
│                                                                     │
│  Payment Method                                                     │
│  [EFT ▾]                                                            │
│                                                                     │
│  Payment Date                                                       │
│  [📅 7 Dec 2025    ]                                                │
│                                                                     │
│  Reference (optional)                                               │
│  [ABC123456789     ]                                                │
│                                                                     │
│  Notes (optional)                                                   │
│  [50% deposit received                    ]                         │
│                                                                     │
│  [Cancel]                              [Save Payment]               │
│                                                                     │
└─────────────────────────────────────────────────────────────────────┘
```

### 2.3 Payment Dashboard Widget

```
┌─────────────────────────────────────────────────────────────────────┐
│  💰 Payments Overview                              [View All]       │
├─────────────────────────────────────────────────────────────────────┤
│                                                                     │
│  This Month                                                         │
│  ┌─────────────┐  ┌─────────────┐  ┌─────────────┐                 │
│  │   R125,000  │  │   R87,500   │  │   R37,500   │                 │
│  │   Expected  │  │   Received  │  │Outstanding  │                 │
│  └─────────────┘  └─────────────┘  └─────────────┘                 │
│                                                                     │
│  Overdue Payments (3)                                               │
│  BK-2025-0038  Thompson Family    R14,000    Due: 1 Dec            │
│  BK-2025-0035  Safari Co          R8,500     Due: 28 Nov           │
│  [View All Overdue]                                                 │
│                                                                     │
└─────────────────────────────────────────────────────────────────────┘
```

---

## Phase 3: Calendar View (2 weeks)
**Priority**: 🟡 High  
**Goal**: Visual overview of bookings by travel date

### 3.1 Calendar Module

```
┌─────────────────────────────────────────────────────────────────────┐
│  📅 Calendar                          [Month ▾] [◀ Dec 2025 ▶]     │
├─────────────────────────────────────────────────────────────────────┤
│                                                                     │
│  Mon    Tue    Wed    Thu    Fri    Sat    Sun                     │
│  ─────────────────────────────────────────────────────────────     │
│  1      2      3      4      5      6      7                       │
│                                                                     │
│  8      9      10     11     12     13     14                      │
│                ┌─────────────────────┐                             │
│                │ 🏨 Thompson (Pending)│                             │
│                └─────────────────────┘                             │
│                                                                     │
│  15     16     17     18     19     20     21                      │
│  ┌──────────────────────────────────────────────────────────┐      │
│  │ 🏨 Safari Adventures (Confirmed)                         │      │
│  └──────────────────────────────────────────────────────────┘      │
│                                                                     │
│  22     23     24     25     26     27     28                      │
│  ──┘                 ┌───────────────────────────┐                 │
│                      │ 🏨 Williams Family         │                 │
│                      └───────────────────────────┘                 │
│                                                                     │
│  ───────────────────────────────────────────────────────────────    │
│  ● Confirmed (3)  ○ Pending (2)  ◐ Partial Payment (1)             │
│                                                                     │
└─────────────────────────────────────────────────────────────────────┘
```

### 3.2 Quick Stats Sidebar

```
┌─────────────────────────────────────────────────────────────────────┐
│  This Week                                                          │
├─────────────────────────────────────────────────────────────────────┤
│                                                                     │
│  Arrivals (2)                                                       │
│  • Safari Adventures - 15 Dec (Kruger)                              │
│  • Williams Family - 18 Dec (Cape Town)                             │
│                                                                     │
│  Departures (1)                                                     │
│  • Thompson Family - 14 Dec                                         │
│                                                                     │
│  Awaiting Confirmation (3)                                          │
│  • Cape Grace Hotel - BK-2025-0042                                  │
│  • Sun City Resort - BK-2025-0041                                   │
│                                                                     │
└─────────────────────────────────────────────────────────────────────┘
```

### 3.3 iCal Export
- Generate `.ics` file with bookings
- Sync to Google Calendar / Outlook / Apple Calendar
- Auto-update link for subscription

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

### New Modules Structure
```
Modules/
├── Bookings/
│   ├── Controllers/
│   ├── Entities/
│   ├── Services/
│   ├── Views/
│   └── Events/
├── Calendar/
│   ├── Controllers/
│   └── Views/
├── Invoicing/
│   ├── Controllers/
│   ├── Entities/
│   ├── Services/
│   └── Views/
├── WhatsApp/
│   ├── Controllers/
│   ├── Services/
│   └── Views/
└── Onboarding/
    ├── Controllers/
    ├── Services/
    └── Views/
```

---

*Last updated: December 2024*
