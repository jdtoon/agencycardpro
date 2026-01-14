# Phase 10 — Reporting Module

> **Status:** 🔲 Planned  
> **Priority:** High  
> **Module:** `src/Modules/Reporting/`

## Overview

Add a dedicated reporting module to provide business intelligence on revenue, outstanding receivables/payables, booking trends, and supplier performance. Reports should be viewable in-app and exportable to CSV/PDF.

## Why This Matters

- **Financial visibility**: Owners need to see revenue by period, outstanding amounts, and cash flow
- **Supplier management**: Track which suppliers have the most bookings and outstanding payments
- **Client insights**: Identify top clients, aging receivables, and payment patterns
- **Forecasting**: Use booking data to predict busy periods and revenue

---

## Scope

### 10A — Revenue Reports

**Goal:** Show revenue by period with filtering by client, supplier, and booking status.

#### Data Model

No new entities required. Reports aggregate existing data from:
- `Booking` (total amounts, dates)
- `BookingPayment` (received amounts)
- `Invoice` (invoiced amounts, paid status)
- `Client` (for grouping)

#### Service Layer

```
src/Modules/Reporting/
├── Services/
│   └── ReportingService.cs
├── Models/
│   ├── RevenueReportRequest.cs
│   ├── RevenueReportResult.cs
│   ├── ReceivablesReportResult.cs
│   ├── PayablesReportResult.cs
│   └── BookingTrendsResult.cs
├── Controllers/
│   └── ReportingController.cs
└── Views/
    └── Reporting/
        ├── Index.cshtml
        ├── _RevenueReport.cshtml
        ├── _ReceivablesReport.cshtml
        ├── _PayablesReport.cshtml
        └── _BookingTrends.cshtml
```

**ReportingService methods:**

```csharp
public interface IReportingService
{
    // Revenue
    Task<RevenueReportResult> GetRevenueReportAsync(RevenueReportRequest request);
    
    // Receivables (what clients owe us)
    Task<ReceivablesReportResult> GetReceivablesReportAsync(DateRange? period);
    
    // Payables (what we owe suppliers)
    Task<PayablesReportResult> GetPayablesReportAsync(DateRange? period);
    
    // Trends
    Task<BookingTrendsResult> GetBookingTrendsAsync(int months = 12);
}
```

**RevenueReportRequest:**

```csharp
public class RevenueReportRequest
{
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public int? ClientId { get; set; }
    public int? SupplierId { get; set; }
    public BookingStatus? Status { get; set; }
    public GroupBy GroupBy { get; set; } = GroupBy.Month;
}

public enum GroupBy { Day, Week, Month, Quarter, Year }
```

**RevenueReportResult:**

```csharp
public class RevenueReportResult
{
    public decimal TotalBookingValue { get; set; }
    public decimal TotalReceived { get; set; }
    public decimal TotalOutstanding { get; set; }
    public decimal TotalProfit { get; set; } // Booking value - supplier cost
    public int BookingCount { get; set; }
    public List<RevenueByPeriod> ByPeriod { get; set; }
    public List<RevenueByClient> TopClients { get; set; }
    public List<RevenueBySupplier> TopSuppliers { get; set; }
}
```

#### UI Pattern

The reporting page uses tab navigation (existing pattern from Settings):

```html
<!-- Reporting/Index.cshtml -->
<div class="page-header">
    <h1>📊 Reports</h1>
</div>

<div class="tabs" role="tablist">
    <button class="tab active" hx-get="/Reporting/Revenue" hx-target="#report-content">
        💰 Revenue
    </button>
    <button class="tab" hx-get="/Reporting/Receivables" hx-target="#report-content">
        📥 Receivables
    </button>
    <button class="tab" hx-get="/Reporting/Payables" hx-target="#report-content">
        📤 Payables
    </button>
    <button class="tab" hx-get="/Reporting/Trends" hx-target="#report-content">
        📈 Trends
    </button>
</div>

<div id="report-content">
    <!-- Loaded via HTMX -->
</div>
```

Each report partial includes:
1. **Filter bar**: Date range picker, client/supplier dropdowns
2. **Summary cards**: Key metrics at a glance
3. **Data table**: Detailed breakdown with sorting
4. **Export button**: CSV download

#### Controller Actions

```csharp
[Route("[controller]")]
public class ReportingController : Controller
{
    [HttpGet]
    public IActionResult Index() => View();
    
    [HttpGet("Revenue")]
    public async Task<IActionResult> Revenue([FromQuery] RevenueReportRequest request)
    {
        var result = await _reportingService.GetRevenueReportAsync(request);
        return this.SwapView("_RevenueReport", result);
    }
    
    [HttpGet("Revenue/Export")]
    public async Task<IActionResult> ExportRevenue([FromQuery] RevenueReportRequest request)
    {
        var result = await _reportingService.GetRevenueReportAsync(request);
        var csv = _exportService.ToCsv(result);
        return File(csv, "text/csv", $"revenue-report-{DateTime.Now:yyyy-MM-dd}.csv");
    }
    
    // Similar for Receivables, Payables, Trends...
}
```

---

### 10B — Receivables Report (Aging)

**Goal:** Show outstanding client balances with aging buckets (Current, 30, 60, 90+ days).

This extends the existing `ClientStatementService.GetAgingAsync()` to provide a cross-client view.

**ReceivablesReportResult:**

