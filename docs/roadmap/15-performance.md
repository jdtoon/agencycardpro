# Phase 15 — Performance Optimizations

> **Status:** 🔲 Planned  
> **Priority:** Medium  
> **Scope:** Cross-cutting (multiple modules)

## Overview

Optimize database queries, caching, and UI responsiveness across the application. Focus on read-heavy operations like dashboard, lists, and reports. These are low-risk, high-impact improvements.

## Why This Matters

- **User experience**: Faster page loads improve perceived quality
- **Scalability**: Efficient queries support more concurrent users
- **Cost**: Reduced server load lowers hosting costs
- **Professionalism**: Snappy UI signals a well-built product

---

## Scope

### 15A — Query Optimization (AsNoTracking)

**Goal:** Add `AsNoTracking()` to all read-only queries to reduce EF Core overhead.

#### Problem

EF Core tracks all entities returned by queries for change detection. For read-only operations (lists, reports, displays), this tracking is unnecessary overhead.

#### Solution

Audit all queries and add `AsNoTracking()` where entities are not modified:

```csharp
// BEFORE: Tracked query (unnecessary for display)
public async Task<List<Quote>> GetAllAsync()
{
    return await _db.Quotes
        .Include(q => q.Client)
        .Include(q => q.Items)
        .OrderByDescending(q => q.CreatedAt)
        .ToListAsync();
}

// AFTER: Untracked query (faster)
public async Task<List<Quote>> GetAllAsync()
{
    return await _db.Quotes
        .AsNoTracking()
        .Include(q => q.Client)
        .Include(q => q.Items)
        .OrderByDescending(q => q.CreatedAt)
        .ToListAsync();
}
```

#### Files to Update

| Service | Method | Change |
|---------|--------|--------|
| `QuoteService` | `GetAllAsync`, `GetByIdAsync` (display), `SearchAsync` | Add `AsNoTracking()` |
| `BookingService` | `GetAllAsync`, `GetByIdAsync` (display), `GetForClientAsync` | Add `AsNoTracking()` |
| `ClientService` | `GetAllAsync`, `GetByIdAsync`, `SearchAsync` | Add `AsNoTracking()` |
| `InvoicingService` | `GetAllAsync`, `GetByIdAsync` | Add `AsNoTracking()` |
| `RateCardService` | `GetAllAsync`, `GetByIdAsync` | Add `AsNoTracking()` |
| `CalendarService` | `GetBookingsForRangeAsync` | Add `AsNoTracking()` |
| `DashboardService` | All methods | Add `AsNoTracking()` |
| `ReportingService` | All methods | Add `AsNoTracking()` |

#### Pattern for Dual Use

When a method is used for both display and editing:

```csharp
// Create separate methods
public async Task<Quote> GetForDisplayAsync(int id)
{
    return await _db.Quotes
        .AsNoTracking()
        .Include(q => q.Client)
        .Include(q => q.Items)
        .FirstOrDefaultAsync(q => q.Id == id);
}

public async Task<Quote> GetForEditAsync(int id)
{
    return await _db.Quotes
        .Include(q => q.Client)
        .Include(q => q.Items)
        .FirstOrDefaultAsync(q => q.Id == id);
}
```

---

### 15B — Dashboard Query Consolidation

**Goal:** Reduce multiple database calls in DashboardService to single/fewer queries.

#### Problem

Current DashboardService makes 7+ separate queries:

```csharp
// Current implementation (N queries)
var totalQuotes = await _db.Quotes.CountAsync();
var totalBookings = await _db.Bookings.CountAsync();
var totalClients = await _db.Clients.CountAsync();
var recentQuotes = await _db.Quotes.OrderByDescending(...).Take(5).ToListAsync();
var recentBookings = await _db.Bookings.OrderByDescending(...).Take(5).ToListAsync();
var upcomingDepartures = await _db.Bookings.Where(...).ToListAsync();
var pendingConfirmations = await _db.Bookings.Where(...).ToListAsync();
```

#### Solution

Use projection and single query where possible:

```csharp
// Optimized: Combine counts in single query
public async Task<DashboardStats> GetStatsAsync()
{
    return await _db.Database
        .SqlQueryRaw<DashboardStats>(@"
            SELECT 
                (SELECT COUNT(*) FROM Quotes WHERE TenantId = @tenantId) as TotalQuotes,
                (SELECT COUNT(*) FROM Bookings WHERE TenantId = @tenantId) as TotalBookings,
                (SELECT COUNT(*) FROM Clients WHERE TenantId = @tenantId) as TotalClients,
                (SELECT COUNT(*) FROM Bookings WHERE Status = 'Confirmed' AND StartDate >= @today AND TenantId = @tenantId) as UpcomingDepartures,
                (SELECT COUNT(*) FROM Bookings WHERE SupplierStatus = 'Pending' AND TenantId = @tenantId) as PendingConfirmations,
                (SELECT SUM(TotalAmount) FROM Bookings WHERE Status = 'Confirmed' AND TenantId = @tenantId) as TotalRevenue
            ", new SqliteParameter("@tenantId", _tenantId), 
               new SqliteParameter("@today", DateTime.Today))
        .FirstOrDefaultAsync();
}

// Or use EF Core projection
public async Task<DashboardStats> GetStatsAsync()
{
    var stats = await _db.Bookings
        .AsNoTracking()
        .GroupBy(b => 1)
        .Select(g => new DashboardStats
        {
            TotalBookings = g.Count(),
            ConfirmedBookings = g.Count(b => b.Status == BookingStatus.Confirmed),
            TotalRevenue = g.Sum(b => b.TotalAmount),
            UpcomingDepartures = g.Count(b => b.StartDate >= DateTime.Today && b.StartDate <= DateTime.Today.AddDays(7)),
            PendingConfirmations = g.Count(b => b.SupplierStatus == SupplierStatus.Pending)
        })
        .FirstOrDefaultAsync();
    
    return stats ?? new DashboardStats();
}
```

---

### 15C — Caching Layer

**Goal:** Cache frequently-accessed, rarely-changed data.

#### Candidates for Caching

| Data | TTL | Invalidation |
|------|-----|--------------|
| Currency rates | 1 hour | Time-based only |
| Tax rates | 1 hour | On update |
| Branding settings | 1 hour | On update |
| Dashboard stats | 5 minutes | Time-based |
| User permissions | 10 minutes | On role change |

#### Implementation

```csharp
// src/Services/CacheService.cs
public interface ICacheService
{
    Task<T> GetOrSetAsync<T>(string key, Func<Task<T>> factory, TimeSpan? expiry = null);
    void Remove(string key);
    void RemoveByPrefix(string prefix);
}

public class CacheService : ICacheService
{
    private readonly IMemoryCache _cache;
    private readonly ILogger<CacheService> _logger;
    
    public async Task<T> GetOrSetAsync<T>(string key, Func<Task<T>> factory, TimeSpan? expiry = null)
    {
        if (_cache.TryGetValue(key, out T cached))
        {
            return cached;
        }
        
        var value = await factory();
        
        var options = new MemoryCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = expiry ?? TimeSpan.FromMinutes(10)
        };
        
        _cache.Set(key, value, options);
        return value;
    }
    
    public void Remove(string key)
    {
        _cache.Remove(key);
    }
}
```

#### Usage in Services

```csharp
// CurrencyService with caching
public class CurrencyService : ICurrencyService
{
    private readonly ICacheService _cache;
    
    public async Task<Dictionary<string, decimal>> GetRatesAsync(string baseCurrency)
    {
        var cacheKey = $"currency_rates_{baseCurrency}";
        
        return await _cache.GetOrSetAsync(cacheKey, async () =>
        {
            // Fetch from Frankfurter API
            var response = await _httpClient.GetAsync($"https://api.frankfurter.app/latest?from={baseCurrency}");
            var data = await response.Content.ReadFromJsonAsync<FrankfurterResponse>();
            return data.Rates;
        }, TimeSpan.FromHours(1));
    }
}

// DashboardService with caching
public class DashboardService : IDashboardService
{
    public async Task<DashboardStats> GetStatsAsync()
    {
        var cacheKey = $"dashboard_stats_{_tenantId}";
        
        return await _cache.GetOrSetAsync(cacheKey, async () =>
        {
            return await ComputeStatsAsync();
        }, TimeSpan.FromMinutes(5));
    }
}
```

