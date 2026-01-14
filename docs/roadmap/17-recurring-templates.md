# Phase 17 — Recurring Quotes & Templates

> **Status:** 🔲 Planned  
> **Priority:** Medium  
> **Modules:** `src/Modules/Quotes/`, `src/Modules/Templates/`

## Overview

Add the ability to save quotes as reusable templates and create recurring quotes for repeat bookings. Agencies often quote similar packages (e.g., "Cape Town City Break 3-Night") and need to quickly generate quotes without re-entering items each time.

## Why This Matters

- **Time savings**: Agencies quote similar packages repeatedly
- **Consistency**: Templates ensure standard pricing and inclusions
- **Seasonal updates**: Update template once, all new quotes use current rates
- **Recurring clients**: Corporate clients book the same trips monthly/quarterly

---

## Scope

### 17A — Quote Templates

**Goal:** Save any quote as a reusable template with placeholder pricing.

#### Data Model

```csharp
// src/Modules/Templates/Entities/QuoteTemplate.cs
public class QuoteTemplate
{
    public int Id { get; set; }
    public string TenantId { get; set; }
    
    public string Name { get; set; }              // "Cape Town City Break 3N"
    public string Description { get; set; }       // Internal notes
    public string Category { get; set; }          // "City Breaks", "Safari", "Beach"
    
    // Template defaults
    public int? DefaultClientId { get; set; }     // Optional default client
    public int DefaultNights { get; set; }
    public int DefaultAdults { get; set; } = 2;
    public int DefaultChildren { get; set; } = 0;
    
    // Items
    public List<QuoteTemplateItem> Items { get; set; } = new();
    
    // Metadata
    public bool IsActive { get; set; } = true;
    public int UsageCount { get; set; }           // Track popularity
    public DateTime CreatedAt { get; set; }
    public DateTime? LastUsedAt { get; set; }
    public string CreatedById { get; set; }
}

// src/Modules/Templates/Entities/QuoteTemplateItem.cs
public class QuoteTemplateItem
{
    public int Id { get; set; }
    public int QuoteTemplateId { get; set; }
    public QuoteTemplate QuoteTemplate { get; set; }
    
    public string Description { get; set; }
    public int? SupplierId { get; set; }
    public int? InventoryItemId { get; set; }     // Link to rate card item
    
    // Pricing strategy
    public TemplatePricingType PricingType { get; set; }
    public decimal? FixedUnitCost { get; set; }   // Use this exact cost
    public decimal? FixedUnitPrice { get; set; }  // Use this exact price
    public decimal? MarkupPercentage { get; set; } // Or calculate from rate card + markup
    
    public int Quantity { get; set; } = 1;
    public bool IsPerNight { get; set; }          // Multiply by nights
    public bool IsPerPerson { get; set; }         // Multiply by pax
    
    public int SortOrder { get; set; }
}

public enum TemplatePricingType
{
    FixedPrice,       // Use fixed amounts
    FromRateCard,     // Pull current rate card pricing
    ManualEntry       // Leave blank for manual entry
}
```

#### Template Management UI

```
┌─────────────────────────────────────────────────────────────┐
│ Quote Templates                              [+ New Template]│
├─────────────────────────────────────────────────────────────┤
│ Filter: [All Categories ▼]  Search: [________________]      │
│                                                              │
│ ┌─────────────────────────────────────────────────────────┐ │
│ │ 🏙️ Cape Town City Break 3N                              │ │
│ │ Category: City Breaks │ 5 items │ Used 23 times         │ │
│ │ Last used: 12 Jan 2026                                  │ │
│ │                               [Use] [Edit] [Duplicate]  │ │
│ └─────────────────────────────────────────────────────────┘ │
│ ┌─────────────────────────────────────────────────────────┐ │
│ │ 🦁 Kruger Safari 4N                                     │ │
│ │ Category: Safari │ 8 items │ Used 15 times              │ │
│ │ Last used: 10 Jan 2026                                  │ │
│ │                               [Use] [Edit] [Duplicate]  │ │
│ └─────────────────────────────────────────────────────────┘ │
│ ┌─────────────────────────────────────────────────────────┐ │
│ │ 🏖️ Mauritius Beach 7N                                   │ │
│ │ Category: Beach │ 6 items │ Used 8 times                │ │
│ │ Last used: 5 Jan 2026                                   │ │
│ │                               [Use] [Edit] [Duplicate]  │ │
│ └─────────────────────────────────────────────────────────┘ │
└─────────────────────────────────────────────────────────────┘
```

