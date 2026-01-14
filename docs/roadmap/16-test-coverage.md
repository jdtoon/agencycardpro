# Phase 16 — Test Coverage

> **Status:** 🔲 Planned  
> **Priority:** High  
> **Scope:** `tests/`

## Overview

Add comprehensive unit tests for services that currently lack coverage. Focus on critical business logic: financial calculations, status workflows, and data integrity rules.

## Why This Matters

- **Confidence**: Tests catch regressions before they reach production
- **Documentation**: Tests document expected behavior
- **Refactoring safety**: Tests enable safe code improvements
- **Financial accuracy**: Payment and invoice calculations must be correct

---

## Current Test Coverage

### ✅ Covered Services

| Service | Test File | Coverage |
|---------|-----------|----------|
| `BookingService` | `BookingServiceTests.cs` | Basic CRUD, conversion |
| `ClientService` | `ClientServiceTests.cs` | CRUD operations |
| `ClientContactService` | `ClientContactServiceTests.cs` | Contact management |
| `PricingService` | `PricingServiceTests.cs` | Markup calculations |
| `QuoteService` | `QuoteServiceTests.cs` | Quote operations |
| `RateCardService` | `RateCardServiceTests.cs` | Rate card CRUD |
| `WhatsAppService` | `WhatsAppServiceTests.cs` | Message formatting |

### ❌ Missing Coverage

| Service | Priority | Key Logic |
|---------|----------|-----------|
| `InvoiceService` | 🔴 High | CRUD, status transitions, PDF generation |
| `SupplierPaymentsService` | 🔴 High | Payment allocation, outstanding calculations |
| `ClientStatementService` | 🔴 High | Statement generation, aging buckets |
| `BookingPaymentsService` | 🔴 High | Payment recording, void logic, refunds |
| `CalendarService` | 🟡 Medium | Date range queries, multi-day handling |
| `DashboardService` | 🟡 Medium | Stats aggregation, alerts |
| `RoomingListService` | 🟡 Medium | Entry management, validation |
| `QuoteVersionService` | 🟡 Medium | Version diff, restore |
| `VoucherService` | 🟡 Medium | Voucher generation, email |

---

## Scope

### 16A — InvoiceService Tests

**Goal:** Test invoice creation, status workflow, and calculations.

```csharp
// tests/InvoiceServiceTests.cs
public class InvoiceServiceTests
{
    private readonly AppDbContext _db;
    private readonly InvoiceService _sut;
    
    public InvoiceServiceTests()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        _db = new AppDbContext(options);
        _sut = new InvoiceService(_db, /* mocks */);
    }
    
    // Creation
    [Fact]
    public async Task CreateFromBooking_GeneratesCorrectLineItems()
    {
        // Arrange
        var booking = CreateTestBooking(items: 3);
        _db.Bookings.Add(booking);
        await _db.SaveChangesAsync();
        
        // Act
        var invoice = await _sut.CreateFromBookingAsync(booking.Id);
        
        // Assert
        Assert.Equal(3, invoice.LineItems.Count);
        Assert.Equal(booking.TotalAmount, invoice.TotalAmount);
    }
    
    [Fact]
    public async Task CreateFromBooking_GeneratesSequentialInvoiceNumber()
    {
        // Arrange
        var booking1 = CreateTestBooking();
        var booking2 = CreateTestBooking();
        _db.Bookings.AddRange(booking1, booking2);
        await _db.SaveChangesAsync();
        
        // Act
        var invoice1 = await _sut.CreateFromBookingAsync(booking1.Id);
        var invoice2 = await _sut.CreateFromBookingAsync(booking2.Id);
        
        // Assert
        Assert.Equal("INV-2026-0001", invoice1.InvoiceNumber);
        Assert.Equal("INV-2026-0002", invoice2.InvoiceNumber);
    }
    
    // Status Workflow
    [Fact]
    public async Task UpdateStatus_Draft_To_Sent_Succeeds()
    {
        // Arrange
        var invoice = CreateTestInvoice(status: InvoiceStatus.Draft);
        _db.Invoices.Add(invoice);
        await _db.SaveChangesAsync();
        
        // Act
        await _sut.UpdateStatusAsync(invoice.Id, InvoiceStatus.Sent);
        
        // Assert
        var updated = await _db.Invoices.FindAsync(invoice.Id);
        Assert.Equal(InvoiceStatus.Sent, updated.Status);
        Assert.NotNull(updated.SentAt);
    }
    
    [Fact]
    public async Task UpdateStatus_Paid_To_Draft_Throws()
    {
        // Arrange
        var invoice = CreateTestInvoice(status: InvoiceStatus.Paid);
        _db.Invoices.Add(invoice);
        await _db.SaveChangesAsync();
        
        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _sut.UpdateStatusAsync(invoice.Id, InvoiceStatus.Draft));
    }
    
    // Calculations
    [Fact]
    public async Task CalculateTotals_SumsLineItemsCorrectly()
    {
        // Arrange
        var invoice = CreateTestInvoice();
        invoice.LineItems = new List<InvoiceLineItem>
        {
            new() { Quantity = 2, UnitPrice = 100m },
            new() { Quantity = 1, UnitPrice = 250m }
        };
        
        // Act
        var totals = _sut.CalculateTotals(invoice);
        
        // Assert
        Assert.Equal(450m, totals.Subtotal);
    }
    
    [Theory]
    [InlineData(1000, 15, 150)]
    [InlineData(500, 0, 0)]
    [InlineData(100, 10, 10)]
    public void CalculateTax_ReturnsCorrectAmount(decimal subtotal, decimal rate, decimal expected)
    {
        var tax = _sut.CalculateTax(subtotal, rate);
        Assert.Equal(expected, tax);
    }
}
```

