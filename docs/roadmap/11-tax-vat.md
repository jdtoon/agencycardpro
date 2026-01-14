# Phase 11 — Tax/VAT & Multi-Currency Support

> **Status:** 🔲 Planned  
> **Priority:** High  
> **Modules:** `src/Modules/Quotes/`, `src/Modules/Bookings/`, `src/Modules/Invoicing/`, `src/Modules/Settings/`, `src/Modules/Payments/`

## Overview

Add tax/VAT calculation support across quotes, bookings, and invoices. Agencies need to charge VAT to clients and track tax obligations. Support multiple tax rates (standard, reduced, exempt) and per-item tax configuration.

Additionally, add multi-currency support for international bookings where suppliers invoice in foreign currencies (USD, EUR, GBP) but clients pay in local currency (ZAR).

## Why This Matters

- **Legal compliance**: South African agencies must charge 15% VAT on domestic services
- **International bookings**: Some services are zero-rated for export
- **Accurate invoicing**: Invoices must show tax breakdown
- **Reporting**: Need tax totals for VAT returns
- **Global suppliers**: International hotels/airlines invoice in USD/EUR
- **Exchange rate tracking**: Record rate at booking vs payment for P&L accuracy

---

## Scope

### 11A — Tax Configuration (Settings)

**Goal:** Configure default tax rates and agency tax registration details.

#### Data Model

```csharp
// src/Modules/Settings/Entities/TaxSettings.cs
public class TaxSettings
{
    public int Id { get; set; }
    public string TenantId { get; set; }
    
    // Agency VAT registration
    public string VatNumber { get; set; }
    public bool IsVatRegistered { get; set; }
    
    // Default tax rate
    public decimal DefaultTaxRate { get; set; } = 15.00m; // SA VAT
    public string DefaultTaxLabel { get; set; } = "VAT";
    
    // Tax calculation method
    public TaxCalculation TaxCalculation { get; set; } = TaxCalculation.Exclusive;
}

public enum TaxCalculation
{
    Exclusive,  // Add tax on top of price
    Inclusive   // Price includes tax
}
```

```csharp
// src/Modules/Settings/Entities/TaxRate.cs
public class TaxRate
{
    public int Id { get; set; }
    public string TenantId { get; set; }
    
    public string Name { get; set; }         // "Standard", "Reduced", "Zero-rated", "Exempt"
    public string Code { get; set; }         // "STD", "RED", "ZER", "EXE"
    public decimal Rate { get; set; }        // 15, 0, etc.
    public bool IsDefault { get; set; }
    public bool IsActive { get; set; } = true;
    
    public DateTime CreatedAt { get; set; }
}
```

#### Migration

```csharp
// Add TaxRateId to existing entities
public class QuoteItem
{
    // ... existing properties
    public int? TaxRateId { get; set; }
    public TaxRate TaxRate { get; set; }
}

public class BookingItem
{
    // ... existing properties
    public int? TaxRateId { get; set; }
    public TaxRate TaxRate { get; set; }
}

public class InvoiceLineItem
{
    // ... existing properties
    public int? TaxRateId { get; set; }
    public TaxRate TaxRate { get; set; }
    public decimal TaxAmount { get; set; }
}
```

#### Settings UI

Add Tax tab to Settings page:

```html
<!-- Settings/_TaxSettings.cshtml -->
<div class="settings-section">
    <h3>🧾 Tax Configuration</h3>
    
    <form hx-post="/Settings/Tax" hx-swap="none">
        <div class="form-group">
            <label>VAT Registration Number</label>
            <input type="text" name="VatNumber" value="@Model.VatNumber" 
                   placeholder="e.g., 4123456789" />
        </div>
        
        <div class="form-group">
            <label class="checkbox">
                <input type="checkbox" name="IsVatRegistered" @(Model.IsVatRegistered ? "checked" : "") />
                Agency is VAT registered
            </label>
        </div>
        
        <div class="form-group">
            <label>Default Tax Rate</label>
            <select name="DefaultTaxRate">
                @foreach (var rate in Model.TaxRates)
                {
                    <option value="@rate.Id" @(rate.IsDefault ? "selected" : "")>
                        @rate.Name (@rate.Rate%)
                    </option>
                }
            </select>
        </div>
        
        <div class="form-group">
            <label>Price Display</label>
            <select name="TaxCalculation">
                <option value="Exclusive">Prices exclude tax (add tax on top)</option>
                <option value="Inclusive">Prices include tax</option>
            </select>
        </div>
        
        <button type="submit" class="btn btn-primary">Save Tax Settings</button>
    </form>
</div>

<div class="settings-section">
    <h3>Tax Rates</h3>
    <table class="data-table">
        <thead>
            <tr>
                <th>Name</th>
                <th>Code</th>
                <th>Rate</th>
                <th>Default</th>
                <th>Actions</th>
            </tr>
        </thead>
        <tbody id="tax-rates-list">
            @foreach (var rate in Model.TaxRates)
            {
                <partial name="_TaxRateRow" model="rate" />
            }
        </tbody>
    </table>
    <button class="btn btn-secondary" hx-get="/Settings/Tax/Create" hx-target="#tax-rate-modal">
        ➕ Add Tax Rate
    </button>
</div>
```