#### Create Quote from Template

```
┌─────────────────────────────────────────────────────────────┐
│ New Quote from Template: Cape Town City Break 3N            │
├─────────────────────────────────────────────────────────────┤
│ Client: [Select Client ▼]                                   │
│                                                              │
│ Trip Details                                                 │
│ ┌─────────────────────────────────────────────────────────┐ │
│ │ Start Date: [15/02/2026]  Nights: [3]                   │ │
│ │ Adults: [2]  Children: [0]                              │ │
│ └─────────────────────────────────────────────────────────┘ │
│                                                              │
│ Items (from template)                                        │
│ ┌─────────────────────────────────────────────────────────┐ │
│ │ ☑ Hotel - Waterfront Lodge (3 nights × 2 pax)          │ │
│ │   Cost: R 2,400/night → R 7,200  Price: R 8,640        │ │
│ │                                                         │ │
│ │ ☑ Airport Transfers (return)                           │ │
│ │   Cost: R 800  Price: R 960                            │ │
│ │                                                         │ │
│ │ ☑ Table Mountain Cable Car (2 pax)                     │ │
│ │   Cost: R 380/pax → R 760  Price: R 912                │ │
│ │                                                         │ │
│ │ ☐ Wine Tour (optional - add?)                          │ │
│ │   Cost: R 1,200/pax  Price: R 1,440                    │ │
│ └─────────────────────────────────────────────────────────┘ │
│                                                              │
│ Total: R 10,512                    [Create Quote]           │
└─────────────────────────────────────────────────────────────┘
```

#### Service Layer

