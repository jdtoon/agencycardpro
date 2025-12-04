# AgencyCardPro — Roadmap

> **Current Status:** Sprint 14 In Progress 🚧 — Quote Template Builder
> **Last Updated:** 2025-12-03
> **Branch:** `feature/template-builder` — Sprint 14 in progress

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

### Sprint 6: Export/Import & Quote Numbering ✅
- [x] **Rate Card Export to JSON** - Single, bulk, and all export
- [x] **Rate Card Export to CSV** - Flat format for Excel editing
- [x] **Rate Card Import from JSON** - With duplicate detection (skip/rename/replace)
- [x] **Rate Card Import from CSV** - Update rates in existing rate cards
- [x] **Duplicate with Date Shift** - Copy rate card and shift all season dates
- [x] **Quote Reference Numbering** - Sequential format: QT-2025-0001
- [x] **Quote Number Settings UI** - Prefix, format, starting sequence, yearly reset
- [x] **Collision Prevention** - Unique constraint handling with retry logic
- [x] **Sidebar Branding Refresh** - Dynamic update when agency name changes

---

## 🔒 Sprint 7: Audit Module ✅

**Priority:** High | **Completed:** 2025-12-02

Self-contained audit module for tracking all data changes and access.

### 7.1 Audit Module Setup ✅
- [x] **Module Structure** - Full module in `Modules/Audit/`
- [x] **Separate Database** - `audit.db` with `AuditDbContext`
- [x] **Settings** - `AuditSettings` class with retention, archival config

### 7.2 Audit Logging Infrastructure ✅
- [x] **AuditSaveChangesInterceptor** - EF Core interceptor for IAuditableEntity
- [x] **AuditService** - Fire-and-forget queue pattern
- [x] **AuditBackgroundService** - Background batch writer
- [x] **Login Audit Integration** - AuthService logs login/logout/failed attempts

### 7.3 Audit Viewer UI ✅
- [x] **Audit Log List** - Paginated table with filtering
- [x] **Login History Tab** - Separate view for auth events
- [x] **Audit Detail Modal** - JSON diff view for old/new values
- [x] **Access Control** - New permission: `CanViewAuditLogs` (Admin-only by default)

### 7.4 Audit Archival ✅
- [x] **AuditArchivalService** - Daily background archival
- [x] **Archive Format** - Gzip compressed JSON files
- [x] **Configurable Retention** - Default 90 days

---

## 📧 Sprint 8: Email Integration (Amazon SES) ✅

**Priority:** Medium | **Completed:** 2025-12-02

### 8.1 Email Service Setup ✅
- [x] **EmailSettings** Configuration - `Modules/Email/Services/EmailSettings.cs`
- [x] **IEmailService Interface** - `SendEmailAsync()`, `SendQuoteEmailAsync()`, `GetEmailHistoryAsync()`
- [x] **SesEmailService Implementation**
  - AWS SDK for .NET (AWSSDK.SimpleEmail)
  - MimeKit for MIME message building
  - PDF attachment support
  - HTML email templates

### 8.2 Email Quote Feature ✅
- [x] **EmailController** - `Modules/Email/Controllers/EmailController.cs`
  - `GET /Email/EmailModal/{quoteId}` - Show email modal
  - `POST /Email/SendEmail` - Send quote via email
  - `GET /Email/EmailHistory/{quoteId}` - Email history modal
  - `GET /Email/ResendModal` - Resend with pre-filled data
- [x] **Email Modal UI** - `_EmailModal.cshtml`
  - Polished centered modal with backdrop blur
  - To: (pre-filled with client email)
  - Subject: (default from settings, supports {ReferenceNumber}, {ClientName}, {AgencyName})
  - Custom message (optional)
  - Smooth animations, escape-to-close, click-outside-to-dismiss
- [x] **Email Template** - `_QuoteEmailTemplate.cshtml`
  - Professional HTML email template
  - Agency branding (logo, colors, contact info)
  - PDF attached automatically
  - Responsive design