---

### 15D — Pagination Optimization

**Goal:** Ensure all lists use keyset pagination for large datasets.

#### Current Pattern (Offset-based)

```csharp
// Slow for large offsets
var quotes = await _db.Quotes
    .Skip((page - 1) * pageSize)
    .Take(pageSize)
    .ToListAsync();
```

#### Optimized Pattern (Keyset)

```csharp
// Fast regardless of page number
public async Task<List<Quote>> GetPagedAsync(int? afterId, int pageSize = 20)
{
    var query = _db.Quotes.AsNoTracking().OrderByDescending(q => q.Id);
    
    if (afterId.HasValue)
    {
        query = query.Where(q => q.Id < afterId.Value);
    }
    
    return await query.Take(pageSize).ToListAsync();
}
```

#### Infinite Scroll Integration

```html
<!-- List with infinite scroll -->
<div id="quotes-list" 
     hx-get="/Quotes?afterId=@Model.LastId"
     hx-trigger="revealed"
     hx-swap="beforeend">
    @foreach (var quote in Model.Quotes)
    {
        <partial name="_QuoteRow" model="quote" />
    }
</div>
```

---

### 15E — N+1 Query Fixes

**Goal:** Identify and fix N+1 query patterns.

#### Common N+1 Patterns

```csharp
// BAD: N+1 when accessing navigation property in loop
var bookings = await _db.Bookings.ToListAsync();
foreach (var booking in bookings)
{
    var clientName = booking.Client.Name; // Triggers query per booking!
}

// GOOD: Eager load related data
var bookings = await _db.Bookings
    .Include(b => b.Client)
    .ToListAsync();
```

#### Use Projection for Complex Views

```csharp
// Instead of loading full entities
public async Task<List<BookingListItemDto>> GetBookingListAsync()
{
    return await _db.Bookings
        .AsNoTracking()
        .Select(b => new BookingListItemDto
        {
            Id = b.Id,
            Reference = b.Reference,
            ClientName = b.Client.Name,
            TotalAmount = b.TotalAmount,
            StartDate = b.StartDate,
            Status = b.Status,
            ItemCount = b.Items.Count
        })
        .OrderByDescending(b => b.StartDate)
        .ToListAsync();
}
```

---

### 15F — UI Loading States

**Goal:** Add loading indicators to improve perceived performance.

#### HTMX Loading Pattern

```html
<!-- Button with loading state -->
<button hx-post="/Quotes/Send/@Model.Id"
        hx-indicator="#send-loading"
        hx-disabled-elt="this">
    <span id="send-loading" class="htmx-indicator">⏳</span>
    📧 Send Quote
</button>

<!-- Table row with loading -->
<tr hx-get="/Bookings/@Model.Id/Details"
    hx-target="#booking-detail"
    hx-indicator=".table-loading">
    <!-- row content -->
</tr>

<!-- Page-level loading bar -->
<div class="loading-bar htmx-indicator" id="page-loading"></div>
```

#### CSS

```css
/* Loading indicator */
.htmx-indicator {
    display: none;
}

.htmx-request .htmx-indicator {
    display: inline-block;
}

.htmx-request.htmx-indicator {
    display: inline-block;
}

/* Loading bar at top of page */
.loading-bar {
    position: fixed;
    top: 0;
    left: 0;
    height: 3px;
    background: var(--color-primary);
    width: 0;
    transition: width 0.3s ease;
    z-index: 9999;
}

.loading-bar.htmx-request {
    width: 70%;
    animation: loading-progress 1s ease-in-out infinite;
}

@keyframes loading-progress {
    0% { width: 0; }
    50% { width: 70%; }
    100% { width: 90%; }
}
```

---

### 15G — Database Indexes

**Goal:** Add missing indexes for common query patterns.

#### Index Audit

