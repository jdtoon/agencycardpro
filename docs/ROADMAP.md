# AgencyCardPro — Roadmap

> **Current Status:** Sprint 5 Complete ✅ — V1.0 Production Ready with Core Features
> **Last Updated:** 2025-11-30

---

## ✅ Completed Sprints

### Sprint 1: Core Rate Card Management ✅
- [x] Database schema (SQLite + EF Core)
- [x] Inventory CRUD (Hotels, Flights, Excursions, Transfers, Visas)
- [x] Rate Card CRUD with seasons, room types, rates
- [x] Master data management (Currencies, Countries, Destinations, Meal Plans, Room Types)

### Sprint 2: Quote Builder Foundation ✅
- [x] Quote Builder with live preview
- [x] Rate card selector with multi-select
- [x] PDF generation with PuppeteerSharp
- [x] 6 PDF templates (Grid, List, Compact, Modern, Elegant, Executive)

### Sprint 3: Multi-Currency & Pricing ✅
- [x] Currency conversion with Frankfurter API
- [x] Per-currency rounding rules
- [x] Markup percentage calculation
- [x] Output currency selection in Quote Builder

### Sprint 4: Quote Builder Enhancements ✅
- [x] Travel date filtering (filter rates by date range)
- [x] Per-item custom notes
- [x] Per-item custom markup
- [x] Drag-and-drop reordering

### Sprint 5: Polish & UX ✅
- [x] Collapsible sections with localStorage persistence
- [x] Page break preview indicators
- [x] Auto-save draft (60-second interval)
- [x] Rate card selector bulk actions
- [x] ItemNotes in all PDF templates

---

## 🚀 Sprint 6: Export/Import & Quote Numbering

**Priority:** High | **Estimated Effort:** 8-10 hours

### 6.1 Rate Card Export/Import
Enable agencies to backup, migrate, and bulk-manage rate cards.

#### 6.1.1 Export Rate Cards to JSON
- [ ] **ExportController** - New controller in RateCards module
  - `GET /RateCard/Export/{id}` - Export single rate card
  - `GET /RateCard/ExportBulk?ids=1,2,3` - Export multiple rate cards
  - `GET /RateCard/ExportAll` - Export all rate cards
- [ ] **Export Format** - Comprehensive JSON structure:
  ```json
  {
    "exportVersion": "1.0",
    "exportedAt": "2025-11-30T10:00:00Z",
    "exportedBy": "user@email.com",
    "rateCards": [{
      "inventoryItem": { "name": "...", "type": "Hotel", ... },
      "contractCurrency": "SAR",
      "validFrom": "2025-01-01",
      "validTo": "2025-12-31",
      "seasons": [{ "name": "Peak", "startDate": "...", "endDate": "..." }],
      "roomTypes": [{ "code": "STD", "name": "Standard", ... }],
      "rates": [{ "seasonIndex": 0, "roomTypeIndex": 0, "costPrice": 100, ... }],
      "notes": "...",
      "mealPlanCode": "BB"
    }]
  }
  ```
- [ ] **UI Integration**
  - Export button on Rate Card list (single + bulk select)
  - Export modal with format options (JSON only for v1)
  - Download triggers browser file save

#### 6.1.2 Import Rate Cards from JSON
- [ ] **ImportController** - New controller in RateCards module
  - `GET /RateCard/Import` - Show import modal
  - `POST /RateCard/Import` - Process uploaded JSON
- [ ] **Import Processing**
  - Validate JSON structure and version
  - Check for duplicate inventory items (offer skip/rename/merge)
  - Create missing master data (currencies, destinations, room types)
  - Transaction-based import (all or nothing)
- [ ] **UI Flow**
  - Upload modal with drag-and-drop zone
  - Preview of items to import
  - Conflict resolution UI (existing items)
  - Progress indicator for large imports
  - Success/error summary

#### 6.1.3 Rate Card Duplication Enhancement
- [ ] **Duplicate with Date Shift**
  - Option to shift all season dates by X months/years
  - Useful for creating next year's rate card from current

### 6.2 Quote Reference Numbering
Professional sequential numbering for quotes.