---

### 16B — SupplierPaymentsService Tests

**Goal:** Test payment allocation and outstanding balance calculations.

```csharp
// tests/SupplierPaymentsServiceTests.cs
public class SupplierPaymentsServiceTests
{
    [Fact]
    public async Task RecordPayment_AllocatesToBookingItems()
    {
        // Arrange
        var booking = CreateTestBooking(supplierCost: 1000m);
        var payment = new SupplierPayment
        {
            BookingId = booking.Id,
            Amount = 500m,
            Reference = "PAY001"
        };
        
        // Act
        await _sut.RecordPaymentAsync(payment);
        
        // Assert
        var outstanding = await _sut.GetOutstandingForBookingAsync(booking.Id);
        Assert.Equal(500m, outstanding);
    }
    
    [Fact]
    public async Task GetOutstandingBySupplier_AggregatesCorrectly()
    {
        // Arrange
        var supplier = CreateTestSupplier();
        var booking1 = CreateTestBooking(supplierId: supplier.Id, cost: 1000m);
        var booking2 = CreateTestBooking(supplierId: supplier.Id, cost: 500m);
        
        await _sut.RecordPaymentAsync(new SupplierPayment 
        { 
            BookingId = booking1.Id, 
            Amount = 300m 
        });
        
        // Act
        var outstanding = await _sut.GetOutstandingForSupplierAsync(supplier.Id);
        
        // Assert
        Assert.Equal(1200m, outstanding); // (1000 - 300) + 500
    }
    
    [Fact]
    public async Task GetPaymentHistory_ReturnsInDateOrder()
    {
        // Arrange
        var booking = CreateTestBooking();
        await _sut.RecordPaymentAsync(new SupplierPayment 
        { 
            BookingId = booking.Id, 
            Amount = 100m,
            PaymentDate = DateTime.Today.AddDays(-5)
        });
        await _sut.RecordPaymentAsync(new SupplierPayment 
        { 
            BookingId = booking.Id, 
            Amount = 200m,
            PaymentDate = DateTime.Today
        });
        
        // Act
        var history = await _sut.GetPaymentHistoryAsync(booking.Id);
        
        // Assert
        Assert.Equal(2, history.Count);
        Assert.True(history[0].PaymentDate > history[1].PaymentDate);
    }
}
```

---

### 16C — ClientStatementService Tests

**Goal:** Test statement generation and aging bucket calculations.

