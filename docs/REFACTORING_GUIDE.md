# AgencyCardPro — Swap.Htmx Refactoring Guide

> **Goal:** Assess current implementation and decide whether to adopt the distributed handler pattern fully.

---

## Current State Assessment

### What We Have

The project uses a **hybrid approach** that's partially aligned with Swap.Htmx best practices:

| Pattern | Status | Where Used |
|---------|--------|------------|
| `[SwapEventSource]` events | ✅ All modules | Well-defined event constants |
| `ISwapEventConfiguration` | ✅ All modules | Toast notifications, cascading |
| `RefreshPartialAsync()` | ✅ Clients module only | Best pattern example |
| `[SwapHandler]` handlers | ❌ Not used | Missing opportunity |
| View-side `hx-trigger` | ⚠️ Heavy use | Works but extra HTTP requests |
| Controller `.AlsoUpdate()` | ⚠️ Some modules | Tightly coupled |

### The Two Approaches

**Current: View-Driven Event Triggers**
```html
<!-- View listens to events and self-refreshes -->
<div hx-get="/Settings/RoomTypes"
     hx-trigger="load, @SettingsEvents.Roomtype.Created from:body">
</div>
```
- ✅ Simple to understand
- ✅ Views are self-contained
- ❌ Multiple HTTP requests per event
- ❌ Views must know all relevant events

**Recommended: Distributed Handlers (OOB Swaps)**
```csharp
// Server batches all updates into ONE response
[SwapHandler]
public class RoomTypeListHandler : ISwapEventHandler<RoomTypeCreatedEvent>
{
    public async Task HandleAsync(SwapResponseBuilder response, RoomTypeCreatedEvent evt)
    {
        var items = await _service.GetAllAsync();
        response.WithOobSwap(SettingsElements.RoomTypeList, "_RoomTypeList", items);
    }
}
```
- ✅ One HTTP response updates multiple partials
- ✅ Controllers don't know what UI updates
- ✅ Adding new UI = add handler (no other changes)
- ❌ More files to manage

---

## Recommendation

### Don't Refactor Everything — Be Strategic

The current implementation **works**. A full refactor would be disruptive with minimal user-facing benefit. Instead:

1. **Fix the tight coupling** in RateCardController (high priority)
2. **Keep view-driven triggers** for simple CRUD lists (they work fine)
3. **Use handlers** for complex multi-component updates
4. **Follow the Clients module pattern** for new modules

---

## High Priority: RateCardController Decoupling

The `Activate()`, `Archive()`, and `SetDraft()` methods are tightly coupled:

```csharp
// ❌ CURRENT: Controller knows exactly which partials to update
public async Task<IActionResult> Activate(int id, bool forceOverlap = false)
{
    var result = await _rateCardService.ActivateAsync(id, forceOverlap);
    var rateCard = await _rateCardService.GetByIdAsync(id);
    
    return SwapResponse()
        .AlsoUpdate(RateCardElements.HeaderActions, RateCardViews.Partials.HeaderActions, rateCard)
        .AlsoUpdate(RateCardElements.StatusBadge, RateCardViews.Partials.StatusBadge, rateCard)
        .WithTrigger(RateCardEvents.Ratecard.Activated)
        .Build();
}
```

### Option A: Use `RefreshPartialAsync` in EventConfig (Recommended)

Update `RateCardEventConfig.cs`:

```csharp
public class RateCardEventConfig : ISwapEventConfiguration
{
    public void Configure(SwapEventBusOptions events)
    {
        // Existing toast configs...
        
        // Add: When rate card is activated, refresh header and status
        events.When(RateCardEvents.Ratecard.Activated)
            .RefreshPartialAsync(RateCardElements.HeaderActions, RateCardViews.Partials.HeaderActions,
                async ctx =>
                {
                    var rateCardId = ctx.GetEventData<int>("rateCardId");
                    var service = ctx.RequestServices.GetRequiredService<IRateCardService>();
                    return await service.GetByIdAsync(rateCardId);
                })
            .RefreshPartialAsync(RateCardElements.StatusBadge, RateCardViews.Partials.StatusBadge,
                async ctx =>
                {
                    var rateCardId = ctx.GetEventData<int>("rateCardId");
                    var service = ctx.RequestServices.GetRequiredService<IRateCardService>();
                    return await service.GetByIdAsync(rateCardId);
                });
        
        // Same for Archive and SetDraft events
        events.When(RateCardEvents.Ratecard.Updated)
            .RefreshPartialAsync(RateCardElements.HeaderActions, RateCardViews.Partials.HeaderActions,
                async ctx => /* same pattern */)
            .RefreshPartialAsync(RateCardElements.StatusBadge, RateCardViews.Partials.StatusBadge,
                async ctx => /* same pattern */);
    }
}
```