- [ ] **Agency Settings**
  - Add `QuotePrefix` setting (default: "QT")
  - Add `QuoteNumberFormat` setting (default: "{PREFIX}-{YEAR}-{SEQ:4}")
  - Add `NextQuoteSequence` auto-increment field
- [ ] **Quote.GenerateReference()** Update
  - Replace random generation with formatted sequence
  - Examples: QT-2025-0001, QT-2025-0002
  - Reset sequence yearly (optional setting)
- [ ] **Settings UI**
  - Quote numbering section in Agency Settings
  - Preview of next quote number
  - Option to set starting sequence number

---

## 🔒 Sprint 7: Audit Module

**Priority:** High | **Estimated Effort:** 12-16 hours

Create a self-contained audit module for tracking all data changes and access.

### 7.1 Audit Module Setup
- [ ] **Module Structure**
  ```
  Modules/Audit/
  ├── Entities/
  │   ├── AuditLog.cs
  │   └── LoginAudit.cs
  ├── Services/
  │   ├── IAuditService.cs
  │   ├── AuditService.cs
  │   ├── AuditBackgroundService.cs
  │   ├── AuditArchivalService.cs
  │   └── AuditSaveChangesInterceptor.cs
  ├── Controllers/
  │   └── AuditController.cs
  ├── Views/
  │   ├── Index.cshtml
  │   ├── _AuditList.cshtml
  │   └── _AuditDetail.cshtml
  ├── Events/
  │   ├── AuditEvents.cs
  │   └── AuditEventConfig.cs
  ├── AuditModule.cs
  └── AuditViewLocationExpander.cs
  ```
- [ ] **Separate Database** - `audit.db` for isolation and performance
  - New `AuditDbContext` with its own connection
  - Migrations separate from main database
- [ ] **Settings**
  - `AuditSettings` class with configuration options
  - appsettings.json section for audit configuration

### 7.2 Audit Logging Infrastructure
- [ ] **AuditSaveChangesInterceptor**
  - Hook into EF Core's SaveChanges
  - Capture Create/Update/Delete for IAuditableEntity
  - Serialize old/new values to JSON
  - Capture changed properties
- [ ] **AuditService** (fire-and-forget pattern)
  - Thread-safe queue for audit entries
  - Background service for batch writes
  - No blocking of main request thread
- [ ] **LoginAuditHelper**
  - Hook into ASP.NET Identity events
  - Track successful/failed logins
  - Record 2FA usage, IP addresses

### 7.3 Audit Viewer UI
- [ ] **Audit Log List**
  - Paginated table with filtering
  - Filter by: User, Entity Type, Action, Date Range
  - Search by Entity ID
- [ ] **Audit Detail View**
  - Show old/new values diff
  - JSON viewer for complex data
  - User context (IP, user agent, request path)
- [ ] **Access Control**
  - New permission: `CanViewAuditLogs`
  - Admin-only by default

### 7.4 Audit Archival
- [ ] **AuditArchivalService**
  - Background service runs daily (configurable hour)
  - Archive logs older than retention period
  - Export to JSON files (ready for R2 upload)
- [ ] **Archival Format**
  - One JSON file per day
  - Gzip compressed
  - Stored locally before R2 upload (R2 integration later)

---

## 📧 Sprint 8: Email Integration (Amazon SES)

**Priority:** Medium | **Estimated Effort:** 6-8 hours

### 8.1 Email Service Setup
- [ ] **EmailSettings** Configuration
  ```csharp
  public class EmailSettings
  {
      public string Provider { get; set; } = "SES"; // SES, SMTP
      public string FromEmail { get; set; } = "";
      public string FromName { get; set; } = "";
      public string AwsRegion { get; set; } = "eu-west-1";
      public string? AwsAccessKey { get; set; } // Optional, uses IAM role if empty
      public string? AwsSecretKey { get; set; }
  }
  ```
- [ ] **IEmailService Interface**
  ```csharp
  Task<bool> SendEmailAsync(string to, string subject, string htmlBody, List<EmailAttachment>? attachments = null);
  Task<bool> SendQuoteEmailAsync(int quoteId, string toEmail, string? customMessage = null);
  ```
- [ ] **SesEmailService Implementation**
  - AWS SDK for .NET (AWSSDK.SimpleEmail)
  - HTML email templates
  - PDF attachment support