```csharp
// tests/ClientStatementServiceTests.cs
public class ClientStatementServiceTests
{
    [Fact]
    public async Task GetStatement_IncludesAllTransactions()
    {
        // Arrange
        var client = CreateTestClient();
        var booking = CreateTestBooking(clientId: client.Id, total: 1000m);
        var payment = CreateTestPayment(bookingId: booking.Id, amount: 500m);
        
        // Act
        var statement = await _sut.GetStatementAsync(client.Id);
        
        // Assert
        Assert.Equal(2, statement.Transactions.Count); // Invoice + Payment
        Assert.Equal(500m, statement.Balance); // 1000 - 500
    }
    
    [Fact]
    public async Task GetAging_CalculatesBucketsCorrectly()
    {
        // Arrange
        var client = CreateTestClient();
        
        // Current invoice (< 30 days)
        CreateInvoice(client.Id, 100m, daysOld: 10);
        
        // 30 day bucket
        CreateInvoice(client.Id, 200m, daysOld: 40);
        
        // 60 day bucket
        CreateInvoice(client.Id, 300m, daysOld: 70);
        
        // 90+ day bucket
        CreateInvoice(client.Id, 400m, daysOld: 100);
        
        // Act
        var aging = await _sut.GetAgingAsync(client.Id);
        
        // Assert
        Assert.Equal(100m, aging.Current);
        Assert.Equal(200m, aging.Days30);
        Assert.Equal(300m, aging.Days60);
        Assert.Equal(400m, aging.Days90Plus);
        Assert.Equal(1000m, aging.TotalOutstanding);
    }
    
    [Fact]
    public async Task GetStatement_WithDateRange_FiltersCorrectly()
    {
        // Arrange
        var client = CreateTestClient();
        CreateInvoice(client.Id, 100m, date: DateTime.Today.AddMonths(-2));
        CreateInvoice(client.Id, 200m, date: DateTime.Today.AddMonths(-1));
        CreateInvoice(client.Id, 300m, date: DateTime.Today);
        
        // Act
        var statement = await _sut.GetStatementAsync(client.Id, 
            startDate: DateTime.Today.AddMonths(-1),
            endDate: DateTime.Today);
        
        // Assert
        Assert.Equal(2, statement.Transactions.Count);
        Assert.Equal(500m, statement.PeriodTotal);
    }
    
    [Fact]
    public async Task ExportToCsv_FormatsCorrectly()
    {
        // Arrange
        var client = CreateTestClient();
        CreateInvoice(client.Id, 100m);
        
        // Act
        var csv = await _sut.ExportToCsvAsync(client.Id);
        
        // Assert
        Assert.Contains("Date,Description,Debit,Credit,Balance", csv);
        Assert.Contains("100.00", csv);
    }
}
```

---

### 16D — BookingPaymentsService Tests

**Goal:** Test payment recording, voids, and refund logic.

```csharp
// tests/BookingPaymentsServiceTests.cs
public class BookingPaymentsServiceTests
{
    [Fact]
    public async Task RecordPayment_UpdatesBookingBalance()
    {
        // Arrange
        var booking = CreateTestBooking(total: 1000m);
        
        // Act
        await _sut.RecordPaymentAsync(new BookingPayment
        {
            BookingId = booking.Id,
            Type = PaymentType.Deposit,
            Amount = 300m
        });
        
        // Assert
        var updated = await _db.Bookings.FindAsync(booking.Id);
        Assert.Equal(300m, updated.AmountPaid);
        Assert.Equal(700m, updated.BalanceDue);
    }
    
    [Theory]
    [InlineData(PaymentType.Deposit, 100)]
    [InlineData(PaymentType.PartPayment, 200)]
    [InlineData(PaymentType.Balance, 700)]
    public async Task RecordPayment_AcceptsAllPaymentTypes(PaymentType type, decimal amount)
    {
        // Arrange
        var booking = CreateTestBooking(total: 1000m);
        
        // Act
        var payment = await _sut.RecordPaymentAsync(new BookingPayment
        {
            BookingId = booking.Id,
            Type = type,
            Amount = amount
        });
        
        // Assert
        Assert.NotEqual(0, payment.Id);
        Assert.Equal(type, payment.Type);
    }
    
    [Fact]
    public async Task VoidPayment_SetsVoidedFlag_And_ReversesAmount()
    {
        // Arrange
        var booking = CreateTestBooking(total: 1000m);
        var payment = await _sut.RecordPaymentAsync(new BookingPayment
        {
            BookingId = booking.Id,
            Amount = 500m
        });
        
        // Act
        await _sut.VoidPaymentAsync(payment.Id, "Client requested refund");
        
        // Assert
        var voided = await _db.BookingPayments.FindAsync(payment.Id);
        Assert.True(voided.IsVoided);
        Assert.NotNull(voided.VoidedAt);
        Assert.Equal("Client requested refund", voided.VoidReason);
        
        var updatedBooking = await _db.Bookings.FindAsync(booking.Id);
        Assert.Equal(0m, updatedBooking.AmountPaid); // Reversed
    }
    
    [Fact]
    public async Task VoidPayment_AlreadyVoided_Throws()
    {
        // Arrange
        var payment = CreateTestPayment(isVoided: true);
        
        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _sut.VoidPaymentAsync(payment.Id, "Duplicate void"));
    }
    
    [Fact]
    public async Task GetPaymentSummary_CalculatesCorrectly()
    {
        // Arrange
        var booking = CreateTestBooking(total: 1000m);
        await _sut.RecordPaymentAsync(new BookingPayment { BookingId = booking.Id, Amount = 300m });
        await _sut.RecordPaymentAsync(new BookingPayment { BookingId = booking.Id, Amount = 200m });
        
        // Act
        var summary = await _sut.GetPaymentSummaryAsync(booking.Id);
        
        // Assert
        Assert.Equal(1000m, summary.TotalAmount);
        Assert.Equal(500m, summary.AmountPaid);
        Assert.Equal(500m, summary.BalanceDue);
        Assert.Equal(2, summary.PaymentCount);
    }
}
```