```csharp
// src/Modules/Templates/Services/QuoteTemplateService.cs
public interface IQuoteTemplateService
{
    Task<List<QuoteTemplate>> GetTemplatesAsync(string category = null);
    Task<QuoteTemplate> GetByIdAsync(int id);
    Task<QuoteTemplate> CreateAsync(CreateTemplateRequest request);
    Task<QuoteTemplate> CreateFromQuoteAsync(int quoteId, string name);
    Task UpdateAsync(int id, UpdateTemplateRequest request);
    Task DeleteAsync(int id);
    Task<Quote> CreateQuoteFromTemplateAsync(int templateId, CreateFromTemplateRequest request);
}

public class QuoteTemplateService : IQuoteTemplateService
{
    public async Task<Quote> CreateQuoteFromTemplateAsync(int templateId, CreateFromTemplateRequest request)
    {
        var template = await _db.QuoteTemplates
            .Include(t => t.Items)
            .FirstOrDefaultAsync(t => t.Id == templateId);
        
        var quote = new Quote
        {
            ClientId = request.ClientId,
            StartDate = request.StartDate,
            EndDate = request.StartDate.AddDays(request.Nights),
            Adults = request.Adults,
            Children = request.Children,
            Status = QuoteStatus.Draft
        };
        
        foreach (var templateItem in template.Items.Where(i => request.IncludedItemIds.Contains(i.Id)))
        {
            var quoteItem = new QuoteItem
            {
                Description = templateItem.Description,
                SupplierId = templateItem.SupplierId
            };
            
            // Calculate quantity
            var qty = templateItem.Quantity;
            if (templateItem.IsPerNight) qty *= request.Nights;
            if (templateItem.IsPerPerson) qty *= (request.Adults + request.Children);
            quoteItem.Quantity = qty;
            
            // Calculate pricing
            switch (templateItem.PricingType)
            {
                case TemplatePricingType.FixedPrice:
                    quoteItem.UnitCost = templateItem.FixedUnitCost ?? 0;
                    quoteItem.UnitPrice = templateItem.FixedUnitPrice ?? 0;
                    break;
                    
                case TemplatePricingType.FromRateCard:
                    var rate = await _rateCardService.GetCurrentRateAsync(
                        templateItem.InventoryItemId.Value, request.StartDate);
                    quoteItem.UnitCost = rate.Cost;
                    quoteItem.UnitPrice = _pricingService.ApplyMarkup(rate.Cost, templateItem.MarkupPercentage ?? 20);
                    break;
                    
                case TemplatePricingType.ManualEntry:
                    // Leave at 0 for manual entry
                    break;
            }
            
            quote.Items.Add(quoteItem);
        }
        
        // Update template usage stats
        template.UsageCount++;
        template.LastUsedAt = DateTime.UtcNow;
        
        _db.Quotes.Add(quote);
        await _db.SaveChangesAsync();
        
        return quote;
    }
    
    public async Task<QuoteTemplate> CreateFromQuoteAsync(int quoteId, string name)
    {
        var quote = await _db.Quotes
            .Include(q => q.Items)
            .FirstOrDefaultAsync(q => q.Id == quoteId);
        
        var template = new QuoteTemplate
        {
            Name = name,
            DefaultNights = (quote.EndDate - quote.StartDate).Days,
            DefaultAdults = quote.Adults,
            DefaultChildren = quote.Children
        };
        
        foreach (var item in quote.Items)
        {
            template.Items.Add(new QuoteTemplateItem
            {
                Description = item.Description,
                SupplierId = item.SupplierId,
                FixedUnitCost = item.UnitCost,
                FixedUnitPrice = item.UnitPrice,
                Quantity = item.Quantity,
                PricingType = TemplatePricingType.FixedPrice
            });
        }
        
        _db.QuoteTemplates.Add(template);
        await _db.SaveChangesAsync();
        
        return template;
    }
}
```

---

### 17B — Recurring Quotes

**Goal:** Automatically generate quotes on a schedule for repeat bookings.

#### Data Model

```csharp
// src/Modules/Templates/Entities/RecurringQuote.cs
public class RecurringQuote
{
    public int Id { get; set; }
    public string TenantId { get; set; }
    
    public string Name { get; set; }              // "Monthly Exec Travel - Acme Corp"
    public int ClientId { get; set; }
    public Client Client { get; set; }
    
    public int QuoteTemplateId { get; set; }
    public QuoteTemplate QuoteTemplate { get; set; }
    
    // Schedule
    public RecurrencePattern Pattern { get; set; }
    public int Interval { get; set; } = 1;        // Every N days/weeks/months
    public DayOfWeek? DayOfWeek { get; set; }     // For weekly
    public int? DayOfMonth { get; set; }          // For monthly
    public DateTime NextGenerationDate { get; set; }
    public DateTime? EndDate { get; set; }        // Optional end date
    
    // Trip details offset
    public int TripStartDaysFromGeneration { get; set; } = 7;  // Trip starts N days after quote generated
    public int DefaultNights { get; set; }
    public int DefaultAdults { get; set; }
    public int DefaultChildren { get; set; }
    
    // Status
    public bool IsActive { get; set; } = true;
    public int GeneratedCount { get; set; }
    public DateTime? LastGeneratedAt { get; set; }
    
    public DateTime CreatedAt { get; set; }
}

public enum RecurrencePattern
{
    Daily,
    Weekly,
    Monthly,
    Quarterly,
    Yearly
}
```

#### Recurring Quote UI