Then simplify controller:

```csharp
// ✅ REFACTORED: Controller just fires event
public async Task<IActionResult> Activate(int id, bool forceOverlap = false)
{
    var result = await _rateCardService.ActivateAsync(id, forceOverlap);
    
    if (!result.IsSuccess)
        return SwapResponse().WithErrorToast(result.Message ?? "Activation failed").Build();
    
    var response = SwapResponse()
        .WithTrigger(RateCardEvents.Ratecard.Activated, new { rateCardId = id });
    
    if (result.IsWarning && !string.IsNullOrEmpty(result.Message))
        response.WithWarningToast($"⚠️ {result.Message}");
    
    return response.Build();
    // EventConfig handles the partial updates!
}
```

### Option B: Create Handler Classes

Create `Modules/RateCards/Events/RateCardHandlers.cs`:

```csharp
using Swap.Htmx;
using Swap.Htmx.Attributes;
using Swap.Htmx.Events;

namespace AgencyCardPro.Modules.RateCards.Events;

[SwapHandler]
public class RateCardStatusHandler : ISwapEventHandler<RateCardActivatedEvent>
{
    private readonly IRateCardService _service;
    
    public RateCardStatusHandler(IRateCardService service)
    {
        _service = service;
    }
    
    public async Task HandleAsync(SwapResponseBuilder response, RateCardActivatedEvent evt)
    {
        var rateCard = await _service.GetByIdAsync(evt.RateCardId);
        
        response.WithOobSwap(RateCardElements.HeaderActions, 
            RateCardViews.Partials.HeaderActions, rateCard);
        response.WithOobSwap(RateCardElements.StatusBadge, 
            RateCardViews.Partials.StatusBadge, rateCard);
    }
}

// Event class
public record RateCardActivatedEvent(int RateCardId);
```

**Note:** This requires defining event classes, not just string constants.

---

## Medium Priority: Consistent EventConfig Pattern

The **Clients module** shows the best pattern. Other modules should follow:

### Current (Settings Module) - Toast Only
```csharp
public void Configure(SwapEventBusOptions events)
{
    events.When(SettingsEvents.Roomtype.Created).SuccessToast("Room type created");
    events.When(SettingsEvents.Roomtype.Updated).SuccessToast("Room type updated");
    // Views handle refresh via hx-trigger
}
```

### Better (Clients Pattern) - RefreshPartialAsync
```csharp
public void Configure(SwapEventBusOptions events)
{
    events.When(SettingsEvents.Roomtype.Created)
        .RefreshPartialAsync(SettingsElements.RoomTypeList, SettingsViews.Partials.RoomTypeList,
            async ctx =>
            {
                var service = ctx.RequestServices.GetRequiredService<ISettingsService>();
                return await service.GetRoomTypesAsync();
            })
        .SuccessToast("Room type created");
    
    // Then remove hx-trigger from view - server handles it!
}
```

---

## Low Priority: View-Driven Triggers

For simple CRUD lists, the current `hx-trigger` pattern is **acceptable**:

```html
<div id="@SettingsElements.RoomTypeList"
     hx-get="/Settings/RoomTypes"
     hx-trigger="load, @SettingsEvents.Roomtype.Created from:body, 
                 @SettingsEvents.Roomtype.Updated from:body,
                 @SettingsEvents.Roomtype.Deleted from:body"
     hx-swap="innerHTML">
</div>
```

This makes an extra HTTP request but:
- It's simple and works
- Views are self-documenting (you see what they react to)
- No performance issue for internal tools

**Leave these alone** unless you need the performance of OOB swaps.

---

## When to Use Each Pattern

| Scenario | Pattern | Why |
|----------|---------|-----|
| Simple CRUD list refresh | View `hx-trigger` | Simple, self-contained |
| Multiple partials from one event | `RefreshPartialAsync` in EventConfig | Batched response |
| Complex logic determining updates | `[SwapHandler]` handler | Full control |
| Cross-module updates | `[SwapHandler]` handler | Decoupled |
| Toast notifications | EventConfig `.SuccessToast()` | Built-in support |

---

## New Module Checklist

