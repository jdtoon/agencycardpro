# AgencyCardPro Product Roadmap

> **Target Market**: Small-medium DMCs (Destination Management Companies) and ground handlers (2-15 staff)  
> **Pricing Strategy**: $49-$199/month (R899-R3,599/month) with 95%+ margin  
> **Philosophy**: Replace Excel with a purpose-built DMC operations system

**See [PRODUCT.md](./PRODUCT.md) for full product definition and market positioning.**

---

## Current State (December 2024)

### ✅ What's Built & Working

| Module | Status | DMC Value |
|--------|--------|-----------|
| **Inventory** | ✅ Complete | Hotels, excursions, transfers — the services DMCs contract |
| **Rate Cards** | ✅ Complete | Seasonal pricing from suppliers — DMC bread-and-butter |
| **Quote Builder** | ✅ Complete | Build FIT quotes quickly — replaces Excel calculations |
| **PDF Generation** | ✅ Complete | Professional branded quotes for tour operators |
| **Multi-Currency** | ✅ Complete | Quote in USD/EUR/GBP while costs are in local currency |
| **Email Integration** | ✅ Complete | Send quotes directly to tour operator partners |
| **Client Database** | ✅ Complete | Basic contact management (needs B2B enhancement) |
| **User Management** | ✅ Complete | Admin/Agent roles for DMC teams |
| **Agency Branding** | ✅ Complete | DMC logo and colors on all outputs |
| **Dashboard** | ✅ Complete | Activity overview |
| **Quote Versioning** | ✅ Complete | Track quote revisions |
| **Rate Card Templates** | ✅ Complete | 11 templates for quick setup |

### 🔴 Critical Gaps for DMC Operations

| Gap | Impact | DMC Pain |
|-----|--------|----------|
| **No bookings** | Quote-only tool | "I still track confirmed bookings in Excel" |
| **No B2B client model** | Individual contacts only | "I need company accounts with credit terms" |
| **No supplier confirmation** | No operations workflow | "Did the lodge confirm the booking?" |
| **No payment tracking** | No financial visibility | "What does Safari Adventures owe us?" |
| **No supplier payments** | Can't reconcile | "What do we owe Kruger Lodge this month?" |
| **No group handling** | FIT only | "We quoted 25 pax, pricing is wrong" |
| **No rooming lists** | Groups broken | "Where do I put the German group's rooming list?" |
| **No vouchers** | Operations gap | "I need to send service vouchers to suppliers" |

---

## Pricing Tiers (DMC-Focused)

```
┌─────────────────────────────────────────────────────────────────────┐
│  STARTER                 $49/month (~R899)                          │
│  ───────────────────────────────────────────────────────────────    │
│  • 3 users                                                          │
│  • Rate cards + Quotes + PDF generation                             │
│  • B2B client database (company accounts)                           │
│  • Email quotes (unlimited)                                         │
│  • Basic dashboard                                                  │
│  • FIT quotations only                                              │
│                                                                     │
│  Ideal for: Solo DMC operators, starting out                        │
│  YOUR COST: ~$2/tenant | YOUR MARGIN: ~$47 (96%)                    │
└─────────────────────────────────────────────────────────────────────┘

┌─────────────────────────────────────────────────────────────────────┐
│  PROFESSIONAL            $99/month (~R1,799)           ⭐ POPULAR   │
│  ───────────────────────────────────────────────────────────────    │
│  Everything in Starter PLUS:                                        │
│  • 10 users                                                         │
│  • Bookings + Supplier confirmation workflow                        │
│  • Client payment tracking + Credit terms                           │
│  • Supplier payment tracking                                        │
│  • Group quotations (pax-based pricing)                             │
│  • Invoicing + Statements                                           │
│  • Calendar view                                                    │
│  • Voucher generation                                               │
│  • WhatsApp integration (BYOK)                                      │
│                                                                     │
│  Ideal for: Growing DMCs, 3-10 staff                                │
│  YOUR COST: ~$3/tenant | YOUR MARGIN: ~$96 (97%)                    │
└─────────────────────────────────────────────────────────────────────┘

┌─────────────────────────────────────────────────────────────────────┐
│  ENTERPRISE              $199/month (~R3,599)                       │
│  ───────────────────────────────────────────────────────────────    │
│  Everything in Professional PLUS:                                   │
│  • Unlimited users                                                  │
│  • Series/block bookings                                            │
│  • Rooming list management                                          │
│  • Custom PDF templates                                             │
│  • API access                                                       │
│  • Priority support                                                 │
│  • White-label option                                               │
│                                                                     │
│  Ideal for: Established DMCs, 10+ staff                             │
│  YOUR COST: ~$4/tenant | YOUR MARGIN: ~$195 (98%)                   │
└─────────────────────────────────────────────────────────────────────┘
```

---

## Phase 0: UX Excellence (2-3 weeks)
**Priority**: 🔴 Critical  
**Goal**: Make existing features discoverable and delightful

### 0.1 Onboarding Wizard (DMC-Focused)

**Status**: ✅ Complete (Dec 2025)