### 8.2 Email Quote Feature
- [ ] **QuoteController Additions**
  - `GET /Quote/EmailModal/{id}` - Show email modal
  - `POST /Quote/SendEmail/{id}` - Send quote via email
- [ ] **Email Modal UI**
  - To: (pre-filled with client email)
  - Subject: (default: "Your Rate Quote {ReferenceNumber}")
  - Custom message (optional)
  - Preview of email
  - Send button with loading state
- [ ] **Email Template**
  - Professional HTML email template
  - Agency branding (logo, colors)
  - PDF attached automatically
  - Link to view online (future)

### 8.3 Email History
- [ ] **QuoteEmailLog Entity**
  - QuoteId, SentAt, ToEmail, Subject, Status, ErrorMessage
- [ ] **Email History in Quote Detail**
  - Show list of sent emails
  - Resend option

---

## 📝 Sprint 9: Quote Versioning

**Priority:** Medium | **Estimated Effort:** 10-12 hours

### 9.1 Version Tracking
- [ ] **QuoteVersion Entity**
  ```csharp
  public class QuoteVersion
  {
      public int Id { get; set; }
      public int QuoteId { get; set; }
      public int VersionNumber { get; set; }
      public string? VersionNotes { get; set; }
      public DateTime CreatedAt { get; set; }
      public string? CreatedByUserId { get; set; }
      
      // Snapshot of quote state
      public string ConfigSnapshot { get; set; } // JSON of QuoteConfigDto
      public string? PdfSnapshot { get; set; } // Base64 encoded PDF (optional)
  }
  ```
- [ ] **Auto-versioning on Save**
  - Each save creates a new version
  - Version number increments
  - Previous versions preserved

### 9.2 Version Comparison
- [ ] **Version History UI**
  - List of all versions with timestamps
  - Version notes (optional on save)
  - Created by user
- [ ] **Version Diff View**
  - Side-by-side comparison
  - Highlight changes (added/removed rate cards, changed values)
  - Visual diff for rate changes