---

### 11B — Tax in Quotes

**Goal:** Show tax breakdown on quote items and totals.

#### Quote Builder Changes

Add tax rate selector per item:

```html
<!-- In quote item row -->
<div class="quote-item-tax">
    <select name="Items[@index].TaxRateId" class="tax-rate-select">
        <option value="">No tax</option>
        @foreach (var rate in ViewBag.TaxRates)
        {
            <option value="@rate.Id">@rate.Name (@rate.Rate%)</option>
        }
    </select>
</div>
```

#### Quote Totals Calculation

```csharp
// src/Modules/Quotes/Services/QuoteCalculationService.cs
public class QuoteTotals
{
    public decimal Subtotal { get; set; }      // Before tax
    public decimal TaxTotal { get; set; }      // Sum of all tax
    public decimal GrandTotal { get; set; }    // Subtotal + Tax
    public List<TaxBreakdown> TaxBreakdown { get; set; }
}

public class TaxBreakdown
{
    public string TaxName { get; set; }        // "VAT 15%"
    public decimal Rate { get; set; }
    public decimal TaxableAmount { get; set; } // Sum of items at this rate
    public decimal TaxAmount { get; set; }     // Calculated tax
}

public QuoteTotals CalculateTotals(Quote quote)
{
    var totals = new QuoteTotals();
    var taxGroups = new Dictionary<int, TaxBreakdown>();
    
    foreach (var item in quote.Items)
    {
        var itemTotal = item.Quantity * item.UnitPrice;
        totals.Subtotal += itemTotal;
        
        if (item.TaxRateId.HasValue && item.TaxRate != null)
        {
            var taxAmount = itemTotal * (item.TaxRate.Rate / 100);
            totals.TaxTotal += taxAmount;
            
            if (!taxGroups.ContainsKey(item.TaxRateId.Value))
            {
                taxGroups[item.TaxRateId.Value] = new TaxBreakdown
                {
                    TaxName = $"{item.TaxRate.Name} ({item.TaxRate.Rate}%)",
                    Rate = item.TaxRate.Rate
                };
            }
            taxGroups[item.TaxRateId.Value].TaxableAmount += itemTotal;
            taxGroups[item.TaxRateId.Value].TaxAmount += taxAmount;
        }
    }
    
    totals.GrandTotal = totals.Subtotal + totals.TaxTotal;
    totals.TaxBreakdown = taxGroups.Values.ToList();
    
    return totals;
}
```

#### PDF Template Update

Update all 6 PDF templates to show tax breakdown:

```csharp
// In PDF generation
if (totals.TaxBreakdown.Any())
{
    container.Row(row =>
    {
        row.RelativeItem().Text("Subtotal:").SemiBold();
        row.ConstantItem(100).AlignRight().Text(FormatCurrency(totals.Subtotal));
    });
    
    foreach (var tax in totals.TaxBreakdown)
    {
        container.Row(row =>
        {
            row.RelativeItem().Text($"{tax.TaxName}:");
            row.ConstantItem(100).AlignRight().Text(FormatCurrency(tax.TaxAmount));
        });
    }
    
    container.Row(row =>
    {
        row.RelativeItem().Text("Total:").Bold();
        row.ConstantItem(100).AlignRight().Text(FormatCurrency(totals.GrandTotal)).Bold();
    });
}
```

---

### 11C — Tax in Bookings

**Goal:** Carry tax information from quote to booking and calculate supplier vs. margin tax.

#### Booking Conversion

When converting quote to booking, copy tax rate assignments:

```csharp
// In BookingService.ConvertFromQuote()
foreach (var quoteItem in quote.Items)
{
    var bookingItem = new BookingItem
    {
        // ... existing mapping
        TaxRateId = quoteItem.TaxRateId,
    };
    booking.Items.Add(bookingItem);
}
```

#### Booking Display

Show tax in booking details:

```html
<!-- Bookings/_BookingTotals.cshtml -->
<div class="totals-section">
    <div class="total-row">
        <span>Subtotal</span>
        <span>@Model.Subtotal.ToString("C")</span>
    </div>
    @foreach (var tax in Model.TaxBreakdown)
    {
        <div class="total-row tax-row">
            <span>@tax.TaxName</span>
            <span>@tax.TaxAmount.ToString("C")</span>
        </div>
    }
    <div class="total-row grand-total">
        <span>Total</span>
        <span>@Model.GrandTotal.ToString("C")</span>
    </div>
</div>
```

---

### 11D — Tax in Invoices

**Goal:** Generate invoices with proper tax breakdown and VAT number display.

#### Invoice Line Items

```csharp
public class InvoiceLineItem
{
    public int Id { get; set; }
    public int InvoiceId { get; set; }
    
    public string Description { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal LineTotal { get; set; }
    
    // Tax
    public int? TaxRateId { get; set; }
    public TaxRate TaxRate { get; set; }
    public decimal TaxRate_Percentage { get; set; } // Snapshot at invoice time
    public decimal TaxAmount { get; set; }
}
```

#### Invoice PDF

```csharp
// Invoice PDF must show:
// 1. Agency VAT number in header
// 2. Tax column in line items table
// 3. Tax summary section before total

container.Column(col =>
{
    // Header with VAT number
    col.Item().Row(row =>
    {
        row.RelativeItem().Column(c =>
        {
            c.Item().Text(branding.CompanyName).Bold();
            if (!string.IsNullOrEmpty(taxSettings.VatNumber))
            {
                c.Item().Text($"VAT No: {taxSettings.VatNumber}");
            }
        });
    });
    
    // Line items table with Tax column
    col.Item().Table(table =>
    {
        table.ColumnsDefinition(cols =>
        {
            cols.RelativeColumn(3); // Description
            cols.ConstantColumn(50); // Qty
            cols.ConstantColumn(80); // Unit Price
            cols.ConstantColumn(60); // Tax %
            cols.ConstantColumn(80); // Tax Amount
            cols.ConstantColumn(80); // Total
        });
        
        // Header row
        table.Header(header =>
        {
            header.Cell().Text("Description").Bold();
            header.Cell().Text("Qty").Bold();
            header.Cell().Text("Unit Price").Bold();
            header.Cell().Text("Tax").Bold();
            header.Cell().Text("Tax Amt").Bold();
            header.Cell().Text("Total").Bold();
        });
        
        // Line items
        foreach (var item in invoice.LineItems)
        {
            table.Cell().Text(item.Description);
            table.Cell().AlignCenter().Text(item.Quantity.ToString());
            table.Cell().AlignRight().Text(FormatCurrency(item.UnitPrice));
            table.Cell().AlignCenter().Text(item.TaxRate_Percentage > 0 ? $"{item.TaxRate_Percentage}%" : "-");
            table.Cell().AlignRight().Text(FormatCurrency(item.TaxAmount));
            table.Cell().AlignRight().Text(FormatCurrency(item.LineTotal + item.TaxAmount));
        }
    });
});
```

---

## Tax Calculation Service

Centralize all tax calculations:

```csharp
// src/Services/TaxCalculationService.cs
public interface ITaxCalculationService
{
    decimal CalculateTax(decimal amount, decimal rate, TaxCalculation method);
    decimal GetNetAmount(decimal grossAmount, decimal rate, TaxCalculation method);
    TaxBreakdown CalculateBreakdown(IEnumerable<TaxableItem> items);
}

public class TaxCalculationService : ITaxCalculationService
{
    public decimal CalculateTax(decimal amount, decimal rate, TaxCalculation method)
    {
        return method switch
        {
            TaxCalculation.Exclusive => amount * (rate / 100),
            TaxCalculation.Inclusive => amount - (amount / (1 + rate / 100)),
            _ => 0
        };
    }
    
    public decimal GetNetAmount(decimal grossAmount, decimal rate, TaxCalculation method)
    {
        return method switch
        {
            TaxCalculation.Exclusive => grossAmount,
            TaxCalculation.Inclusive => grossAmount / (1 + rate / 100),
            _ => grossAmount
        };
    }
}
```

---

## Acceptance Criteria

- [ ] Tax settings page with VAT number and default rate configuration
- [ ] Manage multiple tax rates (Standard 15%, Zero-rated 0%, Exempt)
- [ ] Quote builder shows tax rate selector per item
- [ ] Quote totals show subtotal, tax breakdown, and grand total
- [ ] Quote PDFs display tax information
- [ ] Tax carries through quote → booking → invoice
- [ ] Invoice PDF shows VAT number and tax columns
- [ ] Tax calculation handles both inclusive and exclusive pricing
- [ ] Reports can filter/aggregate by tax rate