```csharp
// In migration
public partial class AddPerformanceIndexes : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        // Quotes
        migrationBuilder.CreateIndex(
            name: "IX_Quotes_TenantId_CreatedAt",
            table: "Quotes",
            columns: new[] { "TenantId", "CreatedAt" });
        
        migrationBuilder.CreateIndex(
            name: "IX_Quotes_TenantId_ClientId",
            table: "Quotes",
            columns: new[] { "TenantId", "ClientId" });
        
        // Bookings
        migrationBuilder.CreateIndex(
            name: "IX_Bookings_TenantId_StartDate",
            table: "Bookings",
            columns: new[] { "TenantId", "StartDate" });
        
        migrationBuilder.CreateIndex(
            name: "IX_Bookings_TenantId_Status",
            table: "Bookings",
            columns: new[] { "TenantId", "Status" });
        
        migrationBuilder.CreateIndex(
            name: "IX_Bookings_TenantId_SupplierStatus",
            table: "Bookings",
            columns: new[] { "TenantId", "SupplierStatus" });
        
        // Invoices
        migrationBuilder.CreateIndex(
            name: "IX_Invoices_TenantId_Status_DueDate",
            table: "Invoices",
            columns: new[] { "TenantId", "Status", "DueDate" });
        
        // Payments
        migrationBuilder.CreateIndex(
            name: "IX_BookingPayments_BookingId_PaymentDate",
            table: "BookingPayments",
            columns: new[] { "BookingId", "PaymentDate" });
    }
}
```

---

## Measurement

### Before/After Metrics

Track these metrics before and after optimizations:

| Metric | Baseline | Target |
|--------|----------|--------|
| Dashboard load time | TBD | < 500ms |
| Quote list (100 items) | TBD | < 200ms |
| Booking search | TBD | < 300ms |
| Report generation | TBD | < 1s |

### Logging Slow Queries

```csharp
// In Program.cs (Development only)
if (builder.Environment.IsDevelopment())
{
    builder.Services.AddDbContext<AppDbContext>(options =>
    {
        options.UseSqlite(connectionString)
               .EnableSensitiveDataLogging()
               .LogTo(Console.WriteLine, new[] { DbLoggerCategory.Database.Command.Name }, LogLevel.Information);
    });
}
```

---

## Acceptance Criteria

- [ ] All read-only queries use `AsNoTracking()`
- [ ] Dashboard stats load in single query
- [ ] Currency rates cached for 1 hour
- [ ] Dashboard stats cached for 5 minutes
- [ ] Large lists use keyset pagination
- [ ] N+1 patterns eliminated in list views
- [ ] Loading indicators on all async operations
- [ ] Appropriate database indexes added
- [ ] No query takes > 1 second under normal load

---

## Test Coverage

Performance tests:

```csharp
public class PerformanceTests
{
    [Fact]
    public async Task DashboardStats_LoadsInSingleQuery()
    {
        // Assert only 1 DB command logged
    }
    
    [Fact]
    public async Task QuoteList_NoN1Queries()
    {
        // Assert query count = 1 for list + includes
    }
    
    [Fact]
    public async Task CurrencyRates_ReturnsCachedValue()
    {
        // Call twice, assert API called once
    }
}
```

---

## Files to Create/Modify

| Action | File |
|--------|------|
| Create | `src/Services/CacheService.cs` |
| Create | `src/Services/ICacheService.cs` |
| Modify | `src/Modules/Quotes/Services/QuoteService.cs` |
| Modify | `src/Modules/Bookings/Services/BookingService.cs` |
| Modify | `src/Modules/Clients/Services/ClientService.cs` |
| Modify | `src/Modules/Dashboard/Services/DashboardService.cs` |
| Modify | `src/Services/CurrencyService.cs` |
| Modify | `src/Views/Shared/_Layout.cshtml` (loading bar) |
| Modify | `src/wwwroot/css/site.css` (loading styles) |
| Create | `src/Data/Migrations/XXXXXX_AddPerformanceIndexes.cs` |
| Create | `tests/PerformanceTests.cs` |

---

*Phase 15 ensures the application remains fast as data grows.*