```
┌─────────────────────────────────────────────────────────────────────┐
│  ONBOARDING WIZARD (5 steps, ~10 minutes)                           │
├─────────────────────────────────────────────────────────────────────┤
│                                                                     │
│  Step 1: Welcome & DMC Setup                                        │
│  ────────────────────────────────                                   │
│  • DMC/Company name                                                 │
│  • Upload logo (drag-drop or click)                                 │
│  • Primary brand color                                              │
│  • Contact details, VAT number                                      │
│  • Default currency                                                 │
│  • "This will appear on your quotes and invoices"                   │
│                                                                     │
│  Step 2: Your First Supplier                                        │
│  ────────────────────────────────                                   │
│  • Add one contracted supplier                                      │
│  • Supplier type (Hotel, Activity, Transfer)                        │
│  • Name, contact person, email                                      │
│  • Payment terms (for supplier payments)                            │
│                                                                     │
│  Step 3: Your First Service/Inventory                               │
│  ────────────────────────────────                                   │
│  • Choose type: Hotel / Excursion / Transfer                        │
│  • Add one item (e.g., "Kruger Safari Lodge")                       │
│  • Link to supplier                                                 │
│  • Destination, star rating                                         │
│                                                                     │
│  Step 4: Your First Rate Card                                       │
│  ────────────────────────────────                                   │
│  • Create rate card for the service                                 │
│  • Choose a template (e.g., "Safari Lodge 4-Season")                │
│  • Enter your contracted rates                                      │
│  • Set seasons and validity                                         │
│                                                                     │
│  Step 5: Generate Your First Quote                                  │
│  ────────────────────────────────                                   │
│  • Select the rate card just created                                │
│  • Set tour operator name, travel dates                             │
│  • Apply markup                                                     │
│  • Preview PDF                                                      │
│  • 🎉 "Your first DMC quote is ready!"                              │
│                                                                     │
│  [Skip Onboarding] [← Back] [Next →]                                │
│                                                                     │
└─────────────────────────────────────────────────────────────────────┘
```

### 0.2-0.7 (Same as before)
- Interactive Feature Tours
- Empty States with Actions
- Contextual Help
- Keyboard Shortcuts (Ctrl+K spotlight)
- Progress Indicators
- Success Celebrations

---

## Phase 1: Bookings Module (4-6 weeks)
**Priority**: 🔴 Critical  
**Goal**: Convert quotes to tracked bookings with supplier operations

### 1.1 Quote → Booking Conversion

```
┌─────────────────────────────────────────────────────────────────────┐
│  QUOTE DETAIL PAGE                                                  │
├─────────────────────────────────────────────────────────────────────┤
│                                                                     │
│  Quote QT-2025-0042                         Status: Sent            │
│  Client: Safari Adventures Ltd (Tour Operator)                      │
│  Contact: John Smith                                                │
│  Created: 5 Dec 2025                                                │
│                                                                     │
│  [📧 Resend] [📄 Download PDF] [✅ Convert to Booking]              │
│                                                                     │
└─────────────────────────────────────────────────────────────────────┘
```

### 1.2 Booking Entity (DMC Operations Model)

```csharp
public class Booking
{
    public int Id { get; set; }
    public int? QuoteId { get; set; }
    public Quote? Quote { get; set; }
    
    public string BookingRef { get; set; }  // BK-2025-0001
    public BookingStatus Status { get; set; }
    
    // B2B Client (Company Account)
    public int ClientId { get; set; }
    public Client Client { get; set; }
    public string? ClientReference { get; set; }  // Tour operator's reference
    
    // Travel details
    public DateTime TravelStartDate { get; set; }
    public DateTime TravelEndDate { get; set; }
    public int Pax { get; set; }  // Number of travelers
    
    // Guest details (for vouchers)
    public string LeadGuestName { get; set; }
    public string? LeadGuestNationality { get; set; }
    
    // Financials
    public decimal TotalCost { get; set; }      // What we pay suppliers
    public decimal TotalSelling { get; set; }   // What client pays us
    public decimal TotalProfit { get; set; }    // Margin
    public string CostCurrencyCode { get; set; }
    public string SellingCurrencyCode { get; set; }
    
    // Notes
    public string? InternalNotes { get; set; }
    public string? SpecialRequests { get; set; }
    
    // Timestamps
    public DateTime CreatedAt { get; set; }
    public DateTime? ConfirmedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public DateTime? CancelledAt { get; set; }
    
    // Audit
    public string CreatedByUserId { get; set; }
    
    // Navigation
    public List<BookingItem> Items { get; set; }
    public List<BookingPayment> Payments { get; set; }
    public List<Invoice> Invoices { get; set; }
}

public enum BookingStatus
{
    Provisional,    // Quote accepted, awaiting supplier confirmations
    Confirmed,      // All suppliers confirmed
    InProgress,     // Travel dates started
    Completed,      // Travel finished
    Cancelled
}
```

### 1.3 BookingItem with Supplier Confirmation Workflow

```csharp
public class BookingItem
{
    public int Id { get; set; }
    public int BookingId { get; set; }
    public Booking Booking { get; set; }
    
    // Link to rate card item
    public int? RateCardItemId { get; set; }
    public RateCardItem? RateCardItem { get; set; }
    
    // Service details (can be manual or from rate card)
    public int SupplierId { get; set; }
    public Supplier Supplier { get; set; }
    public string ServiceName { get; set; }
    public string ServiceType { get; set; }  // Hotel, Transfer, Excursion, etc.
    public string? Description { get; set; }
    
    // Dates
    public DateTime ServiceDate { get; set; }
    public DateTime? EndDate { get; set; }  // For hotels
    public int? Nights { get; set; }
    
    // Pricing
    public decimal CostPrice { get; set; }
    public decimal SellingPrice { get; set; }
    public string CostCurrencyCode { get; set; }
    
    // Quantity
    public int Quantity { get; set; } = 1;  // Rooms, seats, etc.
    public int Pax { get; set; }
    
    // SUPPLIER CONFIRMATION STATUS (Key for DMC operations)
    public SupplierStatus SupplierStatus { get; set; }
    public DateTime? RequestedAt { get; set; }
    public DateTime? ConfirmedAt { get; set; }
    public string? SupplierReference { get; set; }  // Supplier's booking ref
    public string? SupplierNotes { get; set; }
    
    // Voucher
    public bool VoucherSent { get; set; }
    public DateTime? VoucherSentAt { get; set; }
    
    // Payment tracking
    public bool PaidToSupplier { get; set; }
    public DateTime? PaidToSupplierAt { get; set; }
}

public enum SupplierStatus
{
    NotRequested,   // Not yet sent to supplier
    Requested,      // Booking request sent
    Confirmed,      // Supplier confirmed
    Waitlisted,     // On request/waitlist
    Declined,       // Supplier declined
    Cancelled       // Cancelled with supplier
}
```

### 1.4 Supplier Confirmation Workflow UI

