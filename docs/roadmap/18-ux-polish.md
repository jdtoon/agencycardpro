# Phase 18 — UX Polish: Keyboard Shortcuts & Mobile Responsive

> **Status:** 🔲 Planned  
> **Priority:** Medium  
> **Scope:** `src/wwwroot/js/`, `src/wwwroot/css/`, `src/Views/`

## Overview

Enhance the user experience with keyboard shortcuts for power users and ensure the application is fully responsive on mobile devices. Travel agents often work from tablets when meeting clients and need quick keyboard access when at their desks.

## Why This Matters

- **Productivity**: Power users can navigate and act without reaching for the mouse
- **Accessibility**: Keyboard navigation improves accessibility compliance
- **Mobile access**: Agents check bookings on tablets during client meetings
- **Modern expectations**: Users expect responsive design as standard

---

## Scope

### 18A — Keyboard Shortcuts

**Goal:** Add keyboard shortcuts for common actions and navigation.

#### Global Shortcuts

| Shortcut | Action | Context |
|----------|--------|---------|
| `?` | Show keyboard shortcuts help | Anywhere |
| `/` or `Ctrl+K` | Focus global search | Anywhere |
| `g` then `d` | Go to Dashboard | Anywhere |
| `g` then `q` | Go to Quotes | Anywhere |
| `g` then `b` | Go to Bookings | Anywhere |
| `g` then `c` | Go to Clients | Anywhere |
| `g` then `p` | Go to Payments | Anywhere |
| `g` then `i` | Go to Invoices | Anywhere |
| `g` then `s` | Go to Settings | Anywhere |
| `Esc` | Close modal / Cancel | Modal open |

#### List View Shortcuts

| Shortcut | Action |
|----------|--------|
| `j` / `↓` | Move selection down |
| `k` / `↑` | Move selection up |
| `Enter` | Open selected item |
| `n` | New item |
| `e` | Edit selected item |
| `d` | Delete selected item (with confirm) |
| `f` | Toggle filters panel |
| `r` | Refresh list |

#### Form Shortcuts

| Shortcut | Action |
|----------|--------|
| `Ctrl+S` | Save form |
| `Ctrl+Enter` | Save and close |
| `Esc` | Cancel / Close |
| `Tab` | Next field |
| `Shift+Tab` | Previous field |

#### Quote/Booking Specific

| Shortcut | Action |
|----------|--------|
| `a` | Add item |
| `p` | Generate PDF |
| `m` | Send email |
| `c` | Convert to booking (on quote) |

#### Implementation

