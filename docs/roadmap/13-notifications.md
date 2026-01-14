# Phase 13 — Notifications

> **Status:** 🔲 Planned  
> **Priority:** Medium  
> **Module:** `src/Modules/Notifications/`

## Overview

Add an in-app notification system to alert users about important events: upcoming departures, overdue payments, supplier confirmations needed, and booking status changes. Notifications appear in the header and optionally via email digest.

## Why This Matters

- **Proactive operations**: Don't wait for problems — alert users before deadlines
- **Team coordination**: Notify relevant users when bookings change status
- **Payment follow-up**: Flag overdue receivables and payables automatically
- **Reduced manual tracking**: System watches deadlines so users don't have to

---

## Scope

### 13A — Notification Infrastructure

**Goal:** Create a notification system with in-app bell icon and notification center.

#### Data Model

```csharp
// src/Modules/Notifications/Entities/Notification.cs
public class Notification
{
    public int Id { get; set; }
    public string TenantId { get; set; }
    
    // Recipient
    public string UserId { get; set; }
    public AppUser User { get; set; }
    
    // Content
    public NotificationType Type { get; set; }
    public string Title { get; set; }
    public string Message { get; set; }
    public string Icon { get; set; }           // Emoji icon
    
    // Link to related entity
    public string EntityType { get; set; }     // "Booking", "Invoice", etc.
    public int? EntityId { get; set; }
    public string ActionUrl { get; set; }      // Direct link
    
    // State
    public bool IsRead { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? ReadAt { get; set; }
    public DateTime? ExpiresAt { get; set; }   // Auto-dismiss after date
}

public enum NotificationType
{
    // Bookings
    BookingDepartureSoon,      // Departure in X days
    BookingConfirmationNeeded, // Supplier hasn't confirmed
    BookingStatusChanged,      // Status updated by another user
    
    // Payments
    PaymentReceived,           // Client payment recorded
    PaymentOverdue,            // Invoice past due date
    SupplierPaymentDue,        // Supplier payment deadline
    
    // System
    QuoteExpiring,             // Quote validity ending
    VoucherGenerated,          // Voucher ready
    
    // Alerts
    LowActivity,               // No bookings in X days (admin only)
    SystemAlert                // General system message
}
```

```csharp
// src/Modules/Notifications/Entities/NotificationPreference.cs
public class NotificationPreference
{
    public int Id { get; set; }
    public string UserId { get; set; }
    
    public NotificationType Type { get; set; }
    public bool InApp { get; set; } = true;
    public bool Email { get; set; } = false;
    public bool EmailDigest { get; set; } = false; // Daily summary instead of immediate
}
```

#### Service Layer

```csharp
// src/Modules/Notifications/Services/INotificationService.cs
public interface INotificationService
{
    // Create notifications
    Task CreateAsync(Notification notification);
    Task CreateForUserAsync(string userId, NotificationType type, string title, 
        string message, string entityType = null, int? entityId = null);
    Task CreateForRoleAsync(string role, NotificationType type, string title, 
        string message, string entityType = null, int? entityId = null);
    
    // Read notifications
    Task<List<Notification>> GetUnreadAsync(string userId, int limit = 20);
    Task<int> GetUnreadCountAsync(string userId);
    Task<List<Notification>> GetAllAsync(string userId, int page = 1, int pageSize = 50);
    
    // Mark as read
    Task MarkAsReadAsync(int notificationId);
    Task MarkAllAsReadAsync(string userId);
    
    // Cleanup
    Task DeleteExpiredAsync();
}
```