---

### 16E — CalendarService Tests

**Goal:** Test date range queries and booking retrieval for calendar.

```csharp
// tests/CalendarServiceTests.cs
public class CalendarServiceTests
{
    [Fact]
    public async Task GetBookingsForRange_ReturnsOverlappingBookings()
    {
        // Arrange
        var rangeStart = new DateTime(2026, 1, 15);
        var rangeEnd = new DateTime(2026, 1, 31);
        
        // Booking entirely within range
        CreateBooking(start: new DateTime(2026, 1, 20), end: new DateTime(2026, 1, 25));
        
        // Booking overlapping start
        CreateBooking(start: new DateTime(2026, 1, 10), end: new DateTime(2026, 1, 18));
        
        // Booking overlapping end
        CreateBooking(start: new DateTime(2026, 1, 28), end: new DateTime(2026, 2, 5));
        
        // Booking outside range (should not appear)
        CreateBooking(start: new DateTime(2026, 2, 10), end: new DateTime(2026, 2, 15));
        
        // Act
        var result = await _sut.GetBookingsForRangeAsync(rangeStart, rangeEnd);
        
        // Assert
        Assert.Equal(3, result.Count);
    }
    
    [Fact]
    public async Task GetBookingsForRange_FiltersByStatus()
    {
        // Arrange
        CreateBooking(status: BookingStatus.Confirmed);
        CreateBooking(status: BookingStatus.Confirmed);
        CreateBooking(status: BookingStatus.Cancelled);
        
        // Act
        var confirmed = await _sut.GetBookingsForRangeAsync(
            DateTime.Today, 
            DateTime.Today.AddMonths(1),
            status: BookingStatus.Confirmed);
        
        // Assert
        Assert.Equal(2, confirmed.Count);
    }
    
    [Fact]
    public async Task GetBookingsForRange_IncludesMultiDayBookings()
    {
        // Arrange: 5-day booking
        CreateBooking(
            start: new DateTime(2026, 1, 10), 
            end: new DateTime(2026, 1, 15));
        
        // Act: Query just day 3
        var result = await _sut.GetBookingsForRangeAsync(
            new DateTime(2026, 1, 12),
            new DateTime(2026, 1, 12));
        
        // Assert
        Assert.Single(result);
    }
}
```

---

### 16F — DashboardService Tests

**Goal:** Test stats aggregation and alert generation.