```javascript
// src/wwwroot/js/keyboard-shortcuts.js
class KeyboardShortcuts {
    constructor() {
        this.sequences = new Map();
        this.currentSequence = '';
        this.sequenceTimeout = null;
        this.enabled = true;
        
        this.init();
    }
    
    init() {
        document.addEventListener('keydown', (e) => this.handleKeydown(e));
        this.registerGlobalShortcuts();
        this.registerListShortcuts();
        this.registerFormShortcuts();
    }
    
    handleKeydown(e) {
        // Ignore if typing in input/textarea
        if (this.isTyping(e.target)) {
            // Allow Ctrl+S even in inputs
            if (e.ctrlKey && e.key === 's') {
                e.preventDefault();
                this.triggerSave();
            }
            return;
        }
        
        // Ignore if modal shortcuts disabled
        if (!this.enabled) return;
        
        const key = this.getKeyString(e);
        
        // Handle sequences (e.g., "g d" for go to dashboard)
        if (this.currentSequence) {
            const fullSequence = `${this.currentSequence} ${key}`;
            if (this.sequences.has(fullSequence)) {
                e.preventDefault();
                this.sequences.get(fullSequence)();
                this.clearSequence();
                return;
            }
            this.clearSequence();
        }
        
        // Check for sequence starters
        if (key === 'g') {
            this.currentSequence = 'g';
            this.sequenceTimeout = setTimeout(() => this.clearSequence(), 1000);
            return;
        }
        
        // Single key shortcuts
        this.handleSingleKey(key, e);
    }
    
    isTyping(element) {
        const tagName = element.tagName.toLowerCase();
        return tagName === 'input' || tagName === 'textarea' || tagName === 'select' 
            || element.isContentEditable;
    }
    
    getKeyString(e) {
        let key = e.key.toLowerCase();
        if (e.ctrlKey) key = `ctrl+${key}`;
        if (e.altKey) key = `alt+${key}`;
        if (e.shiftKey && key.length > 1) key = `shift+${key}`;
        return key;
    }
    
    registerGlobalShortcuts() {
        // Navigation sequences
        this.sequences.set('g d', () => window.location.href = '/');
        this.sequences.set('g q', () => window.location.href = '/quotes');
        this.sequences.set('g b', () => window.location.href = '/bookings');
        this.sequences.set('g c', () => window.location.href = '/clients');
        this.sequences.set('g p', () => window.location.href = '/payments');
        this.sequences.set('g i', () => window.location.href = '/invoices');
        this.sequences.set('g s', () => window.location.href = '/settings');
    }
    
    handleSingleKey(key, e) {
        switch(key) {
            case '?':
                e.preventDefault();
                this.showHelp();
                break;
            case '/':
            case 'ctrl+k':
                e.preventDefault();
                document.querySelector('#global-search')?.focus();
                break;
            case 'escape':
                this.closeModal();
                break;
            case 'n':
                if (this.isOnListPage()) {
                    e.preventDefault();
                    document.querySelector('[data-action="new"]')?.click();
                }
                break;
            case 'j':
            case 'arrowdown':
                if (this.isOnListPage()) {
                    e.preventDefault();
                    this.selectNextRow();
                }
                break;
            case 'k':
            case 'arrowup':
                if (this.isOnListPage()) {
                    e.preventDefault();
                    this.selectPrevRow();
                }
                break;
            case 'enter':
                if (this.isOnListPage() && this.hasSelection()) {
                    e.preventDefault();
                    this.openSelectedRow();
                }
                break;
        }
    }
    
    showHelp() {
        const modal = document.getElementById('keyboard-shortcuts-modal');
        if (modal) {
            new bootstrap.Modal(modal).show();
        }
    }
    
    // List navigation
    selectedIndex = -1;
    
    selectNextRow() {
        const rows = document.querySelectorAll('table tbody tr[data-id]');
        if (rows.length === 0) return;
        
        this.selectedIndex = Math.min(this.selectedIndex + 1, rows.length - 1);
        this.highlightRow(rows);
    }
    
    selectPrevRow() {
        const rows = document.querySelectorAll('table tbody tr[data-id]');
        if (rows.length === 0) return;
        
        this.selectedIndex = Math.max(this.selectedIndex - 1, 0);
        this.highlightRow(rows);
    }
    
    highlightRow(rows) {
        rows.forEach((r, i) => {
            r.classList.toggle('table-active', i === this.selectedIndex);
        });
        rows[this.selectedIndex]?.scrollIntoView({ block: 'nearest' });
    }
    
    openSelectedRow() {
        const rows = document.querySelectorAll('table tbody tr[data-id]');
        const selected = rows[this.selectedIndex];
        if (selected) {
            const link = selected.querySelector('a') || selected;
            link.click();
        }
    }
    
    hasSelection() {
        return this.selectedIndex >= 0;
    }
    
    isOnListPage() {
        return document.querySelector('table tbody tr[data-id]') !== null;
    }
    
    clearSequence() {
        this.currentSequence = '';
        clearTimeout(this.sequenceTimeout);
    }
    
    closeModal() {
        const modal = document.querySelector('.modal.show');
        if (modal) {
            bootstrap.Modal.getInstance(modal)?.hide();
        }
    }
    
    triggerSave() {
        const form = document.querySelector('form[data-autosave], form.main-form');
        if (form) {
            const submitBtn = form.querySelector('[type="submit"]');
            submitBtn?.click();
        }
    }
}

// Initialize
document.addEventListener('DOMContentLoaded', () => {
    window.keyboardShortcuts = new KeyboardShortcuts();
});
```

#### Help Modal