- [x] **Quote List Integration** - Email button (📧) added to quote actions
- [x] **Quote Builder Integration** - Email button in header for saved quotes

### 8.3 Email History ✅
- [x] **QuoteEmailLog Entity** - `Modules/Email/Entities/QuoteEmailLog.cs`
  - QuoteId, SentAt, ToEmail, Subject, Status, ErrorMessage, SentByUserId
- [x] **Email History View** - `_EmailHistory.cshtml`
  - Polished modal with card-based history items
  - Status badges with visual hierarchy
  - Retry/Resend buttons per entry
  - Error message display for failed emails
- [x] **Email History Button** - 📬 button in quote list actions
- [x] **Database Migration** - `AddQuoteEmailLogs`

### 8.4 Email Permissions ✅
- [x] **CanSendEmail** - Permission to send emails (default: true)
- [x] **CanViewEmailHistory** - Permission to view email history (default: true)
- [x] **Permission UI** - Email section in User Modal with toggles
- [x] **Permission Enforcement** - Controller checks and conditional UI display
- [x] **Database Migration** - `AddEmailPermissions`, `SetDefaultEmailPermissionsTrue`

---

## 📝 Sprint 9: Quote Versioning ✅

**Priority:** Medium | **Completed:** 2025-12-03 | **Tested:** ✅

### 9.1 Version Tracking ✅
- [x] **QuoteVersion Entity** - `Modules/Quotes/Entities/QuoteVersion.cs`
  - QuoteId, VersionNumber, VersionNotes, CreatedAt, CreatedByUserId
  - ConfigSnapshot (JSON of QuoteConfigDto - NO base64 PDF storage)
- [x] **Auto-versioning on Save**
  - Each save creates a new version
  - Version number increments
  - Previous versions preserved
- [x] **Database Migration** - `AddQuoteVersions`

### 9.2 Version Comparison ✅
- [x] **Version History UI** - `_VersionHistory.cshtml`
  - List of all versions with timestamps
  - Version notes display
  - Created by user display
  - Rate card count per version
- [x] **Version Diff View** - `_VersionDiff.cshtml`
  - Side-by-side comparison
  - Highlight changes by category (Client, Pricing, Display, Content, Travel, RateCards)
  - Visual diff with change type badges (Added, Removed, Modified)
- [x] **Restore Version**
  - Restore quote to previous version
  - Creates new version (non-destructive)
  - Modal refreshes after restore with updated version list

### 9.3 UI Integration ✅
- [x] **Version History Button** - 📜 in Quote List and Quote Builder header
- [x] **QuoteVersionService** - Create, list, compare, restore versions
- [x] **Version Events** - `quote.version.created`, `quote.version.restored`

### 9.4 Testing Checklist ✅
- [x] Save new quote → Creates version 1
- [x] Edit and save → Creates new version with change summary
- [x] View history modal → Shows all versions descending
- [x] Compare versions → Shows JSON diff
- [x] Restore old version → Reverts config, creates new version, modal refreshes
- [x] Delete quote → Cascade deletes all versions

---

## 👥 Sprint 10: Client Database ✅

**Priority:** Medium | **Completed:** 2025-12-03