---

## Test Coverage

Add `TaxCalculationServiceTests.cs`:

```csharp
public class TaxCalculationServiceTests
{
    [Theory]
    [InlineData(100, 15, TaxCalculation.Exclusive, 15)]
    [InlineData(115, 15, TaxCalculation.Inclusive, 15)]
    public void CalculateTax_ReturnsCorrectAmount(decimal amount, decimal rate, 
        TaxCalculation method, decimal expected) { }
    
    [Fact] public void CalculateBreakdown_GroupsByTaxRate() { }
    [Fact] public void CalculateBreakdown_HandlesZeroRatedItems() { }
    [Fact] public void CalculateBreakdown_HandlesExemptItems() { }
}
```

---

## Files to Create/Modify

| Action | File |
|--------|------|
| Create | `src/Modules/Settings/Entities/TaxSettings.cs` |
| Create | `src/Modules/Settings/Entities/TaxRate.cs` |
| Create | `src/Services/TaxCalculationService.cs` |
| Create | `src/Services/ITaxCalculationService.cs` |
| Create | `src/Modules/Settings/Views/Settings/_TaxSettings.cshtml` |
| Modify | `src/Modules/Quotes/Entities/QuoteItem.cs` (add TaxRateId) |
| Modify | `src/Modules/Bookings/Entities/BookingItem.cs` (add TaxRateId) |
| Modify | `src/Modules/Invoicing/Entities/InvoiceLineItem.cs` (add tax fields) |
| Modify | `src/Modules/Quotes/Services/QuotePdfService.cs` (add tax display) |
| Modify | `src/Modules/Invoicing/Services/InvoicePdfService.cs` (add tax display) |
| Create | `src/Data/Migrations/XXXXXX_AddTaxSupport.cs` |
| Create | `tests/TaxCalculationServiceTests.cs` |

---

## 11E — Multi-Currency Support

**Goal:** Support foreign currency pricing for suppliers while billing clients in local currency.

### Data Model

```csharp
// src/Modules/Settings/Entities/Currency.cs
public class Currency
{
    public int Id { get; set; }
    public string TenantId { get; set; }
    
    public string Code { get; set; }          // "USD", "EUR", "GBP", "ZAR"
    public string Name { get; set; }          // "US Dollar", "Euro", etc.
    public string Symbol { get; set; }        // "$", "€", "£", "R"
    public int DecimalPlaces { get; set; } = 2;
    public bool IsDefault { get; set; }       // ZAR for SA agencies
    public bool IsActive { get; set; } = true;
    
    public DateTime CreatedAt { get; set; }
}

// src/Modules/Settings/Entities/ExchangeRate.cs
public class ExchangeRate
{
    public int Id { get; set; }
    public string TenantId { get; set; }
    
    public string FromCurrency { get; set; }  // "USD"
    public string ToCurrency { get; set; }    // "ZAR"
    public decimal Rate { get; set; }         // 18.50
    public DateTime EffectiveDate { get; set; }
    public string Source { get; set; }        // "Manual", "API"
    
    public DateTime CreatedAt { get; set; }
}
```

### Booking Item Currency

```csharp
// Extend BookingItem
public class BookingItem
{
    // ... existing properties
    
    // Currency support
    public string SupplierCurrency { get; set; } = "ZAR";
    public decimal SupplierAmount { get; set; }        // Amount in supplier currency
    public decimal ExchangeRate { get; set; } = 1.0m;  // Rate at time of booking
    public decimal LocalAmount { get; set; }           // Amount in local currency (calculated)
}

// Extend SupplierPayment
public class SupplierPayment
{
    // ... existing properties
    
    public string PaymentCurrency { get; set; } = "ZAR";
    public decimal PaymentExchangeRate { get; set; } = 1.0m;  // Rate at payment
    public decimal LocalPaymentAmount { get; set; }            // For reporting
}
```

### UI Changes