```html
<!-- src/Views/Shared/_KeyboardShortcutsModal.cshtml -->
<div class="modal fade" id="keyboard-shortcuts-modal" tabindex="-1">
    <div class="modal-dialog modal-lg">
        <div class="modal-content">
            <div class="modal-header">
                <h5 class="modal-title">⌨️ Keyboard Shortcuts</h5>
                <button type="button" class="btn-close" data-bs-dismiss="modal"></button>
            </div>
            <div class="modal-body">
                <div class="row">
                    <div class="col-md-6">
                        <h6>Navigation</h6>
                        <table class="table table-sm">
                            <tr><td><kbd>g</kbd> <kbd>d</kbd></td><td>Dashboard</td></tr>
                            <tr><td><kbd>g</kbd> <kbd>q</kbd></td><td>Quotes</td></tr>
                            <tr><td><kbd>g</kbd> <kbd>b</kbd></td><td>Bookings</td></tr>
                            <tr><td><kbd>g</kbd> <kbd>c</kbd></td><td>Clients</td></tr>
                            <tr><td><kbd>g</kbd> <kbd>p</kbd></td><td>Payments</td></tr>
                            <tr><td><kbd>g</kbd> <kbd>i</kbd></td><td>Invoices</td></tr>
                            <tr><td><kbd>/</kbd> or <kbd>Ctrl</kbd>+<kbd>K</kbd></td><td>Search</td></tr>
                        </table>
                        
                        <h6>Lists</h6>
                        <table class="table table-sm">
                            <tr><td><kbd>j</kbd> / <kbd>↓</kbd></td><td>Next item</td></tr>
                            <tr><td><kbd>k</kbd> / <kbd>↑</kbd></td><td>Previous item</td></tr>
                            <tr><td><kbd>Enter</kbd></td><td>Open item</td></tr>
                            <tr><td><kbd>n</kbd></td><td>New item</td></tr>
                        </table>
                    </div>
                    <div class="col-md-6">
                        <h6>Forms</h6>
                        <table class="table table-sm">
                            <tr><td><kbd>Ctrl</kbd>+<kbd>S</kbd></td><td>Save</td></tr>
                            <tr><td><kbd>Esc</kbd></td><td>Cancel / Close</td></tr>
                        </table>
                        
                        <h6>Quotes & Bookings</h6>
                        <table class="table table-sm">
                            <tr><td><kbd>a</kbd></td><td>Add item</td></tr>
                            <tr><td><kbd>p</kbd></td><td>Generate PDF</td></tr>
                            <tr><td><kbd>m</kbd></td><td>Send email</td></tr>
                        </table>
                        
                        <h6>General</h6>
                        <table class="table table-sm">
                            <tr><td><kbd>?</kbd></td><td>Show this help</td></tr>
                        </table>
                    </div>
                </div>
            </div>
        </div>
    </div>
</div>
```

---

### 18B — Mobile Responsive Design

**Goal:** Ensure all pages work well on tablets and mobile phones.

#### Breakpoints Strategy

```css
/* src/wwwroot/css/responsive.css */

/* Mobile first approach */
/* Base styles for mobile (< 576px) */

/* Small tablets (≥ 576px) */
@media (min-width: 576px) { }

/* Tablets (≥ 768px) */
@media (min-width: 768px) { }

/* Desktops (≥ 992px) */
@media (min-width: 992px) { }

/* Large desktops (≥ 1200px) */
@media (min-width: 1200px) { }
```

#### Sidebar Navigation

```css
/* Mobile sidebar as off-canvas */
@media (max-width: 991.98px) {
    .sidebar {
        position: fixed;
        top: 0;
        left: -280px;
        width: 280px;
        height: 100vh;
        z-index: 1050;
        transition: left 0.3s ease;
        background: var(--bs-body-bg);
        box-shadow: 2px 0 10px rgba(0,0,0,0.1);
    }
    
    .sidebar.show {
        left: 0;
    }
    
    .sidebar-backdrop {
        display: none;
        position: fixed;
        top: 0;
        left: 0;
        right: 0;
        bottom: 0;
        background: rgba(0,0,0,0.5);
        z-index: 1040;
    }
    
    .sidebar.show + .sidebar-backdrop {
        display: block;
    }
    
    .main-content {
        margin-left: 0 !important;
        width: 100% !important;
    }
    
    /* Mobile header with hamburger */
    .mobile-header {
        display: flex;
        align-items: center;
        padding: 0.75rem 1rem;
        background: var(--bs-body-bg);
        border-bottom: 1px solid var(--bs-border-color);
        position: sticky;
        top: 0;
        z-index: 1030;
    }
    
    .hamburger-btn {
        padding: 0.5rem;
        margin-right: 1rem;
        background: none;
        border: none;
        font-size: 1.5rem;
    }
}

@media (min-width: 992px) {
    .mobile-header {
        display: none;
    }
    
    .sidebar {
        position: fixed;
        left: 0;
    }
}
```

#### Responsive Tables

```css
/* Card-based table on mobile */
@media (max-width: 767.98px) {
    .table-responsive-cards thead {
        display: none;
    }
    
    .table-responsive-cards tbody tr {
        display: block;
        margin-bottom: 1rem;
        padding: 1rem;
        background: var(--bs-body-bg);
        border: 1px solid var(--bs-border-color);
        border-radius: 0.5rem;
    }
    
    .table-responsive-cards tbody td {
        display: flex;
        justify-content: space-between;
        padding: 0.5rem 0;
        border: none;
    }
    
    .table-responsive-cards tbody td::before {
        content: attr(data-label);
        font-weight: 600;
        color: var(--bs-secondary);
    }
    
    .table-responsive-cards tbody td:last-child {
        justify-content: flex-end;
        padding-top: 1rem;
        border-top: 1px solid var(--bs-border-color);
    }
}
```