```
┌─────────────────────────────────────────────────────────────┐
│ Recurring Quotes                          [+ New Recurring] │
├─────────────────────────────────────────────────────────────┤
│ ┌─────────────────────────────────────────────────────────┐ │
│ │ 🔄 Monthly Exec Travel - Acme Corp                     │ │
│ │ Template: Johannesburg Day Trip │ Client: Acme Corp    │ │
│ │ Schedule: Monthly on 1st │ Next: 1 Feb 2026            │ │
│ │ Generated: 12 quotes │ Status: ✅ Active               │ │
│ │                             [Generate Now] [Edit] [⏸️]  │ │
│ └─────────────────────────────────────────────────────────┘ │
│ ┌─────────────────────────────────────────────────────────┐ │
│ │ 🔄 Quarterly Board Meeting - Global Inc                │ │
│ │ Template: Cape Town 2N │ Client: Global Inc            │ │
│ │ Schedule: Quarterly │ Next: 1 Apr 2026                 │ │
│ │ Generated: 4 quotes │ Status: ✅ Active                │ │
│ │                             [Generate Now] [Edit] [⏸️]  │ │
│ └─────────────────────────────────────────────────────────┘ │
└─────────────────────────────────────────────────────────────┘
```

#### Background Job

```csharp
// src/Services/RecurringQuoteJob.cs
public class RecurringQuoteJob : IHostedService
{
    private Timer _timer;
    
    public Task StartAsync(CancellationToken ct)
    {
        // Run daily at 6 AM
        _timer = new Timer(ProcessRecurringQuotes, null, GetDelayUntil6AM(), TimeSpan.FromDays(1));
        return Task.CompletedTask;
    }
    
    private async void ProcessRecurringQuotes(object state)
    {
        using var scope = _serviceProvider.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var templateService = scope.ServiceProvider.GetRequiredService<IQuoteTemplateService>();
        
        var dueRecurring = await db.RecurringQuotes
            .Include(r => r.QuoteTemplate)
            .Where(r => r.IsActive)
            .Where(r => r.NextGenerationDate <= DateTime.Today)
            .Where(r => r.EndDate == null || r.EndDate > DateTime.Today)
            .ToListAsync();
        
        foreach (var recurring in dueRecurring)
        {
            try
            {
                // Generate quote
                var request = new CreateFromTemplateRequest
                {
                    ClientId = recurring.ClientId,
                    StartDate = DateTime.Today.AddDays(recurring.TripStartDaysFromGeneration),
                    Nights = recurring.DefaultNights,
                    Adults = recurring.DefaultAdults,
                    Children = recurring.DefaultChildren,
                    IncludedItemIds = recurring.QuoteTemplate.Items.Select(i => i.Id).ToList()
                };
                
                var quote = await templateService.CreateQuoteFromTemplateAsync(
                    recurring.QuoteTemplateId, request);
                
                // Update recurring record
                recurring.GeneratedCount++;
                recurring.LastGeneratedAt = DateTime.UtcNow;
                recurring.NextGenerationDate = CalculateNextDate(recurring);
                
                // Optionally notify user
                await _notificationService.NotifyAsync(
                    $"Recurring quote generated: {quote.QuoteNumber} for {recurring.Client.Name}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to generate recurring quote {Id}", recurring.Id);
            }
        }
        
        await db.SaveChangesAsync();
    }
    
    private DateTime CalculateNextDate(RecurringQuote recurring)
    {
        return recurring.Pattern switch
        {
            RecurrencePattern.Daily => recurring.NextGenerationDate.AddDays(recurring.Interval),
            RecurrencePattern.Weekly => recurring.NextGenerationDate.AddDays(7 * recurring.Interval),
            RecurrencePattern.Monthly => recurring.NextGenerationDate.AddMonths(recurring.Interval),
            RecurrencePattern.Quarterly => recurring.NextGenerationDate.AddMonths(3 * recurring.Interval),
            RecurrencePattern.Yearly => recurring.NextGenerationDate.AddYears(recurring.Interval),
            _ => recurring.NextGenerationDate.AddMonths(1)
        };
    }
}
```