### 10.1 Client Module Structure ✅
- [x] **Full Module Implementation**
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
  │   ├── _ClientDetails.cshtml
  │   ├── _ClientSelectList.cshtml
  │   ├── _QuickCreateModal.cshtml
  │   ├── ViewSources.cs
  │   ├── ElementSources.cs
  │   ├── _ViewImports.cshtml
  │   └── _ViewStart.cshtml
  ├── Events/
  │   ├── ClientEvents.cs
  │   └── ClientEventConfig.cs
  ├── ClientsModule.cs
  └── ClientsViewLocationExpander.cs
  ```
- [x] **Client Entity with IAuditableEntity**
  - Name, Company, Email, Phone, Address, Country, Notes
  - CreatedAt, UpdatedAt, CreatedByUserId, ModifiedByUserId
  - Quote navigation property

### 10.2 Client Management UI ✅
- [x] **Client List** - Paginated table with search
  - Avatar initials with gradient
  - Company, email, phone columns
  - Quote count badge
  - Edit/Delete/Details action buttons
- [x] **Client CRUD** - Create/Edit modal with validation
  - Country datalist with common countries
  - Duplicate email warning
- [x] **Client Details Modal** - Quote history view
  - Client info card
  - Paginated quote history table
  - Quick links to view quotes
- [x] **Sidebar Navigation** - "👥 Clients" link with permission check

### 10.3 Quote Builder Integration ✅
- [x] **Client Selector in Quote Builder**
  - Searchable dropdown with HTMX
  - Client avatar and info display
  - Quick Create button for new clients
- [x] **Auto-fill from Client Selection**
  - Name, Email, Phone auto-filled
  - Read-only fields when client selected
  - Clear selection to edit manually
- [x] **Quote.ClientId Foreign Key**
  - Optional FK to Client table
  - SetNull on client delete
  - ClientId synced to QuoteBuilderState

### 10.4 Client Permissions ✅
- [x] **CanViewClients** - Permission to view clients (default: true)
- [x] **CanManageClients** - Permission to create/edit/delete clients (default: true)
- [x] **Permission UI** - Clients section in User Modal
- [x] **Database Migrations** - `AddClients`, `SetDefaultClientPermissionsTrue`

---

## 📊 Sprint 11: Dashboard Enhancements ✅

**Priority:** Low | **Completed:** 2025-12-03

### 11.1 Clickable Stats Cards ✅
- [x] **Rate Cards Card** - Click navigates to filtered Rate Card list
- [x] **Quotes Card** - Click navigates to Quote list with status badges
- [x] **Inventory Card** - Click navigates to Inventory list
- [x] **Conversion Rate** - Shows Sent→Accepted conversion percentage
- [x] **Visual Feedback** - Hover states, arrow indicators, smooth transitions

### 11.2 Activity Feed ✅
- [x] **Unified Activity Stream** - Last 10 activities across all modules
- [x] **Multi-Source Data** - Quotes, Rate Cards, Emails, Clients combined
- [x] **Live Updates** - Auto-refresh every 15 seconds
- [x] **Time Ago Display** - Human-readable timestamps ("5m ago", "2h ago")
- [x] **Direct Links** - Click any item to navigate to it

### 11.3 Client Stats Panel ✅
- [x] **Total Clients** - Overall client count
- [x] **New This Month** - Clients added this month
- [x] **Top Client** - Most quoted client with gold badge
- [x] **Quick Link** - Navigate to full client list

### 11.4 Email Stats Panel ✅
- [x] **Emails This Month** - Count of emails sent
- [x] **Success Rate** - Percentage with color-coded indicator
- [x] **Recent Emails** - Last 3 emails with status badges
- [x] **Status Colors** - Green/Yellow/Red based on success rate

### 11.5 System Health (Admin Only) ✅
- [x] **Active Users Today** - Users who modified data today
- [x] **Database Counts** - Total quotes, rate cards, clients
- [x] **Health Status** - Green dot with "System Healthy" indicator
- [x] **Admin Badge** - Only visible to admin users

### 11.6 Layout Improvements ✅
- [x] **Three-Column Layout** - Better use of screen space
- [x] **Responsive Grid** - Collapses to 2→1 columns on smaller screens
- [x] **Component Isolation** - Each section loads independently via HTMX
- [x] **Staggered Refresh** - Different refresh intervals (15s, 30s, 60s) to reduce load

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

## 📋 Sprint 13: Rate Card Templates ✅

**Priority:** Low | **Completed:** 2025-12-03

### 13.1 Template System ✅
- [x] **RateCardTemplate Entity** - Stores template definitions with JSON season patterns
- [x] **RateCardTemplateService** - CRUD operations and template application
- [x] **Database Migration** - `AddRateCardTemplates`

### 13.2 System Templates ✅
- [x] **Hotel Templates (4)**
  - 4-Season Standard (Peak, High, Shoulder, Low)
  - 2-Season Simple (Peak, Regular)
  - Year-Round Fixed (Single season)
  - Safari Lodge 5-Season (Festive, Peak, High, Shoulder, Green)
- [x] **Flight Templates (2)**
  - 3-Class Airline (Economy, Business, First)
  - Budget Airline (Basic, Standard, Flex)
- [x] **Excursion Templates (2)**
  - Adult/Child Pricing
  - Group Tour Pricing
- [x] **Transfer Templates (2)**
  - Vehicle Fleet (Sedan to Coach)
  - Luxury Transfers (Executive, VIP)
- [x] **Visa Templates (1)**
  - Visa Processing (Standard, Express, Urgent)

### 13.3 Template Application ✅
- [x] **Template Selector in Create Modal** - Dropdown with all templates for selected type
- [x] **Auto-load Templates on Type Change** - HTMX cascading dropdown
- [x] **Apply Template to Year** - Converts date patterns to actual season dates
- [x] **Save as Template** - Create custom template from existing rate card's season structure

---

## 🎨 Sprint 14: Quote Template Builder (Major Feature) 🚧

**Priority:** Low | **Status:** In Progress | **Branch:** `feature/template-builder`

> Custom PDF template designer - allows users to create branded quote templates without code.

### 14.1 Template Module Foundation ✅
- [x] **QuotePdfTemplate Entity** - `Modules/QuoteTemplates/Entities/QuotePdfTemplate.cs`
  - Id, Name, Description, Icon, IsSystem, IsActive, SortOrder
  - TemplateDefinition (JSON), ThumbnailBase64
  - IAuditableEntity implementation
- [x] **Database Migration** - `AddQuotePdfTemplates`
- [x] **Module Structure** - Full module in `Modules/QuoteTemplates/`

### 14.2 Template Definition Schema ✅
- [x] **Block-Based Structure** - `QuoteTemplateDefinition` class
  - PageSettings (size, orientation, margins)
  - Header, Body, Footer sections with blocks array
  - Styles (primaryColor, fontFamily, fontSize)
- [x] **Block Types** - Logo, Text, QuoteInfo, ClientInfo, InventoryTable, Notes, PageNumber, Divider, Spacer
- [x] **Variable System** - `{{AgencyName}}`, `{{ClientName}}`, `{{ReferenceNumber}}`, `{{Date}}`, `{{ValidUntil}}`

### 14.3 Template Management UI ✅
- [x] **Template List** - Paginated grid with thumbnails
  - Search and filter by active/inactive
  - Edit, Delete, Duplicate, Toggle Active actions
  - System template protection (no delete/edit structure)
- [x] **Template CRUD** - Create/Edit modal with icon picker
- [x] **Duplicate Modal** - Clone template with new name
- [x] **Sidebar Navigation** - "🎨 Templates" link with permission check

### 14.4 Visual Template Designer ✅
- [x] **Three-Panel Layout** - Block palette, Canvas, Properties panel
- [x] **Drag-and-Drop** - Drag blocks from palette to canvas sections
- [x] **Section Management** - Header, Body, Footer with visual separation
- [x] **Block Selection** - Click to select, properties panel updates
- [x] **Block Reordering** - Drag blocks within sections to reorder
- [x] **Block Deletion** - Delete selected block with confirmation
- [x] **Properties Panel** - Edit block properties (content, style, alignment)
- [x] **Live Preview Modal** - Real-time PDF preview with sample data

### 14.5 Template Rendering Engine ✅
- [x] **IQuoteTemplateService** - Full service interface
  - GetTemplatesAsync, GetTemplateByIdAsync
  - CreateTemplateAsync, UpdateTemplateAsync, DeleteTemplateAsync
  - DuplicateTemplateAsync, ToggleActiveAsync
  - RenderTemplateAsync - Generates HTML from template definition
- [x] **Block Renderers** - Each block type renders to HTML
- [x] **Variable Substitution** - Replace placeholders with actual values
- [x] **Inventory Loop** - Iterate rate cards in body section

### 14.6 Quote Builder Integration ✅
- [x] **Template Selector** - Shows built-in (6) + custom templates
- [x] **Custom Template Support** - `custom:{id}` layout format
- [x] **PDF Generation** - QuoteController uses custom templates for PDF

### 14.7 Permissions ✅
- [x] **CanViewQuoteTemplates** - View template list
- [x] **CanManageQuoteTemplates** - Create/Edit/Delete templates
- [x] **Database Migration** - `AddQuoteTemplatePermissions`

### 14.8 Remaining Work
- [ ] **Template Thumbnails** - Auto-generate preview images
- [ ] **Template Import/Export** - Share templates as JSON files
- [ ] **More Block Types** - Images, Tables, Custom HTML

---

## 🔄 Feature Status Summary

| Feature | Status | Sprint |
|---------|--------|--------|
| Rate Card Export/Import | ✅ Complete | 6 |
| Quote Numbering | ✅ Complete | 6 |
| Audit Module | ✅ Complete | 7 |
| Email Quotes (SES) | ✅ Complete | 8 |
| Quote Versioning | ✅ Complete | 9 |
| Client Database | ✅ Complete | 10 |
| Dashboard Enhancements | ✅ Complete | 11 |
| Bulk CSV Import | ⏭️ Skipped | 12 |
| Rate Card Templates | ✅ Complete | 13 |
| Quote Template Builder | 🚧 In Progress | 14 |

---

## 🛠️ Infrastructure & Operations

### ✅ Implemented
| Feature | Status |
|---------|--------|
| SQLite WAL Mode | ✅ Enabled on startup for better concurrent reads |
| Rate Limiting | ✅ 100 req/min global, 10/min auth, 20/min PDF |
| Health Check | ✅ `/health` endpoint for monitoring |
| Backup to R2 | ✅ Main DB, Audit DB, Data Protection Keys |
| Backup Retention | ✅ 30 copies (~5 days) + initial backup on startup |
| Disaster Recovery | ✅ Admin restore UI + documented runbook |

### 🔜 Future Infrastructure
| Feature | Priority | Notes |
|---------|----------|-------|
| Two-Factor Authentication (2FA) | Medium | TOTP-based authenticator app support |
| Centralized Logging | Medium | Seq, Application Insights, or CloudWatch for cross-tenant debugging |
| Tenant Management App | Medium | Separate application to manage all Coolify deployments |
| Response Time Monitoring | Low | Application Insights or custom metrics |
| QuestPDF Migration | Low | Replace PuppeteerSharp for 10x performance (see QUESTPDF_MIGRATION.md) |

---

## ✅ Already Complete (No Action Needed)

| Feature | Status |
|---------|--------|
| User Roles & Permissions | ✅ Complete - Full permission system with Admin/Agent roles |
| Agency Branding | ✅ Complete - Logo, name, colors in Settings (with live sidebar refresh) |
| Quote Search/Filter | ✅ Complete - Search, status tabs, pagination |
| Rate Card Duplication | ✅ Complete - Simple copy and date-shift duplication |
| Multi-Currency | ✅ Complete - Conversion, rounding, Frankfurter API |
| Rate Card Export | ✅ Complete - JSON and CSV export (single, bulk, all) |
| Rate Card Import | ✅ Complete - JSON import with duplicate handling, CSV rate updates |
| Quote Numbering | ✅ Complete - Sequential reference numbers with collision prevention |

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

1. ~~**Sprint 6** (Export/Import + Quote Numbering)~~ ✅ Complete
2. ~~**Sprint 7** (Audit Module)~~ ✅ Complete
3. ~~**Sprint 8** (Email Integration)~~ ✅ Complete
4. ~~**Sprint 10** (Client Database)~~ ✅ Complete
5. ~~**Sprint 9** (Quote Versioning)~~ ✅ Complete
6. ~~**Sprint 11** (Dashboard Enhancements)~~ ✅ Complete
7. ~~**Sprint 13** (Rate Card Templates)~~ ✅ Complete
8. **Sprint 14** (Template Builder) - 🚧 In Progress