```html
<!-- Example: Bookings list mobile-friendly -->
<table class="table table-responsive-cards">
    <thead>
        <tr>
            <th>Reference</th>
            <th>Client</th>
            <th>Dates</th>
            <th>Amount</th>
            <th>Status</th>
            <th></th>
        </tr>
    </thead>
    <tbody>
        @foreach (var booking in Model.Bookings)
        {
            <tr data-id="@booking.Id">
                <td data-label="Reference">@booking.BookingReference</td>
                <td data-label="Client">@booking.Client.Name</td>
                <td data-label="Dates">@booking.StartDate.ToString("d MMM") - @booking.EndDate.ToString("d MMM")</td>
                <td data-label="Amount">@booking.TotalAmount.ToString("C")</td>
                <td data-label="Status"><span class="badge bg-@booking.Status.ToCssClass()">@booking.Status</span></td>
                <td>
                    <a href="/bookings/@booking.Id" class="btn btn-sm btn-outline-primary">View</a>
                </td>
            </tr>
        }
    </tbody>
</table>
```

#### Touch-Friendly Elements

```css
/* Larger tap targets on mobile */
@media (max-width: 767.98px) {
    .btn {
        min-height: 44px;
        padding: 0.625rem 1rem;
    }
    
    .btn-sm {
        min-height: 38px;
    }
    
    .form-control, .form-select {
        min-height: 44px;
        font-size: 16px; /* Prevents iOS zoom on focus */
    }
    
    .nav-link {
        padding: 0.75rem 1rem;
    }
    
    /* Swipe actions on list items */
    .swipe-actions {
        display: flex;
        gap: 0.5rem;
        padding: 0.5rem;
    }
    
    .swipe-actions .btn {
        flex: 1;
    }
}
```

#### Dashboard Cards Mobile

```css
@media (max-width: 767.98px) {
    .dashboard-stats {
        display: grid;
        grid-template-columns: 1fr 1fr;
        gap: 0.75rem;
    }
    
    .stat-card {
        padding: 1rem;
    }
    
    .stat-card .stat-value {
        font-size: 1.5rem;
    }
    
    .stat-card .stat-label {
        font-size: 0.75rem;
    }
    
    /* Stack charts vertically */
    .chart-row {
        flex-direction: column;
    }
    
    .chart-container {
        width: 100%;
        margin-bottom: 1rem;
    }
}
```

#### Form Layout Mobile

```css
@media (max-width: 767.98px) {
    /* Stack form columns */
    .form-row > .col-md-6,
    .form-row > .col-md-4,
    .form-row > .col-md-3 {
        width: 100%;
        margin-bottom: 1rem;
    }
    
    /* Sticky form actions */
    .form-actions {
        position: sticky;
        bottom: 0;
        background: var(--bs-body-bg);
        padding: 1rem;
        margin: 0 -1rem -1rem;
        border-top: 1px solid var(--bs-border-color);
        display: flex;
        gap: 0.5rem;
    }
    
    .form-actions .btn {
        flex: 1;
    }
    
    /* Full-width modals */
    .modal-dialog {
        margin: 0;
        max-width: 100%;
        height: 100%;
    }
    
    .modal-content {
        height: 100%;
        border-radius: 0;
    }
}
```

#### Calendar Mobile

```css
@media (max-width: 767.98px) {
    .calendar-view {
        /* Switch to agenda view on mobile */
    }
    
    .calendar-day {
        min-height: auto;
        padding: 0.5rem;
    }
    
    .calendar-event {
        font-size: 0.75rem;
        padding: 0.25rem 0.5rem;
    }
    
    /* Month selector horizontal scroll */
    .month-selector {
        display: flex;
        overflow-x: auto;
        -webkit-overflow-scrolling: touch;
        gap: 0.5rem;
        padding-bottom: 0.5rem;
    }
    
    .month-selector button {
        flex-shrink: 0;
    }
}
```

#### Print Styles

```css
@media print {
    .sidebar,
    .mobile-header,
    .btn,
    .form-actions,
    .no-print {
        display: none !important;
    }
    
    .main-content {
        margin: 0 !important;
        width: 100% !important;
    }
    
    .card {
        border: 1px solid #ddd;
        box-shadow: none;
    }
}
```

#### JavaScript Touch Helpers