```
┌─────────────────────────────────────────────────────────────────────┐
│  BOOKING BK-2025-0042                           Status: Provisional │
│  Safari Adventures Ltd | 15-22 Mar 2025 | 4 pax                     │
├─────────────────────────────────────────────────────────────────────┤
│                                                                     │
│  SERVICES                                                           │
│  ───────────────────────────────────────────────────────────────    │
│                                                                     │
│  ┌─────────────────────────────────────────────────────────────┐    │
│  │ 🏨 Kruger Safari Lodge          15-18 Mar (3 nights)        │    │
│  │    Luxury Suite x 2 rooms       Cost: R36,000               │    │
│  │                                                             │    │
│  │    Supplier Status: ⏳ REQUESTED                            │    │
│  │    Requested: 5 Dec 2025                                    │    │
│  │    [Mark Confirmed] [Mark Declined] [Send Reminder]         │    │
│  └─────────────────────────────────────────────────────────────┘    │
│                                                                     │
│  ┌─────────────────────────────────────────────────────────────┐    │
│  │ 🚐 Kruger Transfers             15 Mar, 18 Mar              │    │
│  │    Airport → Lodge (return)     Cost: R4,500                │    │
│  │                                                             │    │
│  │    Supplier Status: ✅ CONFIRMED                            │    │
│  │    Confirmed: 6 Dec 2025 | Ref: KT-2025-1234               │    │
│  │    [Generate Voucher] [View Voucher]                        │    │
│  └─────────────────────────────────────────────────────────────┘    │
│                                                                     │
│  ┌─────────────────────────────────────────────────────────────┐    │
│  │ 🦁 Kruger Game Drives           16 Mar, 17 Mar              │    │
│  │    Morning Safari x 2 days      Cost: R8,000                │    │
│  │                                                             │    │
│  │    Supplier Status: ⬜ NOT REQUESTED                        │    │
│  │    [Send Booking Request]                                   │    │
│  └─────────────────────────────────────────────────────────────┘    │
│                                                                     │
│  ───────────────────────────────────────────────────────────────    │
│  TOTAL COST: R48,500 | SELLING: R62,050 | MARGIN: R13,550 (28%)    │
│                                                                     │
└─────────────────────────────────────────────────────────────────────┘
```

### 1.5 Booking Request Email to Supplier

```
┌─────────────────────────────────────────────────────────────────────┐
│  BOOKING REQUEST EMAIL (Auto-generated)                             │
├─────────────────────────────────────────────────────────────────────┤
│                                                                     │
│  To: reservations@krugerlodge.co.za                                 │
│  Subject: Booking Request - 15-18 Mar 2025 - Safari DMC             │
│                                                                     │
│  ─────────────────────────────────────────────────────────────      │
│                                                                     │
│  Dear Kruger Safari Lodge,                                          │
│                                                                     │
│  Please confirm availability for the following booking:             │
│                                                                     │
│  Our Reference: BK-2025-0042                                        │
│  Service: Luxury Suite                                              │
│  Check-in: 15 March 2025                                            │
│  Check-out: 18 March 2025 (3 nights)                                │
│  Rooms: 2                                                           │
│  Guests: 4 adults                                                   │
│  Lead Guest: Mr. John Thompson (UK)                                 │
│  Meal Plan: Full Board                                              │
│                                                                     │
│  Special Requests:                                                  │
│  - Rooms with view if possible                                      │
│  - Vegetarian meal for 1 guest                                      │
│                                                                     │
│  Please confirm with your reference number.                         │
│                                                                     │
│  Thank you,                                                         │
│  Safari DMC Team                                                    │
│  +27 21 123 4567                                                    │
│                                                                     │
└─────────────────────────────────────────────────────────────────────┘
```

### 1.6 Voucher Generation

```
┌─────────────────────────────────────────────────────────────────────┐
│                          SERVICE VOUCHER                            │
│                                                                     │
│  [DMC LOGO]                              Voucher No: V-2025-0042-01 │
│                                                                     │
│  ─────────────────────────────────────────────────────────────      │
│                                                                     │
│  TO: Kruger Safari Lodge                                            │
│      reservations@krugerlodge.co.za | +27 13 123 4567              │
│                                                                     │
│  ─────────────────────────────────────────────────────────────      │
│                                                                     │
│  GUEST DETAILS                                                      │
│  Lead Guest: Mr. John Thompson                                      │
│  Nationality: United Kingdom                                        │
│  Total Guests: 4 adults                                             │
│                                                                     │
│  SERVICE DETAILS                                                    │
│  Service: Accommodation - Luxury Suite                              │
│  Check-in: 15 March 2025 (14:00)                                   │
│  Check-out: 18 March 2025 (10:00)                                  │
│  Nights: 3                                                          │
│  Rooms: 2                                                           │
│  Meal Plan: Full Board                                              │
│                                                                     │
│  YOUR REFERENCE: KSL-2025-5678                                      │
│  OUR REFERENCE: BK-2025-0042                                        │
│                                                                     │
│  ─────────────────────────────────────────────────────────────      │
│                                                                     │
│  SPECIAL REQUESTS                                                   │
│  • Rooms with view if possible                                      │
│  • Vegetarian meal for 1 guest                                      │
│                                                                     │
│  ─────────────────────────────────────────────────────────────      │
│                                                                     │
│  PAYMENT: Direct billing to Safari DMC                              │
│                                                                     │
│  ─────────────────────────────────────────────────────────────      │
│  Safari DMC | Tel: +27 21 123 4567 | info@safaridmc.com            │
│                                                                     │
└─────────────────────────────────────────────────────────────────────┘
```

---

## Phase 2: B2B Client Management (2-3 weeks)
**Priority**: 🔴 Critical  
**Goal**: Company accounts with credit terms for tour operator clients

### 2.1 Enhanced Client Entity (B2B Model)