```csharp
// src/Modules/Notifications/Services/NotificationService.cs
public class NotificationService : INotificationService
{
    private readonly AppDbContext _db;
    private readonly IHttpContextAccessor _httpContext;
    
    public async Task CreateAsync(Notification notification)
    {
        notification.CreatedAt = DateTime.UtcNow;
        notification.Icon ??= GetDefaultIcon(notification.Type);
        notification.ActionUrl ??= BuildActionUrl(notification.EntityType, notification.EntityId);
        
        _db.Notifications.Add(notification);
        await _db.SaveChangesAsync();
    }
    
    private string GetDefaultIcon(NotificationType type) => type switch
    {
        NotificationType.BookingDepartureSoon => "🛫",
        NotificationType.BookingConfirmationNeeded => "⏳",
        NotificationType.BookingStatusChanged => "🔄",
        NotificationType.PaymentReceived => "💰",
        NotificationType.PaymentOverdue => "⚠️",
        NotificationType.SupplierPaymentDue => "📤",
        NotificationType.QuoteExpiring => "⏰",
        NotificationType.VoucherGenerated => "📄",
        _ => "🔔"
    };
    
    private string BuildActionUrl(string entityType, int? entityId)
    {
        if (entityId == null) return null;
        
        return entityType switch
        {
            "Booking" => $"/Bookings/Details/{entityId}",
            "Invoice" => $"/Invoicing/Details/{entityId}",
            "Quote" => $"/Quotes/Builder/{entityId}",
            "Client" => $"/Clients/Details/{entityId}",
            _ => null
        };
    }
}
```

---

### 13B — UI Components

**Goal:** Add notification bell to header with dropdown and notification center page.

#### Header Bell Component

```html
<!-- Views/Shared/_NotificationBell.cshtml -->
<div class="notification-bell" id="notification-bell"
     hx-get="/Notifications/Count"
     hx-trigger="load, every 60s"
     hx-swap="innerHTML">
    <!-- Initial state, replaced by HTMX -->
    <button class="bell-button" onclick="toggleNotifications()">
        🔔
    </button>
</div>

<!-- Dropdown loaded on click -->
<div class="notification-dropdown hidden" id="notification-dropdown"
     hx-get="/Notifications/Dropdown"
     hx-trigger="revealed">
</div>
```

```html
<!-- Views/Notifications/_BellCount.cshtml -->
@model int

<button class="bell-button" onclick="toggleNotifications()">
    🔔
    @if (Model > 0)
    {
        <span class="notification-badge">@(Model > 99 ? "99+" : Model.ToString())</span>
    }
</button>
```

```html
<!-- Views/Notifications/_Dropdown.cshtml -->
@model List<Notification>

<div class="notification-list">
    @if (!Model.Any())
    {
        <div class="notification-empty">
            <span>🔕</span>
            <p>No new notifications</p>
        </div>
    }
    else
    {
        @foreach (var notification in Model)
        {
            <a href="@notification.ActionUrl" 
               class="notification-item @(notification.IsRead ? "" : "unread")"
               hx-post="/Notifications/@notification.Id/MarkRead"
               hx-swap="none">
                <span class="notification-icon">@notification.Icon</span>
                <div class="notification-content">
                    <span class="notification-title">@notification.Title</span>
                    <span class="notification-message">@notification.Message</span>
                    <span class="notification-time">@notification.CreatedAt.Humanize()</span>
                </div>
            </a>
        }
    }
    
    <div class="notification-footer">
        <button hx-post="/Notifications/MarkAllRead" hx-swap="none" class="btn-link">
            Mark all as read
        </button>
        <a href="/Notifications" class="btn-link">View all</a>
    </div>
</div>
```

#### Notification Center Page

```html
<!-- Views/Notifications/Index.cshtml -->
<div class="page-header">
    <h1>🔔 Notifications</h1>
    <div class="header-actions">
        <button hx-post="/Notifications/MarkAllRead" 
                hx-swap="none"
                hx-on::after-request="location.reload()"
                class="btn btn-secondary">
            Mark All as Read
        </button>
    </div>
</div>

<div class="notification-filters">
    <button class="filter-btn active" hx-get="/Notifications?filter=all" hx-target="#notification-list">
        All
    </button>
    <button class="filter-btn" hx-get="/Notifications?filter=unread" hx-target="#notification-list">
        Unread
    </button>
</div>

<div id="notification-list" class="notification-full-list">
    @foreach (var notification in Model.Notifications)
    {
        <div class="notification-row @(notification.IsRead ? "read" : "unread")">
            <span class="notification-icon">@notification.Icon</span>
            <div class="notification-body">
                <a href="@notification.ActionUrl" class="notification-link">
                    <strong>@notification.Title</strong>
                    <p>@notification.Message</p>
                </a>
                <span class="notification-meta">@notification.CreatedAt.Humanize()</span>
            </div>
            <div class="notification-actions">
                @if (!notification.IsRead)
                {
                    <button hx-post="/Notifications/@notification.Id/MarkRead" 
                            hx-swap="outerHTML"
                            hx-target="closest .notification-row"
                            class="btn btn-icon" title="Mark as read">
                        ✓
                    </button>
                }
            </div>
        </div>
    }
    
    @if (Model.HasMore)
    {
        <button hx-get="/Notifications?page=@(Model.Page + 1)" 
                hx-target="#notification-list" 
                hx-swap="beforeend"
                class="btn btn-secondary load-more">
            Load More
        </button>
    }
</div>
```