```javascript
// src/wwwroot/js/mobile.js
class MobileHelpers {
    constructor() {
        this.initSidebar();
        this.initSwipeActions();
        this.initPullToRefresh();
    }
    
    initSidebar() {
        const hamburger = document.querySelector('.hamburger-btn');
        const sidebar = document.querySelector('.sidebar');
        const backdrop = document.querySelector('.sidebar-backdrop');
        
        hamburger?.addEventListener('click', () => {
            sidebar.classList.toggle('show');
        });
        
        backdrop?.addEventListener('click', () => {
            sidebar.classList.remove('show');
        });
        
        // Close on navigation
        sidebar?.querySelectorAll('a').forEach(link => {
            link.addEventListener('click', () => {
                sidebar.classList.remove('show');
            });
        });
    }
    
    initSwipeActions() {
        // Optional: Add swipe-to-reveal actions on list items
        if (!('ontouchstart' in window)) return;
        
        document.querySelectorAll('[data-swipe-actions]').forEach(el => {
            let startX, currentX;
            
            el.addEventListener('touchstart', (e) => {
                startX = e.touches[0].clientX;
            });
            
            el.addEventListener('touchmove', (e) => {
                currentX = e.touches[0].clientX;
                const diff = startX - currentX;
                
                if (diff > 50) {
                    el.classList.add('swiped');
                } else if (diff < -50) {
                    el.classList.remove('swiped');
                }
            });
        });
    }
    
    initPullToRefresh() {
        // Simple pull-to-refresh for list pages
        if (!('ontouchstart' in window)) return;
        
        let startY, pulling = false;
        const threshold = 100;
        
        document.addEventListener('touchstart', (e) => {
            if (window.scrollY === 0) {
                startY = e.touches[0].clientY;
                pulling = true;
            }
        });
        
        document.addEventListener('touchmove', (e) => {
            if (!pulling) return;
            
            const currentY = e.touches[0].clientY;
            const diff = currentY - startY;
            
            if (diff > threshold) {
                document.body.classList.add('refreshing');
            }
        });
        
        document.addEventListener('touchend', () => {
            if (document.body.classList.contains('refreshing')) {
                document.body.classList.remove('refreshing');
                window.location.reload();
            }
            pulling = false;
        });
    }
}

// Initialize on mobile only
if (window.innerWidth < 992) {
    document.addEventListener('DOMContentLoaded', () => {
        window.mobileHelpers = new MobileHelpers();
    });
}
```

---

## Testing Checklist

### Keyboard Shortcuts
- [ ] `?` shows help modal
- [ ] `/` focuses search
- [ ] `g d`, `g q`, `g b`, `g c` navigate correctly
- [ ] `j`/`k` navigate lists
- [ ] `Enter` opens selected item
- [ ] `n` creates new item on list pages
- [ ] `Ctrl+S` saves forms
- [ ] `Esc` closes modals
- [ ] Shortcuts disabled when typing in inputs

### Mobile Responsive (Test on 375px width)
- [ ] Sidebar hidden, hamburger visible
- [ ] Hamburger opens sidebar overlay
- [ ] Tables convert to card layout
- [ ] Forms stack vertically
- [ ] Buttons are touch-friendly (44px min)
- [ ] No horizontal scrolling
- [ ] Modals are full-screen
- [ ] Dashboard stats readable
- [ ] Calendar usable

### Tablet (768px - 991px)
- [ ] Sidebar toggleable
- [ ] Tables maintain structure
- [ ] Forms 2-column where appropriate

---

## Acceptance Criteria

- [ ] All global keyboard shortcuts work
- [ ] List navigation with j/k/Enter works
- [ ] Help modal shows all shortcuts
- [ ] Shortcuts don't interfere with typing
- [ ] Mobile sidebar works as off-canvas
- [ ] Tables responsive on all breakpoints
- [ ] Forms usable on mobile
- [ ] Touch targets ≥ 44px
- [ ] No horizontal scroll on mobile
- [ ] Dashboard readable on mobile
- [ ] Calendar functional on mobile
- [ ] Print styles hide UI chrome

---

## Files to Create/Modify

| Action | File |
|--------|------|
| Create | `src/wwwroot/js/keyboard-shortcuts.js` |
| Create | `src/wwwroot/js/mobile.js` |
| Create | `src/wwwroot/css/responsive.css` |
| Create | `src/Views/Shared/_KeyboardShortcutsModal.cshtml` |
| Modify | `src/Views/Shared/_Layout.cshtml` (add mobile header, include modal) |
| Modify | `src/wwwroot/css/site.css` (import responsive.css) |
| Modify | List views (add data-label attributes to tables) |
| Modify | `src/Views/Shared/_Sidebar.cshtml` (mobile classes) |

---

*Phase 18 ensures power users can work efficiently and mobile users have a great experience.*