```csharp
public class Client
{
    public int Id { get; set; }
    
    // Company vs Individual
    public ClientType Type { get; set; }
    
    // Company Details (B2B)
    public string CompanyName { get; set; }
    public string? TradingAs { get; set; }
    public string? RegistrationNumber { get; set; }
    public string? VatNumber { get; set; }
    
    // Primary Contact
    public string? PrimaryContactName { get; set; }
    public string? PrimaryContactEmail { get; set; }
    public string? PrimaryContactPhone { get; set; }
    
    // Address
    public string? Address { get; set; }
    public string? City { get; set; }
    public string? Country { get; set; }
    
    // B2B Specific
    public ClientCategory Category { get; set; }
    public int CreditTermDays { get; set; } = 30;  // 30, 60, 90 days
    public decimal? CreditLimit { get; set; }
    public string PreferredCurrencyCode { get; set; } = "USD";
    
    // Markup/Pricing Tier
    public int? PricingTierId { get; set; }
    public PricingTier? PricingTier { get; set; }
    
    // Account Status
    public AccountStatus Status { get; set; }
    public string? InternalNotes { get; set; }
    
    // Timestamps
    public DateTime CreatedAt { get; set; }
    public DateTime? LastBookingAt { get; set; }
    
    // Navigation
    public List<ClientContact> Contacts { get; set; }  // Multiple contacts
    public List<Quote> Quotes { get; set; }
    public List<Booking> Bookings { get; set; }
    public List<Invoice> Invoices { get; set; }
}

public enum ClientType
{
    Company,      // Tour operator, travel agent (B2B)
    Individual    // Direct booking (rare for DMCs)
}

public enum ClientCategory
{
    TourOperator,
    TravelAgent,
    OnlineTA,
    Corporate,
    Direct
}

public enum AccountStatus
{
    Active,
    OnHold,       // Credit issues
    Suspended,
    Archived
}
```

### 2.2 Multiple Contacts per Company

```csharp
public class ClientContact
{
    public int Id { get; set; }
    public int ClientId { get; set; }
    public Client Client { get; set; }
    
    public string Name { get; set; }
    public string? JobTitle { get; set; }
    public string Email { get; set; }
    public string? Phone { get; set; }
    public string? Mobile { get; set; }
    
    public bool IsPrimary { get; set; }
    public bool ReceivesInvoices { get; set; }
    public bool ReceivesQuotes { get; set; }
    
    public string? Notes { get; set; }
}
```

### 2.3 Pricing Tiers (Volume-Based Markup)

```csharp
public class PricingTier
{
    public int Id { get; set; }
    public string Name { get; set; }           // "Standard", "Preferred", "VIP"
    public string? Description { get; set; }
    
    public decimal DefaultMarkupPercent { get; set; }  // 15%, 12%, 10%
    
    // OR category-based markup
    public decimal? HotelMarkupPercent { get; set; }
    public decimal? TransferMarkupPercent { get; set; }
    public decimal? ExcursionMarkupPercent { get; set; }
}
```

### 2.4 Client List View

```
┌─────────────────────────────────────────────────────────────────────┐
│  👥 Clients (Tour Operators & Partners)            [+ Add Client]   │
├─────────────────────────────────────────────────────────────────────┤
│                                                                     │
│  Filter: [All Categories ▾] [Active ▾] Search: [____________]       │
│                                                                     │
│  ───────────────────────────────────────────────────────────────    │
│                                                                     │
│  Safari Adventures Ltd                    Tour Operator | Active    │
│  Dubai, UAE | 60-day terms | USD                                    │
│  12 bookings | R1,245,000 lifetime | R125,000 outstanding           │
│  Last booking: 2 days ago                        [View] [Quote]     │
│                                                                     │
│  ───────────────────────────────────────────────────────────────    │
│                                                                     │
│  European Tours GmbH                      Tour Operator | Active    │
│  Munich, Germany | 30-day terms | EUR                               │
│  8 bookings | €89,500 lifetime | €12,300 outstanding                │
│  Last booking: 1 week ago                        [View] [Quote]     │
│                                                                     │
│  ───────────────────────────────────────────────────────────────    │
│                                                                     │
│  World Wanderers                          Travel Agent | On Hold    │
│  London, UK | 30-day terms | GBP          ⚠️ Overdue invoices       │
│  3 bookings | £15,200 lifetime | £8,500 outstanding                 │
│  Last booking: 3 months ago                      [View] [Quote]     │
│                                                                     │
└─────────────────────────────────────────────────────────────────────┘
```

---

## Phase 3: Payment Tracking (2-3 weeks)
**Priority**: 🔴 Critical  
**Goal**: Track what clients owe and what's been paid

### 3.1 Client Payment Entity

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
    public string? Reference { get; set; }  // Bank reference
    public string? Notes { get; set; }
    
    // Link to invoice (optional)
    public int? InvoiceId { get; set; }
    public Invoice? Invoice { get; set; }
    
    public DateTime CreatedAt { get; set; }
    public string CreatedByUserId { get; set; }
}

public enum PaymentType
{
    Deposit,
    PartPayment,
    BalancePayment,
    FullPayment,
    Refund
}

public enum PaymentMethod
{
    BankTransfer,
    CreditCard,
    PayPal,
    Wise,
    Cash,
    Other
}
```

### 3.2 Client Account Statement

```
┌─────────────────────────────────────────────────────────────────────┐
│  📊 STATEMENT OF ACCOUNT                                            │
│                                                                     │
│  Safari Adventures Ltd                                              │
│  Account #: SA-001 | Terms: 60 days                                 │
│  Period: 1 Nov 2025 - 30 Nov 2025                                  │
│                                                                     │
├─────────────────────────────────────────────────────────────────────┤
│                                                                     │
│  Date       Reference    Description              Debit    Credit   │
│  ─────────────────────────────────────────────────────────────      │
│  01 Nov     B/F          Balance brought forward  $12,500           │
│  05 Nov     INV-0042     Thompson Safari          $8,250            │
│  08 Nov     PAY-0089     Payment received                  $12,500  │
│  12 Nov     INV-0045     Williams Family          $6,800            │
│  15 Nov     INV-0048     Corporate Group          $24,500           │
│  22 Nov     PAY-0092     Payment received                  $8,250   │
│  ─────────────────────────────────────────────────────────────      │
│                                       BALANCE DUE:         $31,300  │
│                                                                     │
│  ─────────────────────────────────────────────────────────────      │
│  AGING SUMMARY                                                      │
│  Current (0-30 days):    $24,500                                    │
│  31-60 days:             $6,800                                     │
│  61-90 days:             $0                                         │
│  Over 90 days:           $0                                         │
│                                                                     │
└─────────────────────────────────────────────────────────────────────┘
```

---

## Phase 4: Group Handling (3-4 weeks)
**Priority**: 🟡 High  
**Goal**: Pax-based pricing and group operations

### 4.1 Group Quote Enhancements

```csharp
public class Quote
{
    // ... existing fields ...
    