For **new modules**, follow this structure:

```
Modules/NewFeature/
├── Events/
│   ├── NewFeatureEvents.cs          # [SwapEventSource] constants
│   ├── NewFeatureEventConfig.cs     # ISwapEventConfiguration with RefreshPartialAsync
│   └── NewFeatureHandlers.cs        # [SwapHandler] classes (if needed for complex cases)
├── Controllers/
│   └── NewFeatureController.cs      # Fire events only, no .AlsoUpdate()
├── Views/
│   ├── Index.cshtml                 # No hx-trigger if EventConfig handles refresh
│   ├── _List.cshtml
│   ├── ViewSources.cs
│   └── ElementSources.cs
└── ...
```

### Controller Pattern (New Modules)

```csharp
// ✅ GOOD: Controller fires event, doesn't know about UI
[HttpPost]
public async Task<IActionResult> Create(CreateDto dto)
{
    if (!ModelState.IsValid)
        return SwapResponse().WithValidationErrors(ModelState).Build();
    
    var item = await _service.CreateAsync(dto);
    
    return SwapResponse()
        .WithTrigger(NewFeatureEvents.Item.Created, new { itemId = item.Id })
        .Build();
    // EventConfig or Handler does the rest!
}
```

### EventConfig Pattern (New Modules)

```csharp
public void Configure(SwapEventBusOptions events)
{
    events.When(NewFeatureEvents.Item.Created)
        .RefreshPartialAsync(NewFeatureElements.List, NewFeatureViews.Partials.List,
            async ctx =>
            {
                var service = ctx.RequestServices.GetRequiredService<INewFeatureService>();
                return await service.GetAllAsync();
            })
        .SuccessToast("Item created!");
    
    events.When(NewFeatureEvents.Item.Updated)
        .RefreshPartialAsync(NewFeatureElements.List, NewFeatureViews.Partials.List,
            async ctx =>
            {
                var service = ctx.RequestServices.GetRequiredService<INewFeatureService>();
                return await service.GetAllAsync();
            })
        .SuccessToast("Item updated!");
    
    events.When(NewFeatureEvents.Item.Deleted)
        .RefreshPartialAsync(NewFeatureElements.List, NewFeatureViews.Partials.List,
            async ctx =>
            {
                var service = ctx.RequestServices.GetRequiredService<INewFeatureService>();
                return await service.GetAllAsync();
            })
        .SuccessToast("Item deleted!");
}
```

---

## Migration Checklist

### Phase 1: Fix RateCardController (Do Now)

- [ ] Update `RateCardEventConfig.cs` with `RefreshPartialAsync` for status changes
- [ ] Simplify `Activate()`, `Archive()`, `SetDraft()` to fire events only
- [ ] Remove `.AlsoUpdate()` calls from these methods
- [ ] Test that status badge and header actions update correctly

### Phase 2: Standardize EventConfigs (Next Sprint)

- [ ] Update `InventoryEventConfig.cs` to use `RefreshPartialAsync`
- [ ] Update `SettingsEventConfig.cs` to use `RefreshPartialAsync`
- [ ] Update `QuotesEventConfig.cs` to use `RefreshPartialAsync`
- [ ] Remove redundant `hx-trigger` from views where EventConfig handles refresh

### Phase 3: New Modules (Ongoing)

- [ ] Bookings module follows Clients pattern
- [ ] Calendar module follows Clients pattern
- [ ] Invoicing module follows Clients pattern

---

## Decision: Full Handler Refactor?

**Recommendation: No**

The `[SwapHandler]` pattern with `ISwapEventHandler<T>` is powerful but requires:
- Event classes (not just string constants)
- More boilerplate
- Different mental model

The `RefreshPartialAsync` pattern in EventConfig gives 80% of the benefit with 20% of the effort. Use handlers only for:
- Complex conditional logic
- Cross-module updates
- When you need constructor-injected services

---

## Summary

| Action | Priority | Effort | Impact |
|--------|----------|--------|--------|
| Fix RateCardController coupling | 🔴 High | 1 hour | Cleaner code, easier to extend |
| Standardize EventConfigs | 🟡 Medium | 4 hours | Consistent patterns |
| Add handlers for complex cases | 🟢 Low | As needed | Future flexibility |
| Full handler refactor | ❌ Not recommended | 2+ days | Diminishing returns |

The current implementation is **80% correct**. Focus on the RateCardController fix and standardizing on the Clients module pattern for new work.