**Booking Item Form:**
```html
<!-- Currency selector for supplier costs -->
<div class="row">
    <div class="col-md-4">
        <label>Supplier Currency</label>
        <select name="SupplierCurrency" class="form-select">
            <option value="ZAR" selected>ZAR - South African Rand</option>
            <option value="USD">USD - US Dollar</option>
            <option value="EUR">EUR - Euro</option>
            <option value="GBP">GBP - British Pound</option>
        </select>
    </div>
    <div class="col-md-4">
        <label>Supplier Amount</label>
        <input type="number" name="SupplierAmount" step="0.01" />
    </div>
    <div class="col-md-4">
        <label>Exchange Rate</label>
        <input type="number" name="ExchangeRate" step="0.0001" value="1.0" />
        <small class="text-muted">ZAR equivalent: <span id="localAmount">R 0.00</span></small>
    </div>
</div>
```

**Settings Currency Management:**
```
┌─────────────────────────────────────────────────────────────┐
│ Settings > Currencies                                        │
├─────────────────────────────────────────────────────────────┤
│ Active Currencies                                            │
│ ┌─────────────────────────────────────────────────────────┐ │
│ │ Code │ Name              │ Symbol │ Default │ Actions   │ │
│ ├──────┼───────────────────┼────────┼─────────┼───────────┤ │
│ │ ZAR  │ South African Rand│ R      │ ✓       │           │ │
│ │ USD  │ US Dollar         │ $      │         │ Edit │ ✕  │ │
│ │ EUR  │ Euro              │ €      │         │ Edit │ ✕  │ │
│ └─────────────────────────────────────────────────────────┘ │
│                                                              │
│ Exchange Rates (to ZAR)                                      │
│ ┌─────────────────────────────────────────────────────────┐ │
│ │ From │ Rate    │ Effective     │ Source │ Actions       │ │
│ ├──────┼─────────┼───────────────┼────────┼───────────────┤ │
│ │ USD  │ 18.5000 │ 14 Jan 2026   │ Manual │ Edit          │ │
│ │ EUR  │ 20.2500 │ 14 Jan 2026   │ Manual │ Edit          │ │
│ │ GBP  │ 23.1000 │ 14 Jan 2026   │ Manual │ Edit          │ │
│ └─────────────────────────────────────────────────────────┘ │
│                                         [+ Add Rate]        │
└─────────────────────────────────────────────────────────────┘
```

### Service Layer

```csharp
// src/Services/CurrencyService.cs
public interface ICurrencyService
{
    Task<List<Currency>> GetActiveCurrenciesAsync();
    Task<Currency> GetDefaultCurrencyAsync();
    Task<decimal> GetExchangeRateAsync(string from, string to, DateTime? date = null);
    Task<decimal> ConvertAsync(decimal amount, string from, string to, DateTime? date = null);
    Task SetExchangeRateAsync(string from, string to, decimal rate);
}

public class CurrencyService : ICurrencyService
{
    public async Task<decimal> ConvertAsync(decimal amount, string from, string to, DateTime? date = null)
    {
        if (from == to) return amount;
        
        var rate = await GetExchangeRateAsync(from, to, date);
        return Math.Round(amount * rate, 2);
    }
    
    public async Task<decimal> GetExchangeRateAsync(string from, string to, DateTime? date = null)
    {
        date ??= DateTime.Today;
        
        // Get most recent rate on or before the date
        var rate = await _db.ExchangeRates
            .Where(r => r.TenantId == _tenant.Id)
            .Where(r => r.FromCurrency == from && r.ToCurrency == to)
            .Where(r => r.EffectiveDate <= date)
            .OrderByDescending(r => r.EffectiveDate)
            .FirstOrDefaultAsync();
            
        return rate?.Rate ?? 1.0m;
    }
}
```

### Reporting Impact

- **Supplier Payment Report**: Show payments in both supplier currency and local equivalent
- **Profit Margin**: Calculate using local currency amounts
- **Exchange Gain/Loss**: Compare rate at booking vs payment

### Multi-Currency Files

| Action | File |
|--------|------|
| Create | `src/Modules/Settings/Entities/Currency.cs` |
| Create | `src/Modules/Settings/Entities/ExchangeRate.cs` |
| Create | `src/Services/CurrencyService.cs` |
| Create | `src/Services/ICurrencyService.cs` |
| Create | `src/Modules/Settings/Views/Settings/_Currencies.cshtml` |
| Modify | `src/Modules/Bookings/Entities/BookingItem.cs` (add currency fields) |
| Modify | `src/Modules/SupplierPayments/Entities/SupplierPayment.cs` (add currency) |
| Modify | `src/Modules/Bookings/Views/BookingItem/_Form.cshtml` (currency UI) |
| Create | `src/Data/Migrations/XXXXXX_AddMultiCurrencySupport.cs` |
| Create | `tests/CurrencyServiceTests.cs` |

---

*Phase 11 ensures legal compliance, accurate financial documentation, and international booking support.*