    // Group handling
    public bool IsGroup { get; set; }
    public int Pax { get; set; }
    public int? Adults { get; set; }
    public int? Children { get; set; }
    public int? Infants { get; set; }
    
    // FOC (Free of Charge) calculation
    public int? FocPax { get; set; }           // Free passengers
    public string? FocBasis { get; set; }      // "1 FOC per 15 pax"
    
    // Group leader
    public string? GroupLeaderName { get; set; }
    public string? GroupNationality { get; set; }
}
```

### 4.2 Pax-Based Pricing on Rate Cards

```csharp
public class RateCardPricing
{
    // ... existing fields ...
    
    // Pax tiers
    public int? MinPax { get; set; }
    public int? MaxPax { get; set; }
    
    // Different rates for group sizes
    // Rate A: 1-9 pax
    // Rate B: 10-19 pax (maybe 10% less)
    // Rate C: 20+ pax (maybe 15% less)
}
```

### 4.3 Group Quote UI

```
┌─────────────────────────────────────────────────────────────────────┐
│  📋 NEW GROUP QUOTE                                                 │
├─────────────────────────────────────────────────────────────────────┤
│                                                                     │
│  Client: [Safari Adventures Ltd ▾]                                  │
│                                                                     │
│  GROUP DETAILS                                                      │
│  ───────────────────────────────────────────────────────────────    │
│  Group Name: [German Summer Safari 2025        ]                    │
│  Group Leader: [Hans Mueller                   ]                    │
│  Nationality: [Germany ▾]                                           │
│                                                                     │
│  PASSENGERS                                                         │
│  ───────────────────────────────────────────────────────────────    │
│  Adults (12+):    [22]     Children (2-11): [4]                     │
│  Infants (0-1):   [0]      TOTAL PAX: 26                            │
│                                                                     │
│  FOC Calculation: 1 free per 15 paying → 1 FOC                      │
│  Paying Pax: 25 | FOC: 1                                            │
│                                                                     │
│  TRAVEL DATES                                                       │
│  ───────────────────────────────────────────────────────────────    │
│  Arrival: [15 Mar 2025]    Departure: [22 Mar 2025]                │
│                                                                     │
│  [Continue to Service Selection →]                                  │
│                                                                     │
└─────────────────────────────────────────────────────────────────────┘
```

### 4.4 Group Costing Summary

```
┌─────────────────────────────────────────────────────────────────────┐
│  GROUP COSTING: German Summer Safari 2025                           │
│  26 pax (25 paying + 1 FOC) | 15-22 Mar 2025                       │
├─────────────────────────────────────────────────────────────────────┤
│                                                                     │
│  Service                     Per Pax    Total      Notes            │
│  ─────────────────────────────────────────────────────────────      │
│  Kruger Lodge (3N FB)        $450       $11,250    25 paying        │
│  Cape Grace (4N BB)          $380       $9,500     25 paying        │
│  Transfers (all)             $85        $2,210     26 pax           │
│  Game Drives (2)             $120       $3,120     26 pax           │
│  Cape Town Tour              $65        $1,690     26 pax           │
│  ─────────────────────────────────────────────────────────────      │
│  TOTAL COST                             $27,770                     │
│                                                                     │
│  Markup (15%)                           $4,166                      │
│  SELLING PRICE                          $31,936                     │
│  Per paying pax                         $1,277                      │
│                                                                     │
│  ─────────────────────────────────────────────────────────────      │
│  MARGIN: $4,166 (15%)                                               │
│                                                                     │
└─────────────────────────────────────────────────────────────────────┘
```

---

## Phase 5: Rooming Lists (2 weeks)
**Priority**: 🟡 High (Enterprise tier)  
**Goal**: Manage guest details for groups

### 5.1 Rooming List Entity

```csharp
public class RoomingListEntry
{
    public int Id { get; set; }
    public int BookingId { get; set; }
    public Booking Booking { get; set; }
    
    // Guest details
    public int GuestNumber { get; set; }
    public string Title { get; set; }       // Mr, Mrs, Ms, etc.
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string? Nationality { get; set; }
    public string? PassportNumber { get; set; }
    public DateTime? DateOfBirth { get; set; }
    
    public GuestType GuestType { get; set; }
    
    // Room allocation
    public string? RoomType { get; set; }
    public int? RoomNumber { get; set; }
    public string? RoomSharing { get; set; }  // "Sharing with: J. Smith"
    
    // Dietary/Special needs
    public string? DietaryRequirements { get; set; }
    public string? SpecialRequests { get; set; }
    
    // Flight details
    public string? ArrivalFlight { get; set; }
    public DateTime? ArrivalTime { get; set; }
    public string? DepartureFlight { get; set; }
    public DateTime? DepartureTime { get; set; }
}