```csharp
// tests/DashboardServiceTests.cs
public class DashboardServiceTests
{
    [Fact]
    public async Task GetStats_CalculatesCorrectTotals()
    {
        // Arrange
        CreateQuote();
        CreateQuote();
        CreateBooking(status: BookingStatus.Confirmed, total: 1000m);
        CreateBooking(status: BookingStatus.Confirmed, total: 500m);
        CreateClient();
        
        // Act
        var stats = await _sut.GetStatsAsync();
        
        // Assert
        Assert.Equal(2, stats.TotalQuotes);
        Assert.Equal(2, stats.TotalBookings);
        Assert.Equal(1, stats.TotalClients);
        Assert.Equal(1500m, stats.TotalRevenue);
    }
    
    [Fact]
    public async Task GetUpcomingDepartures_ReturnsNext7Days()
    {
        // Arrange
        CreateBooking(startDate: DateTime.Today.AddDays(3));
        CreateBooking(startDate: DateTime.Today.AddDays(5));
        CreateBooking(startDate: DateTime.Today.AddDays(10)); // Outside range
        
        // Act
        var departures = await _sut.GetUpcomingDeparturesAsync();
        
        // Assert
        Assert.Equal(2, departures.Count);
    }
    
    [Fact]
    public async Task GetPendingConfirmations_ReturnsUnconfirmedBookings()
    {
        // Arrange
        CreateBooking(supplierStatus: SupplierStatus.Pending);
        CreateBooking(supplierStatus: SupplierStatus.Confirmed);
        CreateBooking(supplierStatus: SupplierStatus.Pending);
        
        // Act
        var pending = await _sut.GetPendingConfirmationsAsync();
        
        // Assert
        Assert.Equal(2, pending.Count);
    }
    
    [Fact]
    public async Task GetAlerts_IncludesOverdueInvoices()
    {
        // Arrange
        CreateInvoice(dueDate: DateTime.Today.AddDays(-10), status: InvoiceStatus.Sent);
        
        // Act
        var alerts = await _sut.GetAlertsAsync();
        
        // Assert
        Assert.Contains(alerts, a => a.Type == AlertType.OverdueInvoice);
    }
}
```

---

## Test Infrastructure

### Base Test Class

```csharp
// tests/TestBase.cs
public abstract class TestBase : IDisposable
{
    protected readonly AppDbContext Db;
    
    protected TestBase()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        Db = new AppDbContext(options);
        Db.Database.EnsureCreated();
    }
    
    protected Client CreateTestClient(string name = "Test Client")
    {
        var client = new Client { Name = name, TenantId = "test" };
        Db.Clients.Add(client);
        Db.SaveChanges();
        return client;
    }
    
    protected Booking CreateTestBooking(
        int? clientId = null,
        decimal total = 1000m,
        BookingStatus status = BookingStatus.Confirmed,
        DateTime? startDate = null)
    {
        var booking = new Booking
        {
            ClientId = clientId ?? CreateTestClient().Id,
            TotalAmount = total,
            Status = status,
            StartDate = startDate ?? DateTime.Today.AddDays(7),
            TenantId = "test"
        };
        Db.Bookings.Add(booking);
        Db.SaveChanges();
        return booking;
    }
    
    // ... more helper methods
    
    public void Dispose()
    {
        Db.Dispose();
    }
}
```

---

## Acceptance Criteria

- [ ] InvoiceService: 10+ tests covering CRUD, status, calculations
- [ ] SupplierPaymentsService: 8+ tests covering allocation, outstanding
- [ ] ClientStatementService: 8+ tests covering statements, aging
- [ ] BookingPaymentsService: 10+ tests covering payments, voids, refunds
- [ ] CalendarService: 5+ tests covering date ranges, filters
- [ ] DashboardService: 5+ tests covering stats, alerts
- [ ] All tests pass in CI
- [ ] No flaky tests (consistent pass/fail)

---

## Files to Create

| File | Tests |
|------|-------|
| `tests/InvoiceServiceTests.cs` | ~12 tests |
| `tests/SupplierPaymentsServiceTests.cs` | ~8 tests |
| `tests/ClientStatementServiceTests.cs` | ~8 tests |
| `tests/BookingPaymentsServiceTests.cs` | ~10 tests |
| `tests/CalendarServiceTests.cs` | ~6 tests |
| `tests/DashboardServiceTests.cs` | ~6 tests |
| `tests/TestBase.cs` | Helper infrastructure |

---

*Phase 16 ensures critical business logic is verified and protected.*