- [ ] **Restore Version**
  - Restore quote to previous version
  - Creates new version (doesn't destroy current)

### 9.3 Reference Number Versioning
- [ ] **Version Suffix**
  - QT-2025-0001 (original)
  - QT-2025-0001-v2 (revision 2)
  - Option to show version in PDF or not

---

## 👥 Sprint 10: Client Database

**Priority:** Medium | **Estimated Effort:** 8-10 hours

### 10.1 Client Entity
- [ ] **Client Module Structure**
  ```
  Modules/Clients/
  ├── Entities/
  │   └── Client.cs
  ├── Services/
  │   ├── IClientService.cs
  │   ├── ClientService.cs
  │   └── ClientDtos.cs
  ├── Controllers/
  │   └── ClientController.cs
  ├── Views/
  │   ├── Index.cshtml
  │   ├── _ClientList.cshtml
  │   ├── _ClientModal.cshtml
  │   └── _ClientSearch.cshtml
  └── ClientModule.cs
  ```
- [ ] **Client Entity**
  ```csharp
  public class Client
  {
      public int Id { get; set; }
      public string Name { get; set; } = string.Empty;
      public string? Company { get; set; }
      public string? Email { get; set; }
      public string? Phone { get; set; }
      public string? Address { get; set; }
      public string? Country { get; set; }
      public string? Notes { get; set; }
      public DateTime CreatedAt { get; set; }
      public string? CreatedByUserId { get; set; }
      
      // Navigation
      public ICollection<Quote> Quotes { get; set; } = new List<Quote>();
  }
  ```

### 10.2 Client Management UI
- [ ] **Client List**
  - Paginated table with search
  - Filter by country, created date
  - Quick view of quote count
- [ ] **Client CRUD**
  - Create/Edit modal
  - Delete with confirmation
  - View client details with quote history

### 10.3 Quote Builder Integration
- [ ] **Client Selector in Quote Builder**
  - Dropdown to select existing client
  - Auto-fill name, email, phone
  - Option to create new client inline
- [ ] **Quote.ClientId** Foreign Key
  - Link quotes to clients
  - Client quote history view

---

## 📊 Sprint 11: Dashboard Enhancements

**Priority:** Low | **Estimated Effort:** 6-8 hours

### 11.1 Dashboard Metrics
- [ ] **Quote Statistics**
  - Total quotes (all time, this month)
  - Quotes by status (Draft, Sent, Accepted, Expired)
  - Quotes by user
- [ ] **Rate Card Statistics**
  - Total active rate cards
  - Rate cards expiring soon (next 30 days)
  - Rate cards by type

### 11.2 Dashboard Charts
- [ ] **Quotes Over Time**
  - Line chart showing quotes created per week/month
  - Filter by date range
- [ ] **Quotes by Status**
  - Pie/donut chart of quote statuses
- [ ] **Popular Properties**
  - Top 10 most-quoted inventory items

### 11.3 Quick Actions
- [ ] **Recent Activity**
  - Last 5 quotes created
  - Last 5 rate cards updated
- [ ] **Action Shortcuts**
  - Quick link to create quote
  - Quick link to create rate card
  - Expiring rate cards alert

---

## 📥 Sprint 12: Bulk Rate Card Import (CSV)

**Priority:** Medium | **Estimated Effort:** 10-12 hours

### 12.1 CSV Import Feature
- [ ] **Import Template Generator**
  - Generate CSV template based on inventory type
  - Hotel template: Property, Room Type, Season, Start Date, End Date, Cost Price, ...
  - Non-hotel template: Property, Category, Season, Start Date, End Date, Cost Price, ...
- [ ] **CSV Parser**
  - Parse uploaded CSV file
  - Validate headers and data types
  - Handle multiple properties in one file

### 12.2 Import Wizard UI
- [ ] **Step 1: Upload**
  - Drag-and-drop CSV file
  - Select inventory type
  - Download template link
- [ ] **Step 2: Preview & Map**
  - Show parsed data preview
  - Column mapping (if headers don't match)
  - Highlight validation errors
- [ ] **Step 3: Review**
  - Show what will be created
  - Inventory items to create
  - Rate cards to create
  - Seasons and rates
- [ ] **Step 4: Import**
  - Progress bar
  - Success/error summary
  - Rollback on error

### 12.3 Import Logging
- [ ] **ImportLog Entity**
  - Track import history
  - File name, row count, success count, error count
  - Error details for troubleshooting

---

## 📄 Sprint 13: Rate Card Templates

**Priority:** Low | **Estimated Effort:** 6-8 hours

### 13.1 Template System
- [ ] **RateCardTemplate Entity**
  ```csharp
  public class RateCardTemplate
  {
      public int Id { get; set; }
      public string Name { get; set; } = string.Empty;
      public InventoryType Type { get; set; }
      public string Description { get; set; } = string.Empty;
      
      // Template structure
      public string SeasonsTemplate { get; set; } = "[]"; // JSON array of season names/date patterns
      public string RoomTypesTemplate { get; set; } = "[]"; // JSON array of room type codes/names
      public string CategoriesTemplate { get; set; } = "[]"; // JSON array of category codes/names
      
      public bool IsSystem { get; set; } // Built-in vs user-created
      public DateTime CreatedAt { get; set; }
  }
  ```

### 13.2 Template Management
- [ ] **System Templates**
  - "Standard 4-Season Hotel" (Peak, High, Shoulder, Low)
  - "2-Season Resort" (Peak, Regular)
  - "Year-Round Fixed" (Single season)
- [ ] **Custom Templates**
  - Create from existing rate card
  - Name and save for reuse

### 13.3 Template Application
- [ ] **Apply Template on Rate Card Create**
  - Select template in create flow
  - Pre-populate seasons, room types, categories
  - Fill in rates manually

---

## 🎨 Sprint 14: Quote Template Builder (Major Feature)

**Priority:** Low | **Estimated Effort:** 40-60 hours

> ⚠️ This is a significant feature that allows users to create custom PDF templates without code.

### 14.1 Template Designer Foundation
- [ ] **QuotePdfTemplate Entity**
  ```csharp
  public class QuotePdfTemplate
  {
      public int Id { get; set; }
      public string Name { get; set; } = string.Empty;
      public string Description { get; set; } = string.Empty;
      public bool IsSystem { get; set; }
      public bool IsActive { get; set; }
      
      // Template structure as JSON
      public string TemplateDefinition { get; set; } = "{}";
      
      // Preview thumbnail
      public string? ThumbnailBase64 { get; set; }
  }
  ```

### 14.2 Template Definition Schema
- [ ] **Block-Based Structure**
  ```json
  {
    "pageSettings": {
      "size": "A4",
      "orientation": "portrait",
      "margins": { "top": 15, "bottom": 20, "left": 15, "right": 15 }
    },
    "header": {
      "blocks": [
        { "type": "logo", "position": "left", "maxHeight": 50 },
        { "type": "text", "content": "{{AgencyName}}", "style": "agency-name" },
        { "type": "quoteInfo", "position": "right" }
      ]
    },
    "body": {
      "blocks": [
        { "type": "clientInfo" },
        { "type": "inventoryLoop", "template": "card|table|list" },
        { "type": "notes" }
      ]
    },
    "footer": {
      "blocks": [
        { "type": "text", "content": "{{FooterText}}" },
        { "type": "pageNumber" }
      ]
    },
    "styles": {
      "primaryColor": "#2563EB",
      "fontFamily": "Segoe UI",
      "headerStyle": "modern|classic|minimal"
    }
  }
  ```

### 14.3 Visual Template Designer
- [ ] **Drag-and-Drop Designer**
  - Block palette (header, body, footer sections)
  - Available blocks: Logo, Text, Quote Info, Client Info, Rate Table, Notes
  - Drag to add, click to configure
- [ ] **Block Configuration**
  - Properties panel for selected block
  - Style options (colors, fonts, sizes)
  - Conditional visibility
- [ ] **Live Preview**
  - Real-time PDF preview with sample data
  - Mobile/print preview toggle

### 14.4 Template Rendering Engine
- [ ] **Template Compiler**
  - Parse template definition JSON
  - Generate Razor view dynamically
  - Cache compiled templates
- [ ] **Variable System**
  - `{{AgencyName}}`, `{{ClientName}}`, `{{ReferenceNumber}}`
  - Loop variables for inventory items
  - Conditional blocks (if notes exist, show notes block)

### 14.5 Template Marketplace (Future)
- [ ] Share templates between users
- [ ] Import/Export templates
- [ ] Community template gallery

---

## 🔄 Feature Status Summary

| Feature | Status | Sprint |
|---------|--------|--------|
| Rate Card Export/Import | 🔜 Planned | 6 |
| Quote Numbering | 🔜 Planned | 6 |
| Audit Module | 🔜 Planned | 7 |
| Email Quotes (SES) | 🔜 Planned | 8 |
| Quote Versioning | 🔜 Planned | 9 |
| Client Database | 🔜 Planned | 10 |
| Dashboard Enhancements | 🔜 Planned | 11 |
| Bulk CSV Import | 🔜 Planned | 12 |
| Rate Card Templates | 🔜 Planned | 13 |
| Quote Template Builder | 🔜 Planned | 14 |

---

## ✅ Already Complete (No Action Needed)

| Feature | Status |
|---------|--------|
| User Roles & Permissions | ✅ Complete - Full permission system with Admin/Agent roles |
| Agency Branding | ✅ Complete - Logo, name, colors in Settings |
| Quote Search/Filter | ✅ Complete - Search, status tabs, pagination |
| Rate Card Duplication | ✅ Complete - Copy existing rate card |
| Multi-Currency | ✅ Complete - Conversion, rounding, Frankfurter API |

---

## 📋 Development Guidelines

All features must follow:

1. **Module Structure** per PROJECT_STRUCTURE.md
2. **HTMX + Swap.Htmx** for all UI interactions
3. **SwapState** for complex form state
4. **Server-driven architecture** - No client-side state management
5. **Emoji icons only** - No icon libraries
6. **SwapResponse pattern** for partial updates with events

---

## 🎯 Recommended Implementation Order

1. **Sprint 6** (Export/Import + Quote Numbering) - High value, medium effort
2. **Sprint 7** (Audit Module) - Compliance critical, use provided classes
3. **Sprint 8** (Email Integration) - High user demand
4. **Sprint 10** (Client Database) - Foundation for future features
5. **Sprint 9** (Quote Versioning) - Quality of life
6. **Sprint 11-13** (Dashboard, CSV Import, Templates) - Polish
7. **Sprint 14** (Template Builder) - Major feature, do last