public enum GuestType
{
    Adult,
    Child,
    Infant,
    GroupLeader,
    FOC
}
```

### 5.2 Rooming List UI

```
┌─────────────────────────────────────────────────────────────────────┐
│  📋 ROOMING LIST                                    [Import Excel]  │
│  BK-2025-0042 | German Summer Safari | 26 pax                       │
├─────────────────────────────────────────────────────────────────────┤
│                                                                     │
│  KRUGER SAFARI LODGE (15-18 Mar) - 13 rooms allocated              │
│  ───────────────────────────────────────────────────────────────    │
│                                                                     │
│  Room 1 - Twin      │ Mr Hans Mueller (Leader) + Mr Karl Weber     │
│  Room 2 - Twin      │ Mr Peter Schmidt + Mr Frank Hoffman          │
│  Room 3 - Double    │ Mr/Mrs Johannes & Anna Becker                │
│  Room 4 - Double    │ Mr/Mrs Wolfgang & Brigitte Fischer           │
│  Room 5 - Triple    │ Mr/Mrs Muller + Child (8)                    │
│  Room 6 - Twin      │ Ms Claudia Richter + Ms Sabine Lang          │
│  Room 7 - Single    │ Mr Thomas Braun (FOC)                        │
│  ...                                                                │
│                                                                     │
│  ───────────────────────────────────────────────────────────────    │
│  [+ Add Guest] [Edit Allocations] [Export to Excel] [Send to Hotel] │
│                                                                     │
└─────────────────────────────────────────────────────────────────────┘
```

### 5.3 Excel Import

```
┌─────────────────────────────────────────────────────────────────────┐
│  IMPORT ROOMING LIST                                                │
├─────────────────────────────────────────────────────────────────────┤
│                                                                     │
│  Upload Excel or CSV file from your tour operator:                  │
│                                                                     │
│  ┌─────────────────────────────────────────────────────────────┐    │
│  │                                                             │    │
│  │          📁 Drag & drop file here                          │    │
│  │             or click to browse                             │    │
│  │                                                             │    │
│  │          Supports: .xlsx, .xls, .csv                       │    │
│  │                                                             │    │
│  └─────────────────────────────────────────────────────────────┘    │
│                                                                     │
│  ───────────────────────────────────────────────────────────────    │
│                                                                     │
│  COLUMN MAPPING (auto-detected, adjust if needed)                   │
│                                                                     │
│  Your Column          →    Our Field                                │
│  "Guest Name"         →    [Full Name ▾]                            │
│  "Passport"           →    [Passport Number ▾]                      │
│  "DOB"                →    [Date of Birth ▾]                        │
│  "Room Type"          →    [Room Type ▾]                            │
│  "Sharing With"       →    [Room Sharing ▾]                         │
│                                                                     │
│  [Preview Import] [Cancel]                                          │
│                                                                     │
└─────────────────────────────────────────────────────────────────────┘
```

---

## Phase 6: Supplier Payment Tracking (2-3 weeks)
**Priority**: 🔴 Critical  
**Goal**: Track what you owe to suppliers and reconcile

### 6.1 Supplier Ledger

```
┌─────────────────────────────────────────────────────────────────────┐
│  💰 SUPPLIER PAYMENTS                              [Export CSV]     │
├─────────────────────────────────────────────────────────────────────┤
│                                                                     │
│  Filter: [All Suppliers ▾] [This Month ▾] [Unpaid Only ☑]          │
│                                                                     │
│  TOTAL OWED: R285,500 across 8 suppliers                            │
│                                                                     │
│  ───────────────────────────────────────────────────────────────    │
│                                                                     │
│  Kruger Safari Lodge                                   ⚠️ Due soon  │
│  ┌─────────────────────────────────────────────────────────────┐    │
│  │  Owed: R78,000 (4 bookings)              [View] [Record Payment] │
│  │  Payment terms: 30 days                                     │    │
│  │                                                             │    │
│  │  BK-0042  German Safari      15-18 Mar  R36,000  Due: 15 Apr│    │
│  │  BK-0039  UK Couple          10-12 Mar  R12,000  Due: 10 Apr│    │
│  │  BK-0045  US Family          22-25 Mar  R18,000  Due: 22 Apr│    │
│  │  BK-0048  Dutch Group        28-31 Mar  R12,000  Due: 28 Apr│    │
│  └─────────────────────────────────────────────────────────────┘    │
│                                                                     │
│  Cape Grace Hotel                                                   │
│  ┌─────────────────────────────────────────────────────────────┐    │
│  │  Owed: R55,000 (2 bookings)              [View] [Record Payment] │
│  │  Payment terms: 45 days                                     │    │
│  │                                                             │    │
│  │  BK-0042  German Safari      18-22 Mar  R38,000  Due: 30 Apr│    │
│  │  BK-0045  US Family          25-28 Mar  R17,000  Due: 5 May │    │
│  └─────────────────────────────────────────────────────────────┘    │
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
    
    // Link to specific booking items being paid
    public List<SupplierPaymentItem> Items { get; set; }
    
    public DateTime CreatedAt { get; set; }
    public string CreatedByUserId { get; set; }
}