```csharp
public class ReceivablesReportResult
{
    public decimal TotalOutstanding { get; set; }
    public decimal Current { get; set; }      // 0-30 days
    public decimal Days30 { get; set; }       // 31-60 days
    public decimal Days60 { get; set; }       // 61-90 days
    public decimal Days90Plus { get; set; }   // 90+ days
    public List<ClientReceivable> ByClient { get; set; }
}

public class ClientReceivable
{
    public int ClientId { get; set; }
    public string ClientName { get; set; }
    public decimal Outstanding { get; set; }
    public decimal Current { get; set; }
    public decimal Days30 { get; set; }
    public decimal Days60 { get; set; }
    public decimal Days90Plus { get; set; }
    public DateTime? OldestInvoiceDate { get; set; }
}
```

**UI:** Table with color-coded aging columns (green → yellow → orange → red).

---

### 10C — Payables Report (Supplier)

**Goal:** Show what the agency owes suppliers, grouped by supplier.

**PayablesReportResult:**

```csharp
public class PayablesReportResult
{
    public decimal TotalPayable { get; set; }
    public decimal TotalPaid { get; set; }
    public decimal TotalOutstanding { get; set; }
    public List<SupplierPayable> BySupplier { get; set; }
}

public class SupplierPayable
{
    public int SupplierId { get; set; }
    public string SupplierName { get; set; }
    public string SupplierType { get; set; } // Hotel, Transfer, etc.
    public decimal TotalCost { get; set; }
    public decimal Paid { get; set; }
    public decimal Outstanding { get; set; }
    public int BookingCount { get; set; }
}
```

---

### 10D — Booking Trends

**Goal:** Show booking volume and revenue trends over time.

**BookingTrendsResult:**

```csharp
public class BookingTrendsResult
{
    public List<TrendPoint> BookingsByMonth { get; set; }
    public List<TrendPoint> RevenueByMonth { get; set; }
    public decimal AverageBookingValue { get; set; }
    public string TopMonth { get; set; }
    public string TopClient { get; set; }
}

public class TrendPoint
{
    public string Period { get; set; } // "2026-01", "2026-02", etc.
    public int Count { get; set; }
    public decimal Amount { get; set; }
}
```

**UI:** Simple bar/line chart using CSS (no JS charting library needed). Can use CSS custom properties for bar heights:

```html
<div class="trend-chart">
    @foreach (var point in Model.BookingsByMonth)
    {
        <div class="trend-bar" style="--height: @(point.Count * 10)px">
            <span class="trend-value">@point.Count</span>
            <span class="trend-label">@point.Period</span>
        </div>
    }
</div>
```

---

## Navigation Integration

Add "Reports" to the main navigation in `_Layout.cshtml`:

```html
<li class="nav-item">
    <a asp-controller="Reporting" asp-action="Index" class="nav-link">
        <span class="nav-icon">📊</span>
        <span class="nav-text">Reports</span>
    </a>
</li>
```

---

## Permissions

Add new permission flag:

```csharp
// In Permission.cs
ViewReports = 1 << 12,  // Can view all reports
```

Controller requires permission:

```csharp
[RequirePermission(Permission.ViewReports)]
public class ReportingController : Controller
```

---

## Acceptance Criteria

- [ ] Revenue report shows totals by period with client/supplier breakdown
- [ ] Receivables report shows aging buckets per client
- [ ] Payables report shows outstanding amounts per supplier
- [ ] Trends report shows booking volume over last 12 months
- [ ] All reports exportable to CSV
- [ ] Date range filters work correctly
- [ ] Reports respect user permissions
- [ ] Reports use `AsNoTracking()` for performance

---

## Test Coverage

Add `ReportingServiceTests.cs`:

```csharp
public class ReportingServiceTests
{
    [Fact] public async Task GetRevenueReport_WithDateRange_FiltersCorrectly() { }
    [Fact] public async Task GetRevenueReport_GroupsByMonth_AggregatesCorrectly() { }
    [Fact] public async Task GetReceivablesReport_CalculatesAgingBuckets() { }
    [Fact] public async Task GetPayablesReport_SumsSupplierOutstanding() { }
    [Fact] public async Task GetBookingTrends_ReturnsLast12Months() { }
}
```

---

## Files to Create/Modify

| Action | File |
|--------|------|
| Create | `src/Modules/Reporting/Services/ReportingService.cs` |
| Create | `src/Modules/Reporting/Services/IReportingService.cs` |
| Create | `src/Modules/Reporting/Models/*.cs` |
| Create | `src/Modules/Reporting/Controllers/ReportingController.cs` |
| Create | `src/Modules/Reporting/Views/Reporting/Index.cshtml` |
| Create | `src/Modules/Reporting/Views/Reporting/_RevenueReport.cshtml` |
| Create | `src/Modules/Reporting/Views/Reporting/_ReceivablesReport.cshtml` |
| Create | `src/Modules/Reporting/Views/Reporting/_PayablesReport.cshtml` |
| Create | `src/Modules/Reporting/Views/Reporting/_BookingTrends.cshtml` |
| Modify | `src/Views/Shared/_Layout.cshtml` (add nav item) |
| Modify | `src/Modules/Auth/Permission.cs` (add ViewReports) |
| Create | `tests/ReportingServiceTests.cs` |

---

*Phase 10 provides the financial visibility agencies need to make informed decisions.*