---

### 13C — Event-Triggered Notifications

**Goal:** Automatically create notifications based on system events.

#### Notification Triggers

Integrate with existing services using events or service calls:

```csharp
// In BookingService.UpdateStatusAsync()
public async Task UpdateStatusAsync(int bookingId, BookingStatus newStatus)
{
    var booking = await GetByIdAsync(bookingId);
    var oldStatus = booking.Status;
    booking.Status = newStatus;
    await _db.SaveChangesAsync();
    
    // Trigger notification
    if (oldStatus != newStatus)
    {
        await _notificationService.CreateForRoleAsync(
            "Agent",
            NotificationType.BookingStatusChanged,
            $"Booking {booking.Reference} status changed",
            $"Status changed from {oldStatus} to {newStatus}",
            "Booking",
            bookingId
        );
    }
}
```

```csharp
// In PaymentService.RecordPaymentAsync()
public async Task RecordPaymentAsync(BookingPayment payment)
{
    // ... save payment
    
    await _notificationService.CreateForRoleAsync(
        "Admin",
        NotificationType.PaymentReceived,
        $"Payment received: {payment.Amount:C}",
        $"Payment for booking {payment.Booking.Reference} from {payment.Booking.Client.Name}",
        "Booking",
        payment.BookingId
    );
}
```

---

### 13D — Scheduled Notifications (Background Job)

**Goal:** Check for upcoming events and create notifications automatically.

#### Background Service

```csharp
// src/Modules/Notifications/Services/NotificationBackgroundService.cs
public class NotificationBackgroundService : BackgroundService
{
    private readonly IServiceProvider _services;
    private readonly ILogger<NotificationBackgroundService> _logger;
    
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            await CheckUpcomingDepartures();
            await CheckPendingConfirmations();
            await CheckOverduePayments();
            await CleanupExpiredNotifications();
            
            // Run every hour
            await Task.Delay(TimeSpan.FromHours(1), stoppingToken);
        }
    }
    
    private async Task CheckUpcomingDepartures()
    {
        using var scope = _services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var notificationService = scope.ServiceProvider.GetRequiredService<INotificationService>();
        
        var tomorrow = DateTime.Today.AddDays(1);
        var threeDays = DateTime.Today.AddDays(3);
        
        // Find bookings departing in 1-3 days without recent notification
        var upcomingBookings = await db.Bookings
            .Where(b => b.StartDate >= tomorrow && b.StartDate <= threeDays)
            .Where(b => b.Status == BookingStatus.Confirmed)
            .Where(b => !db.Notifications
                .Any(n => n.EntityType == "Booking" 
                    && n.EntityId == b.Id 
                    && n.Type == NotificationType.BookingDepartureSoon
                    && n.CreatedAt > DateTime.UtcNow.AddDays(-1)))
            .Include(b => b.Client)
            .ToListAsync();
        
        foreach (var booking in upcomingBookings)
        {
            var daysUntil = (booking.StartDate - DateTime.Today).Days;
            
            await notificationService.CreateForRoleAsync(
                "Agent",
                NotificationType.BookingDepartureSoon,
                $"Departure in {daysUntil} day(s)",
                $"{booking.Client.Name} - {booking.Reference}",
                "Booking",
                booking.Id
            );
        }
    }
    
    private async Task CheckPendingConfirmations()
    {
        // Similar pattern: find bookings awaiting supplier confirmation > 48 hours
    }
    
    private async Task CheckOverduePayments()
    {
        // Find invoices past due date
    }
}
```

Register in `Program.cs`:

```csharp
builder.Services.AddHostedService<NotificationBackgroundService>();
```

---

### 13E — User Preferences

**Goal:** Let users control which notifications they receive.

#### Preferences UI