public class SupplierPaymentItem
{
    public int Id { get; set; }
    public int SupplierPaymentId { get; set; }
    public int BookingItemId { get; set; }
    public decimal Amount { get; set; }
}
```

---

## Phase 7: Calendar View (2 weeks)
**Priority**: 🟡 High  
**Goal**: Visual overview of bookings and operations

### 7.1 Calendar Views

```
┌─────────────────────────────────────────────────────────────────────┐
│  📅 OPERATIONS CALENDAR                    [Month ▾] [Day] [List]   │
│     ◀ March 2025 ▶                                                  │
├─────────────────────────────────────────────────────────────────────┤
│                                                                     │
│  Mon    Tue    Wed    Thu    Fri    Sat    Sun                      │
│  ─────────────────────────────────────────────────────────────      │
│                                  1      2                           │
│                                                                     │
│  3      4      5      6      7      8      9                        │
│                                                                     │
│  10     11     12     13     14     15     16                       │
│  ┌UK─┐                           ┌──German Safari Group──┐          │
│  │2px│                           │  26 pax | Kruger     │          │
│  └───┘                           │                       │          │
│                                                                     │
│  17     18     19     20     21     22     23                       │
│  ─────────┐                      ┌US─┐    └──────────────┘          │
│  German   │                      │4px│                              │
│  ─────────┘                      └───┘                              │
│                                                                     │
│  24     25     26     27     28     29     30                       │
│         ┌──────US Family──────┐  ┌Dutch┐                            │
│         │  4 pax | Cape Town  │  │ 8px │                            │
│         └─────────────────────┘  └─────┘                            │
│                                                                     │
│  31                                                                 │
│  ───┘                                                               │
│                                                                     │
└─────────────────────────────────────────────────────────────────────┘
```

### 7.2 Daily Operations View

```
┌─────────────────────────────────────────────────────────────────────┐
│  📅 TODAY: 15 March 2025                                            │
├─────────────────────────────────────────────────────────────────────┤
│                                                                     │
│  ARRIVALS (2)                                                       │
│  ───────────────────────────────────────────────────────────────    │
│  🛬 German Safari Group | 26 pax | JNB 10:45                        │
│     Transfer to Kruger (KT-2025-1234) ✅ Confirmed                  │
│     Lead: Hans Mueller | +49 170 1234567                            │
│                                                                     │
│  🛬 UK Couple | 2 pax | CPT 14:30                                   │
│     Self-drive (no transfer)                                        │
│     Lead: John Thompson | +44 7700 123456                           │
│                                                                     │
│  CHECK-INS (2)                                                      │
│  ───────────────────────────────────────────────────────────────    │
│  🏨 German Safari → Kruger Safari Lodge | 13 rooms | FB             │
│     Voucher: ✅ Sent | Supplier Ref: KSL-2025-5678                  │
│                                                                     │
│  🏨 UK Couple → Cape Grace Hotel | 1 room | BB                      │
│     Voucher: ⚠️ Not sent | [Send Voucher]                          │
│                                                                     │
│  DEPARTURES (1)                                                     │
│  ───────────────────────────────────────────────────────────────    │
│  🛫 Japanese Group | 18 pax | JNB 19:00                             │
│     Transfer from Kruger (KT-2025-1198) ✅ Confirmed                │
│                                                                     │
│  ACTIVITIES (3)                                                     │
│  ───────────────────────────────────────────────────────────────    │
│  🦁 Morning Game Drive | German Safari | 06:00                      │
│  🍷 Wine Tasting | UK Couple | 11:00                                │
│  🦁 Sunset Game Drive | German Safari | 16:00                       │
│                                                                     │
└─────────────────────────────────────────────────────────────────────┘
```

---

## Phase 8: Invoicing & Statements (3 weeks)
**Priority**: 🟡 High  
**Goal**: Professional invoicing for B2B clients

### 8.1 Invoice Types

- **Proforma Invoice** - Quote acceptance, before service
- **Deposit Invoice** - Request initial payment (typically 30-50%)
- **Balance Invoice** - Remaining amount due
- **Full Invoice** - Complete amount for immediate bookings
- **Credit Note** - For cancellations/adjustments

### 8.2 B2B Invoice with Credit Terms

```
┌─────────────────────────────────────────────────────────────────────┐
│                                                                     │
│  [DMC LOGO]                                    TAX INVOICE          │
│                                                                     │
│  Safari DMC (Pty) Ltd                                               │
│  123 Main Road, Cape Town, 8001                                     │
│  VAT No: 4123456789 | Reg: 2015/123456/07                          │
│                                                                     │
│  ─────────────────────────────────────────────────────────────      │
│                                                                     │
│  Invoice: INV-2025-0042              Date: 7 December 2025          │
│  Booking: BK-2025-0042               Due: 5 February 2026           │
│  Your Ref: SA-GER-0315                                              │
│                                                                     │
│  Bill To:                           Payment Terms: 60 days          │
│  Safari Adventures Ltd                                              │
│  Dubai Tourism Building                                             │
│  Dubai, UAE                                                         │
│  VAT: AE123456789                                                   │
│                                                                     │
│  ─────────────────────────────────────────────────────────────      │
│  GUEST: German Summer Safari Group (26 pax)                         │
│  TRAVEL: 15 - 22 March 2025                                         │
│  ─────────────────────────────────────────────────────────────      │
│                                                                     │
│  Description                              Qty     Rate      Amount  │
│  ─────────────────────────────────────────────────────────────      │
│  Kruger Safari Lodge                                                │
│  Luxury Suite, Full Board                 13 rooms  $520    $20,280 │
│  15-18 March 2025 (3 nights)              x 3 nights                │
│                                                                     │
│  Cape Grace Hotel                                                   │
│  Superior Room, B&B                       13 rooms  $420    $21,840 │
│  18-22 March 2025 (4 nights)              x 4 nights                │
│                                                                     │
│  Transfers (Airport + Inter-hotel)        26 pax    $85     $2,210  │
│                                                                     │
│  Game Drives (2 x morning safari)         26 pax    $120    $3,120  │
│                                                                     │
│  Cape Town City Tour                      26 pax    $65     $1,690  │
│                                                                     │
│  ─────────────────────────────────────────────────────────────      │
│                                              Subtotal:    $49,140   │
│                                              VAT (0%):         $0   │
│                                              TOTAL USD:   $49,140   │
│                                                                     │
│  ─────────────────────────────────────────────────────────────      │
│                                                                     │
│  PAYMENT DETAILS                                                    │
│  Bank: First National Bank | Swift: FIABORNJXXX                     │
│  Account: Safari DMC (Pty) Ltd                                      │
│  Account No: 62123456789 (USD)                                      │
│  Reference: INV-2025-0042                                           │
│                                                                     │
│  ─────────────────────────────────────────────────────────────      │
│  Payment due within 60 days. Thank you for your business.           │
│                                                                     │
└─────────────────────────────────────────────────────────────────────┘
```

---

## Phase 9: WhatsApp Integration (2 weeks)
**Priority**: 🟢 Medium  
**Goal**: Quick communication with operators and suppliers

### 9.1 DMC-Specific Templates

```
BOOKING_CONFIRMATION:
"Hi {{contactName}},

Booking confirmed! ✅

Ref: {{bookingRef}}
Guest: {{leadGuestName}}
Travel: {{startDate}} - {{endDate}}
Services: {{servicesSummary}}

