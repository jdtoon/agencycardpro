# Swap.Htmx UI Architecture Guide

## ClinicDiary's Event-Driven, Partial-Only UI Philosophy

**Document Version:** 1.0  
**Last Updated:** November 26, 2025  
**Library:** [Swap.Htmx](https://github.com/jdtoon/swap)

---

## Table of Contents

1. [Core Philosophy](#core-philosophy)
2. [Fundamental Principles](#fundamental-principles)
3. [Architecture Patterns](#architecture-patterns)
4. [Event-Driven Updates](#event-driven-updates)
5. [Distributed Handlers](#distributed-handlers)
6. [Out-of-Band Swaps](#out-of-band-swaps)
7. [Real-Time Features](#real-time-features)
8. [Constants & Type Safety](#constants--type-safety)
9. [State Management](#state-management)
10. [Best Practices](#best-practices)
11. [Anti-Patterns to Avoid](#anti-patterns-to-avoid)
12. [Examples](#examples)
13. [Appendix: Multi-Component Coordination Patterns](#appendix-multi-component-coordination-patterns)

---

## Core Philosophy

> **We build decoupled, event-driven UIs using Swap.Htmx. Partials only. Never full page reloads (unless absolutely necessary). State lives in HTML and on the server.**

ClinicDiary embraces the hypermedia-driven approach where:

- **HTML is the API** — The server returns HTML fragments, not JSON
- **Events drive updates** — Business actions emit events, handlers decide what updates
- **Partials are king** — Every UI update is a targeted partial swap
- **State is declarative** — State lives in HTML attributes and server sessions, not JavaScript
- **Server is the source of truth** — No client-side state management complexity

---

## Fundamental Principles

### 1. Partials Only, Never Full Pages

Every HTMX request returns a partial view. Full page reloads are **only** acceptable for:
- Initial page load (browser navigation)
- Hard errors requiring a clean slate
- Authentication redirects

```csharp
// ✅ Good - Returns partial for HTMX, full page for browser
public IActionResult Index()
{
    return SwapView(_appointments);
}

// ✅ Good - Always returns partial
[HttpPost]
public IActionResult CreateAppointment(AppointmentInput input)
{
    var appointment = _service.Create(input);
    return SwapResponse()
        .WithView("_AppointmentCard", appointment)
        .Build();
}

// ❌ Bad - Forces full page reload
[HttpPost]
public IActionResult CreateAppointment(AppointmentInput input)
{
    _service.Create(input);
    return Redirect("/appointments"); // Never do this for HTMX requests!
}
```

### 2. Event-Driven, Not Action-Driven

Controllers don't decide what to update. They emit events, and handlers decide.

```csharp
// ❌ Bad - Controller knows too much about UI
public IActionResult CompleteAppointment(int id)
{
    _service.Complete(id);
    return SwapResponse()
        .WithView("_AppointmentCard", appointment)
        .AlsoUpdate("daily-stats", "_DailyStats", GetStats())
        .AlsoUpdate("calendar-slot", "_CalendarSlot", GetSlot())
        .AlsoUpdate("waiting-room", "_WaitingRoom", GetQueue())
        .Build();
}

// ✅ Good - Controller emits event, handlers decide updates
public IActionResult CompleteAppointment(int id)
{
    var appointment = _service.Complete(id);
    return this.SwapEvent(new AppointmentCompletedEvent { Appointment = appointment })
               .Build();
}
```

### 3. Decoupled UI Updates via Handlers

Each UI concern has its own handler. Handlers are single-responsibility.

```csharp
[SwapHandler]
public class CalendarHandler : ISwapEventHandler<AppointmentCompletedEvent>
{
    public Task HandleAsync(AppointmentCompletedEvent @event, SwapResponseBuilder builder, CancellationToken ct)
    {
        builder.AlsoUpdate(CalendarElements.Slot(@event.Appointment.SlotId), 
                           CalendarViews.Slot, 
                           @event.Appointment);
        return Task.CompletedTask;
    }
}

[SwapHandler]
public class StatsHandler : ISwapEventHandler<AppointmentCompletedEvent>
{
    private readonly IStatsService _stats;
    
    public Task HandleAsync(AppointmentCompletedEvent @event, SwapResponseBuilder builder, CancellationToken ct)
    {
        builder.AlsoUpdate(DashboardElements.DailyStats, 
                           DashboardViews.DailyStats, 
                           _stats.GetTodayStats());
        return Task.CompletedTask;
    }
}
```

### 4. State in HTML, Not JavaScript

Use HTML attributes and server sessions. Never build client-side state stores.

```html
<!-- ✅ Good - State in HTML attributes -->
<div id="appointment-123" 
     data-status="pending" 
     data-patient-id="456"
     hx-post="/appointments/123/complete"
     hx-target="this"
     hx-swap="outerHTML">
    <!-- Content -->
</div>

<!-- ❌ Bad - Relying on JavaScript state -->
<script>
    const appointmentState = { id: 123, status: 'pending' }; // Never do this
</script>
```

---

## Architecture Patterns

### Controller Pattern: SwapController

All controllers inherit from `SwapController` for automatic HTMX detection.

```csharp
public class AppointmentsController : SwapController
{
    [HttpGet]
    public IActionResult Index()
    {
        // Automatically returns partial for HTMX, full page for browser
        return SwapView(_service.GetTodayAppointments());
    }

    [HttpPost]
    public IActionResult Create(AppointmentInput input)
    {
        var appointment = _service.Create(input);
        
        // Emit event - handlers decide what to update
        return this.SwapEvent(new AppointmentCreatedEvent { Appointment = appointment })
                   .Build();
    }
}
```

### Alternative: Standard Controllers with Extension Methods

If you can't inherit from `SwapController`:

```csharp
public class AppointmentsController : Controller
{
    [HttpGet]
    public IActionResult Index()
    {
        return this.SwapView(_service.GetTodayAppointments());
    }

    [HttpPost]
    public IActionResult Create(AppointmentInput input)
    {
        var appointment = _service.Create(input);
        return this.SwapEvent(new AppointmentCreatedEvent { Appointment = appointment })
                   .Build();
    }
}
```

### Response Types

| Method | Use Case |
|--------|----------|
| `SwapView(model)` | Simple partial render |
| `SwapResponse().WithView().Build()` | Multi-part response with OOB swaps |
| `SwapEvent(event).Build()` | Event-driven (handlers decide updates) |

---

## Event-Driven Updates

### Defining Events

Create strongly-typed event classes for each business action:

```csharp
// Events/AppointmentEvents.cs
public class AppointmentCreatedEvent
{
    public Appointment Appointment { get; set; }
}

public class AppointmentCompletedEvent
{
    public Appointment Appointment { get; set; }
    public decimal? PaymentAmount { get; set; }
}

public class AppointmentCancelledEvent
{
    public int AppointmentId { get; set; }
    public string Reason { get; set; }
}

public class PatientCheckedInEvent
{
    public Patient Patient { get; set; }
    public int AppointmentId { get; set; }
}
```

### Triggering Events

```csharp
public IActionResult CheckIn(int appointmentId)
{
    var (patient, appointment) = _service.CheckIn(appointmentId);
    
    return this.SwapEvent(new PatientCheckedInEvent 
    { 
        Patient = patient, 
        AppointmentId = appointmentId 
    }).Build();
}
```

---

## Distributed Handlers

### The Recommended Pattern

Distributed handlers are the **recommended** approach. Each handler is responsible for one UI concern.

```csharp
// Handlers/Appointments/AppointmentListHandler.cs
[SwapHandler]
public class AppointmentListHandler : ISwapEventHandler<AppointmentCreatedEvent>
{
    public Task HandleAsync(AppointmentCreatedEvent @event, SwapResponseBuilder builder, CancellationToken ct)
    {
        // This handler ONLY updates the appointment list
        builder.AlsoUpdate(
            AppointmentElements.List, 
            AppointmentViews.Card, 
            @event.Appointment, 
            SwapMode.BeforeEnd);
        return Task.CompletedTask;
    }
}

// Handlers/Dashboard/DashboardStatsHandler.cs
[SwapHandler]
public class DashboardStatsHandler : 
    ISwapEventHandler<AppointmentCreatedEvent>,
    ISwapEventHandler<AppointmentCompletedEvent>,
    ISwapEventHandler<AppointmentCancelledEvent>
{
    private readonly IStatsService _stats;
    
    public DashboardStatsHandler(IStatsService stats) => _stats = stats;

    public Task HandleAsync(AppointmentCreatedEvent @event, SwapResponseBuilder builder, CancellationToken ct)
    {
        RefreshStats(builder);
        return Task.CompletedTask;
    }

    public Task HandleAsync(AppointmentCompletedEvent @event, SwapResponseBuilder builder, CancellationToken ct)
    {
        RefreshStats(builder);
        return Task.CompletedTask;
    }

    public Task HandleAsync(AppointmentCancelledEvent @event, SwapResponseBuilder builder, CancellationToken ct)
    {
        RefreshStats(builder);
        return Task.CompletedTask;
    }

    private void RefreshStats(SwapResponseBuilder builder)
    {
        builder.AlsoUpdate(DashboardElements.Stats, DashboardViews.Stats, _stats.GetTodayStats());
    }
}

// Handlers/WaitingRoom/WaitingRoomHandler.cs
[SwapHandler]
public class WaitingRoomHandler : ISwapEventHandler<PatientCheckedInEvent>
{
    private readonly IWaitingRoomService _waitingRoom;

    public Task HandleAsync(PatientCheckedInEvent @event, SwapResponseBuilder builder, CancellationToken ct)
    {
        var queue = _waitingRoom.GetCurrentQueue();
        builder.AlsoUpdate(WaitingRoomElements.Queue, WaitingRoomViews.Queue, queue);
        return Task.CompletedTask;
    }
}

// Handlers/Notifications/ToastHandler.cs
[SwapHandler]
public class AppointmentToastHandler : 
    ISwapEventHandler<AppointmentCreatedEvent>,
    ISwapEventHandler<AppointmentCompletedEvent>
{
    public Task HandleAsync(AppointmentCreatedEvent @event, SwapResponseBuilder builder, CancellationToken ct)
    {
        builder.WithSuccessToast($"Appointment booked for {FormatTime(@event.Appointment.StartTime)}");
        return Task.CompletedTask;
    }

    public Task HandleAsync(AppointmentCompletedEvent @event, SwapResponseBuilder builder, CancellationToken ct)
    {
        builder.WithSuccessToast("Appointment completed!");
        return Task.CompletedTask;
    }
}
```

### Handler Registration

Handlers are automatically discovered when you call `AddSwapHtmx()`:

```csharp
// Program.cs
builder.Services.AddSwapHtmx(); // Scans for [SwapHandler] attributes
```

---

## Out-of-Band Swaps

### Understanding OOB

Out-of-band swaps update multiple elements from a single request. HTMX looks for elements with `hx-swap-oob="true"` and swaps them by ID.

### Swap Modes

| Mode | Use Case |
|------|----------|
| `OuterHTML` | Replace entire element (default) |
| `InnerHTML` | Replace content only, keep wrapper |
| `BeforeEnd` | Append to list |
| `AfterBegin` | Prepend to list |
| `Delete` | Remove element |

### Example: Adding to a List

```csharp
// Append new appointment to list
builder.AlsoUpdate(
    AppointmentElements.List, 
    AppointmentViews.Card, 
    appointment, 
    SwapMode.BeforeEnd);
```

### Example: Removing an Item

```csharp
// Delete the appointment card
builder.AlsoUpdate(
    AppointmentElements.Card(appointmentId), 
    null, 
    null, 
    SwapMode.Delete);
```

---

## Real-Time Features

### Server-Sent Events (SSE)

Use SSE for live updates like waiting rooms, dashboards, and notifications.

#### 1. Define SSE Event Constants

```csharp
// Constants/SseEvents.cs
public static class ClinicSseEvents
{
    public const string WaitingRoomUpdate = "waiting-room-update";
    public const string DashboardStatsUpdate = "dashboard-stats-update";
    public const string NotificationReceived = "notification-received";
    public const string AppointmentStatusChange = "appointment-status-change";
}
```

#### 2. Create SSE Endpoint

```csharp
public class RealtimeController : SwapController
{
    [HttpGet("/realtime/waiting-room")]
    public IActionResult WaitingRoomStream()
    {
        return ServerSentEvents(async (conn, ct) =>
        {
            conn.WithEvents(ClinicSseEvents.WaitingRoomUpdate);
            await conn.KeepAlive(TimeSpan.FromSeconds(30), ct);
        });
    }

    [HttpGet("/realtime/dashboard")]
    public IActionResult DashboardStream()
    {
        return ServerSentEvents(async (conn, ct) =>
        {
            conn.WithEvents(
                ClinicSseEvents.DashboardStatsUpdate,
                ClinicSseEvents.AppointmentStatusChange
            );
            await conn.KeepAlive(TimeSpan.FromSeconds(30), ct);
        });
    }
}
```

#### 3. Configure SSE Event Chains

```csharp
// Program.cs
builder.Services.AddSwapHtmx(events =>
{
    // When waiting-room-update is broadcast, render the waiting room partial
    events.When(SseEvents.Broadcast(ClinicSseEvents.WaitingRoomUpdate))
          .RefreshPartial(WaitingRoomElements.Queue, WaitingRoomViews.Queue, ctx =>
          {
              var service = ctx.RequestServices.GetRequiredService<IWaitingRoomService>();
              return service.GetCurrentQueue();
          });

    events.When(SseEvents.Broadcast(ClinicSseEvents.DashboardStatsUpdate))
          .RefreshPartial(DashboardElements.Stats, DashboardViews.Stats, ctx =>
          {
              var stats = ctx.RequestServices.GetRequiredService<IStatsService>();
              return stats.GetTodayStats();
          });
});
```

#### 4. Broadcast from Handlers

```csharp
[SwapHandler]
public class WaitingRoomSseHandler : ISwapEventHandler<PatientCheckedInEvent>
{
    public Task HandleAsync(PatientCheckedInEvent @event, SwapResponseBuilder builder, CancellationToken ct)
    {
        // Broadcast to all SSE connections watching waiting-room-update
        builder.BroadcastSse(ClinicSseEvents.WaitingRoomUpdate);
        return Task.CompletedTask;
    }
}
```

#### 5. Client-Side Connection

```html
<!-- Views/WaitingRoom/Index.cshtml -->
<div class="waiting-room" hx-ext="sse" sse-connect="/realtime/waiting-room">
    <h2>Waiting Room</h2>
    
    <div id="waiting-room-queue" sse-swap="waiting-room-update">
        @await Html.PartialAsync(WaitingRoomViews.Queue, Model.Queue)
    </div>
</div>
```

---

## Constants & Type Safety

### Element ID Constants

Never use magic strings. Define all element IDs as constants.

```csharp
// Constants/Elements.cs

public static class AppointmentElements
{
    public const string List = "appointment-list";
    public const string Form = "appointment-form";
    public const string Modal = "appointment-modal";
    public static string Card(int id) => $"appointment-card-{id}";
    public static string Status(int id) => $"appointment-status-{id}";
}

public static class PatientElements
{
    public const string List = "patient-list";
    public const string SearchResults = "patient-search-results";
    public const string Detail = "patient-detail";
    public static string Card(int id) => $"patient-card-{id}";
}

public static class DashboardElements
{
    public const string Stats = "dashboard-stats";
    public const string Revenue = "dashboard-revenue";
    public const string Appointments = "dashboard-appointments";
}

public static class WaitingRoomElements
{
    public const string Queue = "waiting-room-queue";
    public const string Count = "waiting-room-count";
}
```

### View Name Constants

```csharp
// Constants/Views.cs

public static class AppointmentViews
{
    public const string List = "_AppointmentList";
    public const string Card = "_AppointmentCard";
    public const string Form = "_AppointmentForm";
    public const string Status = "_AppointmentStatus";
}

public static class PatientViews
{
    public const string List = "_PatientList";
    public const string Card = "_PatientCard";
    public const string SearchResults = "_PatientSearchResults";
}

public static class DashboardViews
{
    public const string Stats = "~/Views/Dashboard/_Stats.cshtml";
    public const string Revenue = "~/Views/Dashboard/_Revenue.cshtml";
}

public static class WaitingRoomViews
{
    public const string Queue = "_WaitingRoomQueue";
    public const string Count = "_WaitingRoomCount";
}
```

### Event Key Constants (Optional - for Event Chains)

```csharp
// Constants/EventKeys.cs
using Swap.Htmx.Events;

public static class AppointmentEventKeys
{
    public static readonly EventKey Created = new("appointment.created");
    public static readonly EventKey Completed = new("appointment.completed");
    public static readonly EventKey Cancelled = new("appointment.cancelled");
}

public static class PatientEventKeys
{
    public static readonly EventKey CheckedIn = new("patient.checkedIn");
    public static readonly EventKey Updated = new("patient.updated");
}
```

### Source Generators (Advanced)

For even more type safety, use source generators:

```csharp
using Swap.Htmx.Attributes;

[SwapEventSource]
public partial class DomainEvents
{
    public const string AppointmentCreated = "appointment.created";
    public const string AppointmentCompleted = "appointment.completed";
    public const string PatientCheckedIn = "patient.checked_in";
}

// Usage: DomainEvents.Appointment.Created (generated nested classes)
```

---

## State Management

### Server Sessions for User State

```csharp
public class AppointmentFormController : SwapController
{
    [HttpPost]
    public IActionResult SetStep(int step)
    {
        HttpContext.Session.SetInt32("appointment_form_step", step);
        return SwapView("_AppointmentFormStep" + step);
    }

    [HttpGet]
    public IActionResult GetCurrentStep()
    {
        var step = HttpContext.Session.GetInt32("appointment_form_step") ?? 1;
        return SwapView("_AppointmentFormStep" + step);
    }
}
```

### HTML Data Attributes for Component State

```html
<!-- State stored in HTML, read on server via form data or URL params -->
<form hx-post="/appointments/search"
      hx-target="#appointment-list">
    <input type="hidden" name="page" value="1" />
    <input type="hidden" name="sortBy" value="date" />
    <input type="hidden" name="sortDir" value="asc" />
    <input type="text" name="query" placeholder="Search..." />
</form>
```

### Never Build JavaScript State Stores

```javascript
// ❌ NEVER DO THIS
const appState = {
    appointments: [],
    patients: [],
    selectedPatient: null,
    filters: {}
};

// ❌ NEVER USE THESE
// - Redux
// - Vuex  
// - Zustand
// - Any client-side state management
```

---

## Best Practices

### 1. One Responsibility per Handler

```csharp
// ✅ Good - single responsibility
[SwapHandler]
public class AppointmentListHandler : ISwapEventHandler<AppointmentCreatedEvent>
{
    // Only updates the appointment list
}

[SwapHandler]
public class StatsHandler : ISwapEventHandler<AppointmentCreatedEvent>
{
    // Only updates stats
}

// ❌ Bad - doing too much
[SwapHandler]
public class EverythingHandler : ISwapEventHandler<AppointmentCreatedEvent>
{
    // Updates list, stats, notifications, calendar...
}
```

### 2. Clean Partial Views

Partials must NOT include layouts:

```html
@* ✅ Good *@
@model Appointment
@{
    Layout = null;
}

<div id="appointment-card-@Model.Id" class="appointment-card">
    <!-- Content -->
</div>

@* ❌ Bad *@
@model Appointment
@{
    Layout = "_Layout"; // Never in partials!
}
```

### 3. Unique Element IDs

```html
<!-- ✅ Good - unique IDs -->
<div id="appointment-card-123">...</div>
<div id="appointment-card-456">...</div>

<!-- ❌ Bad - duplicate IDs -->
<div id="appointment-card">...</div>
<div id="appointment-card">...</div>
```

### 4. Use Constants Everywhere

```csharp
// ✅ Good
builder.AlsoUpdate(AppointmentElements.List, AppointmentViews.List, appointments);

// ❌ Bad
builder.AlsoUpdate("appointment-list", "_AppointmentList", appointments);
```

### 5. Keep OOB Swaps Under 5-6 per Request

If you need more, consider:
- SSE for real-time updates
- Breaking into multiple requests
- Restructuring the UI

### 6. Full View Paths for SSE

```csharp
// ✅ Good - full path for SSE
public const string Stats = "~/Views/Dashboard/_Stats.cshtml";

// ❌ Bad - relative path
public const string Stats = "_Stats";
```

### 7. Enable Debug Logging in Development

```json
// appsettings.Development.json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Swap.Htmx": "Debug"
    }
  }
}
```

---

## Anti-Patterns to Avoid

### ❌ Full Page Reloads for HTMX Requests

```csharp
// WRONG
return Redirect("/appointments");
return RedirectToAction("Index");
```

### ❌ JavaScript State Management

```javascript
// WRONG - No React, Vue, Angular state
const [appointments, setAppointments] = useState([]);
```

### ❌ Magic Strings

```csharp
// WRONG
builder.AlsoUpdate("some-element", "_SomeView", model);
```

### ❌ Controllers Deciding All Updates

```csharp
// WRONG - Use handlers instead
return SwapResponse()
    .AlsoUpdate("element1", ...)
    .AlsoUpdate("element2", ...)
    .AlsoUpdate("element3", ...)
    .AlsoUpdate("element4", ...)
    .Build();
```

### ❌ Layouts in Partials

```html
@{ Layout = "_Layout"; } <!-- WRONG in partials -->
```

### ❌ Duplicate Element IDs

```html
<div id="card">...</div>
<div id="card">...</div> <!-- WRONG -->
```

### ❌ Client-Side Rendering

```javascript
// WRONG - Server returns HTML, not JSON
fetch('/api/appointments')
    .then(r => r.json())
    .then(data => renderAppointments(data));
```

---

## Examples

### Complete Example: Booking an Appointment

#### Controller

```csharp
public class AppointmentsController : SwapController
{
    private readonly IAppointmentService _service;

    [HttpPost]
    public IActionResult Book(AppointmentInput input)
    {
        var appointment = _service.Book(input);
        
        return this.SwapEvent(new AppointmentCreatedEvent 
        { 
            Appointment = appointment 
        }).Build();
    }
}
```

#### Event

```csharp
public class AppointmentCreatedEvent
{
    public Appointment Appointment { get; set; }
}
```

#### Handlers

```csharp
[SwapHandler]
public class CalendarHandler : ISwapEventHandler<AppointmentCreatedEvent>
{
    public Task HandleAsync(AppointmentCreatedEvent @event, SwapResponseBuilder builder, CancellationToken ct)
    {
        builder.AlsoUpdate(
            CalendarElements.Slot(@event.Appointment.SlotId), 
            CalendarViews.Slot, 
            @event.Appointment);
        return Task.CompletedTask;
    }
}

[SwapHandler]
public class AppointmentListHandler : ISwapEventHandler<AppointmentCreatedEvent>
{
    public Task HandleAsync(AppointmentCreatedEvent @event, SwapResponseBuilder builder, CancellationToken ct)
    {
        builder.AlsoUpdate(
            AppointmentElements.List, 
            AppointmentViews.Card, 
            @event.Appointment, 
            SwapMode.BeforeEnd);
        return Task.CompletedTask;
    }
}

[SwapHandler]
public class ToastHandler : ISwapEventHandler<AppointmentCreatedEvent>
{
    public Task HandleAsync(AppointmentCreatedEvent @event, SwapResponseBuilder builder, CancellationToken ct)
    {
        builder.WithSuccessToast($"Appointment booked for {FormatTime(@event.Appointment.StartTime)}");
        return Task.CompletedTask;
    }
}

[SwapHandler]
public class SseBroadcastHandler : ISwapEventHandler<AppointmentCreatedEvent>
{
    public Task HandleAsync(AppointmentCreatedEvent @event, SwapResponseBuilder builder, CancellationToken ct)
    {
        // Notify all connected dashboards
        builder.BroadcastSse(ClinicSseEvents.DashboardStatsUpdate);
        return Task.CompletedTask;
    }
}
```

#### View

```html
<!-- Views/Appointments/Index.cshtml -->
@model AppointmentsViewModel

<div class="appointments-page" hx-ext="sse" sse-connect="/realtime/dashboard">
    <div class="calendar">
        <div id="calendar-slots">
            @foreach (var slot in Model.Slots)
            {
                @await Html.PartialAsync(CalendarViews.Slot, slot)
            }
        </div>
    </div>

    <div class="appointment-list">
        <h2>Today's Appointments</h2>
        <div id="@AppointmentElements.List">
            @foreach (var apt in Model.TodayAppointments)
            {
                @await Html.PartialAsync(AppointmentViews.Card, apt)
            }
        </div>
    </div>

    <div id="@DashboardElements.Stats" sse-swap="@ClinicSseEvents.DashboardStatsUpdate">
        @await Html.PartialAsync(DashboardViews.Stats, Model.Stats)
    </div>
</div>
```

---

## Summary

| Principle | Implementation |
|-----------|----------------|
| Partials Only | `SwapView()`, `SwapResponse().WithView()` |
| Event-Driven | `SwapEvent(event).Build()` |
| Decoupled Updates | `[SwapHandler]` + `ISwapEventHandler<T>` |
| Type Safety | Constants for elements, views, events |
| Real-Time | SSE with `ServerSentEvents()` + `BroadcastSse()` |
| State Management | HTML attributes + server sessions |
| No JS State | Never use client-side state management |

---

## Appendix: Multi-Component Coordination Patterns

This appendix documents practical patterns for coordinating multiple self-refreshing components on a single page. These patterns are essential when building complex views like dashboards, list pages with filters/tabs/pagination, or any page with multiple interdependent components.

### The Challenge

When you have multiple components (tabs, filters, search, pagination, grid) that need to:
1. Share state (current filter, page number, search term)
2. Update independently via HTMX
3. Stay in sync after any component updates

You need a coordination strategy. There are two approaches:

| Approach | When to Use |
|----------|-------------|
| **Server-Side (Distributed Handlers)** | Single request, server coordinates all OOB swaps |
| **Client-Side (Hidden Fields + Events)** | Components refresh themselves independently |

Both are valid. Use Distributed Handlers when one action should update everything in a single response. Use Hidden Fields + Events when components need to refresh themselves based on shared state.

---

### Pattern 1: Hidden Fields as Single Source of Truth

When multiple components need to share state (filters, pagination, search), use hidden fields in the parent view:

```html
<!-- Index.cshtml - Shared state lives here -->
<input type="hidden" id="filter-type" name="type" value="@Model.Filter.Type" />
<input type="hidden" id="filter-search" name="search" value="@Model.Filter.Search" />
<input type="hidden" id="filter-page-size" name="pageSize" value="@Model.Filter.PageSize" />
<input type="hidden" id="filter-page" name="page" value="@Model.PageIndex" />
```

**Why this works:**
- Hidden fields survive partial swaps (they're in the parent, not the partials)
- Any component can read them via `hx-include`
- Any component can update them via `hx-on::before-request`
- Follows our "state in HTML" philosophy — no JavaScript state stores

---

### Pattern 2: `hx-vals` for Explicit Values, `hx-include` for Shared State

```html
<!-- Tab click: Override type, reset page, include other state -->
<a hx-get="@Url.Action("Index")"
   hx-target="#appointment-grid"
   hx-swap="outerHTML"
   hx-vals='{"type": "Pending", "page": 1}'
   hx-include="#filter-search, #filter-page-size">
    Pending
</a>
```

**Rules:**
- `hx-vals` — Values you're **explicitly setting** (these win over includes)
- `hx-include` — Values from **other components** you want to preserve

**Common mistake:** Including the same field in both `hx-vals` and `hx-include`. The `hx-vals` value wins, but it's confusing. Be explicit about what you're setting vs. preserving.

---

### Pattern 3: `hx-on::before-request` for State Sync (CRITICAL!)

> ⚠️ **WARNING:** Always update hidden fields BEFORE the request, not after!

```html
<a hx-get="@Url.Action("Index")"
   hx-target="#appointment-grid"
   hx-swap="outerHTML"
   hx-vals='{"type": "Pending", "page": 1}'
   hx-include="#filter-search, #filter-page-size"
   hx-on::before-request="document.getElementById('filter-type').value='Pending'; document.getElementById('filter-page').value='1'">
    Pending
</a>
```

**Why `before-request` and NOT `after-request`?**

The timing is critical:

```
✅ CORRECT (before-request):
1. User clicks tab
2. before-request fires → hidden fields updated to "Pending", page 1
3. Request sent to server
4. Server returns grid + triggers "state.changed" event
5. Other components (pagination, tabs) detect event → fire refresh requests
6. They read hidden fields → get CORRECT values ("Pending", page 1)

❌ WRONG (after-request):
1. User clicks tab
2. Request sent to server
3. Server returns grid + triggers "state.changed" event
4. Other components detect event → fire refresh requests
5. They read hidden fields → get STALE values (old type, old page)!
6. after-request fires → hidden fields updated (TOO LATE!)
```

---

### Pattern 4: Event Categories for Component Coordination

Define distinct event categories in your `AppEvents.cs`:

```csharp
public static class AppEvents
{
    public static class Appointments
    {
        public static class Data
        {
            /// <summary>Appointment CRUD - data changed in the database</summary>
            public const string Changed = "appointments.data.changed";
        }
        
        public static class State
        {
            /// <summary>Filter/page/search changed - view state changed</summary>
            public const string Changed = "appointments.state.changed";
        }
    }
}
```

**When to use each:**

| Event | Trigger When | Listeners Should |
|-------|--------------|------------------|
| `data.changed` | CRUD operation completed | Refresh data-dependent components |
| `state.changed` | Filter/page/tab changed | Refresh state-dependent components |

**Example:** Creating an appointment triggers `data.changed`. Changing the filter tab triggers `state.changed`. The grid listens to both. The tabs only listen to `state.changed`.

---

### Pattern 5: Self-Refreshing Components

Each component knows how to refresh itself by including its wrapper with an event trigger:

```html
<!-- _AppointmentTabs.cshtml -->
<div id="appointment-tabs"
     hx-get="@Url.Action("Tabs")"
     hx-trigger="@AppEvents.Appointments.State.Changed from:body"
     hx-include="#filter-type, #filter-search, #filter-page-size"
     hx-swap="outerHTML">
    
    <a class="tab @(Model.Type == "All" ? "active" : "")"
       hx-get="@Url.Action("Index")"
       hx-target="#appointment-grid"
       hx-swap="outerHTML"
       hx-vals='{"type": "All", "page": 1}'
       hx-include="#filter-search, #filter-page-size"
       hx-on::before-request="document.getElementById('filter-type').value='All'; document.getElementById('filter-page').value='1'">
        All
    </a>
    
    <a class="tab @(Model.Type == "Pending" ? "active" : "")"
       hx-get="@Url.Action("Index")"
       hx-target="#appointment-grid"
       hx-swap="outerHTML"
       hx-vals='{"type": "Pending", "page": 1}'
       hx-include="#filter-search, #filter-page-size"
       hx-on::before-request="document.getElementById('filter-type').value='Pending'; document.getElementById('filter-page').value='1'">
        Pending
    </a>
</div>
```

**Key elements:**
1. The wrapper `div` has its own `hx-get` to refresh itself
2. `hx-trigger` listens for the state changed event
3. `hx-include` pulls current state from hidden fields
4. `hx-swap="outerHTML"` replaces the entire component

---

### Pattern 6: Always Use `hx-swap="outerHTML"` When Targeting Other Elements

```html
<!-- ✅ Correct -->
<input hx-get="@Url.Action("Index")"
       hx-target="#appointment-grid"
       hx-swap="outerHTML">

<!-- ❌ Wrong (default is innerHTML) -->
<input hx-get="@Url.Action("Index")"
       hx-target="#appointment-grid">
```

**Why?** Your partial returns:
```html
<div id="appointment-grid">
    <!-- content -->
</div>
```

With `innerHTML` (default), you get nested divs:
```html
<div id="appointment-grid">
    <div id="appointment-grid">  <!-- NESTED! -->
        <!-- content -->
    </div>
</div>
```

With `outerHTML`, the whole element is replaced correctly.

---

### Pattern 7: Controller Response Patterns

```csharp
public async Task<IActionResult> Index(AppointmentFilterDto filter)
{
    var appointments = await _service.GetFilteredAsync(filter);
    var model = new AppointmentListViewModel 
    { 
        Appointments = appointments,
        Filter = filter 
    };

    // Check if this is an HTMX request targeting the grid
    if (Request.Headers.ContainsKey("HX-Request") && 
        Request.Headers["HX-Target"] == "appointment-grid")
    {
        // Partial update - return just the grid + trigger state event
        return SwapResponse()
            .WithView("_AppointmentGrid", model)
            .WithTrigger(AppEvents.Appointments.State.Changed)
            .Build();
    }

    // Full page load (browser navigation)
    return SwapView(model);
}
```

**The pattern:**
1. Check `HX-Target` header to know what's being requested
2. For partial requests: return partial + trigger events
3. For full page loads: return full view

---

### Pattern 8: Naming Conventions

| Element | Pattern | Example |
|---------|---------|---------|
| Hidden field IDs | `filter-{field}` | `filter-type`, `filter-search`, `filter-page` |
| Component wrapper IDs | `{entity}-{component}` | `appointment-grid`, `appointment-tabs` |
| Events | `{entity}.{category}.{action}` | `appointments.state.changed`, `appointments.data.changed` |
| Partial views | `_{Component}.cshtml` | `_AppointmentGrid.cshtml`, `_AppointmentTabs.cshtml` |
| Constants | `{Entity}Elements.{Component}` | `AppointmentElements.Grid`, `AppointmentElements.Tabs` |

---

### Choosing Between Approaches

| Scenario | Recommended Approach |
|----------|---------------------|
| One action updates multiple components | **Distributed Handlers** — single request, server coordinates OOB |
| Components need to stay in sync with shared filter state | **Hidden Fields + Events** — components refresh themselves |
| Real-time updates from server | **SSE** — server pushes updates |
| Simple CRUD with toast notification | **Distributed Handlers** — handler adds toast + refreshes |
| Complex filtering with tabs + search + pagination | **Hidden Fields + Events** — each component is autonomous |

**You can combine both!** Use Distributed Handlers for the primary response and OOB swaps, while also triggering events that cause other components to refresh themselves.

---

### Anti-Patterns Summary

| ❌ Don't | ✅ Do Instead |
|----------|---------------|
| Use `hx-on::after-request` for state sync | Use `hx-on::before-request` |
| Forget `hx-swap="outerHTML"` on cross-element targets | Always specify `outerHTML` when targeting other elements |
| Put hidden fields inside partials | Put hidden fields in parent view (they survive partial swaps) |
| Use JavaScript state stores | Use hidden fields + server sessions |
| Have one component control all updates | Let components be autonomous with shared state |
| Mix `hx-vals` and `hx-include` for same field | Use `hx-vals` for what you're setting, `hx-include` for what you're preserving |

---

## See Also

- [Swap.Htmx GitHub](https://github.com/jdtoon/swap)
- [Getting Started Guide](https://github.com/jdtoon/swap/blob/develop/lib/Swap.Htmx/docs/GettingStarted.md)
- [Event Chains Guide](https://github.com/jdtoon/swap/blob/develop/lib/Swap.Htmx/docs/EventChains.md)
- [Distributed Handlers Guide](https://github.com/jdtoon/swap/blob/develop/lib/Swap.Htmx/docs/EventChains.md#distributed-handlers-recommended)
- [Out-of-Band Swaps Guide](https://github.com/jdtoon/swap/blob/develop/lib/Swap.Htmx/docs/OutOfBandSwaps.md)
- [Server-Sent Events Guide](https://github.com/jdtoon/swap/blob/develop/lib/Swap.Htmx/docs/ServerSentEvents.md)
- [Source Generators Guide](https://github.com/jdtoon/swap/blob/develop/lib/Swap.Htmx/docs/SourceGenerators.md)