---

### 17C — Save Quote as Template (Quick Action)

**Goal:** One-click action to save any existing quote as a template.

```html
<!-- On Quote detail page -->
<div class="dropdown">
    <button class="btn btn-outline-secondary dropdown-toggle" data-bs-toggle="dropdown">
        Actions
    </button>
    <ul class="dropdown-menu">
        <li><a class="dropdown-item" href="#" 
               hx-get="/quotes/@Model.Id/save-as-template"
               hx-target="#modal-container">
            📋 Save as Template
        </a></li>
    </ul>
</div>
```

```html
<!-- Modal: Save as Template -->
<div class="modal-content">
    <div class="modal-header">
        <h5>Save Quote as Template</h5>
    </div>
    <form hx-post="/templates/from-quote/@Model.QuoteId" hx-swap="none">
        <div class="modal-body">
            <div class="mb-3">
                <label>Template Name</label>
                <input type="text" name="Name" class="form-control" 
                       value="@Model.SuggestedName" required />
            </div>
            <div class="mb-3">
                <label>Category</label>
                <select name="Category" class="form-select">
                    <option value="">Select category...</option>
                    <option value="City Breaks">City Breaks</option>
                    <option value="Safari">Safari</option>
                    <option value="Beach">Beach</option>
                    <option value="Business">Business Travel</option>
                    <option value="Other">Other</option>
                </select>
            </div>
            <div class="mb-3">
                <label>Description (optional)</label>
                <textarea name="Description" class="form-control" rows="2"></textarea>
            </div>
        </div>
        <div class="modal-footer">
            <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">Cancel</button>
            <button type="submit" class="btn btn-primary">Save Template</button>
        </div>
    </form>
</div>
```

---

## Acceptance Criteria

- [ ] Create, edit, delete quote templates
- [ ] Template categories and search/filter
- [ ] Create quote from template with date/pax customization
- [ ] Per-night and per-person quantity multipliers work correctly
- [ ] Rate card integration pulls current pricing
- [ ] Save existing quote as template (one-click)
- [ ] Recurring quote schedules (daily, weekly, monthly, quarterly, yearly)
- [ ] Background job generates quotes on schedule
- [ ] Pause/resume recurring quotes
- [ ] Template usage tracking (count, last used)
- [ ] Notification when recurring quote generated

---

## Files to Create/Modify

| Action | File |
|--------|------|
| Create | `src/Modules/Templates/` (new module) |
| Create | `src/Modules/Templates/Entities/QuoteTemplate.cs` |
| Create | `src/Modules/Templates/Entities/QuoteTemplateItem.cs` |
| Create | `src/Modules/Templates/Entities/RecurringQuote.cs` |
| Create | `src/Modules/Templates/Services/QuoteTemplateService.cs` |
| Create | `src/Modules/Templates/Services/IQuoteTemplateService.cs` |
| Create | `src/Modules/Templates/Controllers/TemplatesController.cs` |
| Create | `src/Modules/Templates/Views/Templates/Index.cshtml` |
| Create | `src/Modules/Templates/Views/Templates/_Form.cshtml` |
| Create | `src/Modules/Templates/Views/Templates/_CreateFromTemplate.cshtml` |
| Create | `src/Modules/Templates/Views/Templates/_RecurringForm.cshtml` |
| Create | `src/Services/RecurringQuoteJob.cs` |
| Create | `src/Data/Migrations/XXXXXX_AddQuoteTemplates.cs` |
| Create | `tests/QuoteTemplateServiceTests.cs` |
| Modify | `src/Modules/Quotes/Views/Quotes/Details.cshtml` (add Save as Template action) |
| Modify | `src/Data/AppDbContext.cs` (add DbSets) |

---

*Phase 17 enables rapid quote creation and automated recurring bookings for repeat clients.*