Total: {{currency}} {{total}}
Payment due: {{dueDate}}

Invoice attached.

{{dmcName}}"

─────────────────────────────────────

SUPPLIER_REQUEST:
"Hi {{supplierContact}},

New booking request for {{dmcName}}:

Service: {{serviceName}}
Date: {{serviceDate}}
Guests: {{pax}} pax
Lead: {{leadGuestName}}

Please confirm availability.

Our Ref: {{bookingRef}}"

─────────────────────────────────────

PAYMENT_REMINDER:
"Hi {{contactName}},

Friendly reminder: Invoice {{invoiceNumber}} for {{currency}} {{amount}} is due on {{dueDate}}.

Booking: {{bookingRef}}

Bank details in invoice attached.

{{dmcName}}"
```

---

## Future Phases (Backlog)

### Phase 10: Series/Block Bookings
For DMCs handling recurring groups or allotments.
- Block booking templates
- Series management
- Allotment tracking (basic)

### Phase 11: Reports & Analytics
- Booking performance by client
- Revenue by destination/supplier
- Margin analysis
- Seasonal trends
- Agent performance

### Phase 12: Excel Rate Import
- Upload supplier rate sheets
- Column mapping wizard
- Validation and preview
- Merge with existing rate cards

### Phase 13: API Access
- REST API for integrations
- Webhook notifications
- Third-party connections (Wetu, etc.)

### Phase 14: Client Portal (Optional)
- Tour operators view their bookings
- Download invoices/vouchers
- Payment status visibility

---

## What We're NOT Building

| Feature | Reason |
|---------|--------|
| **GDS/Live availability** | DMCs work offline; adds massive complexity |
| **Online payment processing** | B2B = bank transfers; card processing fees kill margin |
| **Full accounting system** | Integrate with Xero/Sage if needed |
| **Itinerary design** | Let Wetu handle that; we do rates and operations |
| **Native mobile app** | PWA is sufficient for this workflow |
| **Complex allotment management** | Most small DMCs don't need it |
| **Airline ticketing** | Different business entirely |
| **End-consumer portal** | We're B2B; consumers book via tour operators |

---

## Timeline Summary

```
DEC 2024 ──────────────────────────────────────────────────────────────
│
├── Phase 0: UX Excellence (2-3 weeks)
│   ├── DMC-focused onboarding wizard
│   ├── Feature tours
│   ├── Empty states & contextual help
│   └── Keyboard shortcuts
│
JAN 2025 ──────────────────────────────────────────────────────────────
│
├── Phase 1: Bookings + Supplier Operations (4-6 weeks)
│   ├── Quote → Booking conversion
│   ├── Supplier confirmation workflow
│   ├── Voucher generation
│   └── Booking request emails
│
├── Phase 2: B2B Client Management (2-3 weeks)
│   ├── Company accounts
│   ├── Multiple contacts
│   ├── Credit terms
│   └── Pricing tiers
│
FEB 2025 ──────────────────────────────────────────────────────────────
│
├── Phase 3: Payment Tracking (2-3 weeks)
│   ├── Client payments
│   ├── Aging reports
│   └── Account statements
│
MAR 2025 ──────────────────────────────────────────────────────────────
│
├── Phase 4: Group Handling (3-4 weeks)
│   ├── Pax-based pricing
│   ├── FOC calculations
│   ├── Group costing
│   └── Enhanced quote builder
│
├── Phase 5: Rooming Lists (2 weeks) [Enterprise]
│   ├── Guest management
│   ├── Room allocation
│   └── Excel import
│
APR 2025 ──────────────────────────────────────────────────────────────
│
├── Phase 6: Supplier Payment Tracking (2-3 weeks)
│   ├── Supplier ledger
│   ├── Payment recording
│   └── Reconciliation
│
├── Phase 7: Calendar View (2 weeks)
│   ├── Monthly calendar
│   ├── Daily operations view
│   └── iCal export
│
MAY 2025 ──────────────────────────────────────────────────────────────
│
├── Phase 8: Invoicing + Statements (3 weeks)
│   ├── B2B invoice generation
│   ├── Credit notes
│   └── Statement generation
│
├── Phase 9: WhatsApp (2 weeks)
│   ├── Click-to-chat
│   ├── Business API (BYOK)
│   └── DMC templates
│
JUN 2025 ──────────────────────────────────────────────────────────────
│
└── 🎉 FULL DMC OPERATIONS SYSTEM
    Ready for Dubai launch + beyond
```

---

## Success Metrics

| Metric | Target |
|--------|--------|
| **Quote creation time** | <10 min (vs 45-90 min in Excel) |
| **Supplier confirmation tracking** | 100% of items tracked |
| **Payment visibility** | Real-time client + supplier balances |
| **Onboarding completion** | >80% complete wizard |
| **Churn rate** | <5% monthly |
| **NPS score** | >50 |

---

## Technical Notes

### Database Migrations Required

**Phase 1-2:**
- `Bookings` table (enhanced for DMC operations)
- `BookingItems` table (with supplier status workflow)
- `Vouchers` table
- `Clients` table (enhanced for B2B)
- `ClientContacts` table
- `PricingTiers` table

**Phase 3-6:**
- `BookingPayments` table
- `Invoices` table
- `SupplierPayments` table
- `SupplierPaymentItems` table
- `RoomingListEntries` table

**Phase 8:**
- `Statements` table (or generated on-the-fly)

### New Module Structure

```
Modules/
├── Bookings/           # Core booking + supplier workflow
├── Clients/            # B2B client management (enhanced)
├── Payments/           # Client payment tracking
├── SupplierPayments/   # What we owe suppliers
├── Groups/             # Group handling extensions
├── RoomingLists/       # Guest management (Enterprise)
├── Calendar/           # Operations calendar
├── Invoicing/          # B2B invoicing + statements
├── Vouchers/           # Service voucher generation
├── WhatsApp/           # Messaging integration
└── Onboarding/         # Setup wizard
```

---

*Last updated: December 2024*