```html
<!-- Settings/_NotificationPreferences.cshtml -->
<div class="settings-section">
    <h3>🔔 Notification Preferences</h3>
    
    <form hx-post="/Settings/NotificationPreferences" hx-swap="none">
        <table class="preferences-table">
            <thead>
                <tr>
                    <th>Notification</th>
                    <th>In-App</th>
                    <th>Email</th>
                </tr>
            </thead>
            <tbody>
                @foreach (var pref in Model.Preferences)
                {
                    <tr>
                        <td>@pref.TypeDescription</td>
                        <td>
                            <input type="checkbox" name="@pref.Type_InApp" 
                                   @(pref.InApp ? "checked" : "") />
                        </td>
                        <td>
                            <input type="checkbox" name="@pref.Type_Email" 
                                   @(pref.Email ? "checked" : "") />
                        </td>
                    </tr>
                }
            </tbody>
        </table>
        
        <button type="submit" class="btn btn-primary">Save Preferences</button>
    </form>
</div>
```

---

## CSS Styles

```css
/* Notification bell */
.notification-bell {
    position: relative;
}

.bell-button {
    background: none;
    border: none;
    font-size: 1.25rem;
    cursor: pointer;
    position: relative;
}

.notification-badge {
    position: absolute;
    top: -5px;
    right: -5px;
    background: var(--color-danger);
    color: white;
    font-size: 0.7rem;
    padding: 2px 5px;
    border-radius: 10px;
    min-width: 18px;
    text-align: center;
}

/* Dropdown */
.notification-dropdown {
    position: absolute;
    top: 100%;
    right: 0;
    width: 320px;
    max-height: 400px;
    overflow-y: auto;
    background: white;
    border-radius: 8px;
    box-shadow: 0 4px 12px rgba(0,0,0,0.15);
    z-index: 1000;
}

.notification-item {
    display: flex;
    gap: 12px;
    padding: 12px;
    border-bottom: 1px solid var(--color-border);
    text-decoration: none;
    color: inherit;
}

.notification-item.unread {
    background: var(--color-primary-light);
}

.notification-item:hover {
    background: var(--color-hover);
}
```

---

## Acceptance Criteria

- [ ] Notification bell shows unread count in header
- [ ] Dropdown shows recent notifications with quick actions
- [ ] Full notification center with filtering
- [ ] Mark single or all as read
- [ ] Automatic notifications for upcoming departures
- [ ] Automatic notifications for pending confirmations
- [ ] Automatic notifications for overdue payments
- [ ] User preferences for notification types
- [ ] Notifications link to relevant entity
- [ ] Expired notifications auto-deleted

---

## Test Coverage

Add `NotificationServiceTests.cs`:

```csharp
public class NotificationServiceTests
{
    [Fact] public async Task CreateAsync_SetsDefaultIcon() { }
    [Fact] public async Task CreateAsync_BuildsActionUrl() { }
    [Fact] public async Task GetUnreadAsync_ExcludesReadNotifications() { }
    [Fact] public async Task MarkAsRead_SetsReadAtTimestamp() { }
    [Fact] public async Task MarkAllAsRead_UpdatesAllForUser() { }
}
```

---

## Files to Create/Modify

| Action | File |
|--------|------|
| Create | `src/Modules/Notifications/Entities/Notification.cs` |
| Create | `src/Modules/Notifications/Entities/NotificationPreference.cs` |
| Create | `src/Modules/Notifications/Services/INotificationService.cs` |
| Create | `src/Modules/Notifications/Services/NotificationService.cs` |
| Create | `src/Modules/Notifications/Services/NotificationBackgroundService.cs` |
| Create | `src/Modules/Notifications/Controllers/NotificationsController.cs` |
| Create | `src/Modules/Notifications/Views/Notifications/Index.cshtml` |
| Create | `src/Modules/Notifications/Views/Notifications/_BellCount.cshtml` |
| Create | `src/Modules/Notifications/Views/Notifications/_Dropdown.cshtml` |
| Modify | `src/Views/Shared/_Layout.cshtml` (add bell component) |
| Create | `src/Data/Migrations/XXXXXX_AddNotifications.cs` |
| Create | `tests/NotificationServiceTests.cs` |

---

*Phase 13 keeps users informed and reduces missed deadlines.*
