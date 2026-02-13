# AgencyCardPro

> **Complete agency management: rate cards, quotes, bookings, payments, and invoicing for travel agencies.**

AgencyCardPro replaces complex Excel spreadsheets with a complete system for managing hotel rates, flights, excursions, transfers, and visas. From quotes to bookings to payments — everything in one place.

![ASP.NET Core](https://img.shields.io/badge/ASP.NET%20Core-9.0-purple)
![HTMX](https://img.shields.io/badge/HTMX-2.0-blue)
![SQLite](https://img.shields.io/badge/Database-SQLite-green)
![License](https://img.shields.io/badge/License-Proprietary-red)

---

## ✨ Features

### Rate Card Management
- **Multi-type inventory**: Hotels, Flights, Excursions, Transfers, Visas
- **Seasonal pricing**: Define unlimited seasons with date ranges
- **Room types & categories**: Flexible rate structures per property
- **Import/Export**: JSON and CSV support for bulk operations
- **Date shift duplication**: Clone rate cards with shifted season dates
- **11 pre-built templates**: Quick start with common season patterns

### Quote Builder
- **Visual builder**: Drag-and-drop rate card selection
- **Live preview**: See your quote as you build it
- **Multi-currency**: Convert and display in any currency with custom markups
- **6 PDF templates**: Grid, List, Compact, Modern, Elegant, Executive
- **Travel date filtering**: Only show rates valid for client's travel dates
- **Per-item customization**: Custom notes and markups per line item
- **Auto-save drafts**: Never lose your work
- **Quote versioning**: Track changes, compare versions, restore anytime

### Bookings
- **Quote-to-booking conversion**: One-click conversion with status tracking
- **Supplier confirmation workflow**: Request → Confirmed → Voucher flow
- **Booking request emails**: Send formatted requests to suppliers
- **Professional vouchers**: Generate branded vouchers for travelers
- **Booking reference numbers**: Customizable sequential numbering

### B2B Client Management
- **Company accounts**: Business clients with credit terms and status
- **Multiple contacts**: Manage multiple contacts per company
- **Communication preferences**: Track preferred contact methods
- **Pricing tiers**: Default markup rates per client type (Retail, Trade, VIP)
- **Client history**: View all quotes, bookings, and payments per client

### Payments & Statements
- **Payment recording**: Deposits, part payments, balance, refunds
- **Void tracking**: Handle refunds and cancellations properly
- **Transaction ledger**: Complete payment history per client
- **Aging buckets**: 30/60/90 day aging reports
- **CSV export**: Export statements for accounting

### Groups & Rooming Lists
- **Group bookings**: Manage multi-traveler bookings
- **Rooming lists**: Assign travelers to rooms
- **Rooming list reports**: Generate supplier-ready room assignments

### Supplier Payments
- **Track payables**: See what you owe each supplier
- **Payment recording**: Record payments with reference numbers
- **Outstanding balances**: Quick view of supplier balances

### Calendar
- **Booking calendar**: Visual calendar of all bookings
- **Filter by status**: Filter by confirmed, pending, cancelled
- **Drag to reschedule**: Quick date adjustments
- **Departure alerts**: Never miss a departure date

### Invoicing
- **Invoice generation**: Create invoices from bookings
- **Invoice workflow**: Draft → Sent → Paid status tracking
- **Automatic numbering**: Customizable prefix with sequential numbers
- **PDF invoices**: Professional branded invoice documents

### WhatsApp Integration
- **Send documents**: Quotes, vouchers, confirmations via WhatsApp
- **Quick chat links**: One-click to open WhatsApp with client
- **Communication history**: Track WhatsApp interactions

### Email Integration
- **Send quotes via email**: PDF automatically attached
- **Amazon SES**: Reliable email delivery
- **Email history**: Track all sent emails per quote
- **Resend capability**: One-click resend to any recipient

### Multi-Currency Support
- **Live exchange rates**: Frankfurter API integration
- **Per-currency settings**: Rounding rules, default markups
- **Output currency selection**: Quote in client's preferred currency

### User Management
- **Role-based access**: Admin and Agent roles
- **Granular permissions**: Control who can edit, delete, send emails, etc.
- **Audit logging**: Track all changes with full history

### Agency Branding
- **Custom logo**: Upload your agency logo for PDFs
- **Brand colors**: Primary and secondary color customization
- **Contact details**: Phone, email, website in PDF footer

---

## 🚀 Getting Started

### Prerequisites

- [.NET 9.0 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)

### Quick Start

```bash
# Clone the repository
git clone https://github.com/jdtoon/agencycardpro.git
cd agencycardpro

# Run the application
cd src
dotnet run
```

The application will:
1. Create SQLite databases automatically (`agencycardpro.db`, `audit.db`)
2. Seed a default admin user
3. Start on `https://localhost:5001`

### Default Login

On first run, a default admin account is created using `DefaultAdmin` settings.

- The email defaults to `admin@agency.local` (configurable)
- A strong random password is generated and printed to the application logs
- You are forced to change this password on first login

---

## ⚙️ Configuration

### Application Settings

Configure via `appsettings.json` or environment variables:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=agencycardpro.db",
    "AuditConnection": "Data Source=audit.db"
  },
  "Email": {
    "Provider": "SES",
    "FromEmail": "quotes@youragency.com",
    "FromName": "Your Agency Name",
    "AwsRegion": "us-east-1",
    "AwsAccessKey": "YOUR_ACCESS_KEY",
    "AwsSecretKey": "YOUR_SECRET_KEY"
  },
  "DefaultAdmin": {
    "Email": "admin@youragency.com",
    "FullName": "Administrator"
  }
}
```

### Email Setup (Amazon SES)

1. Create an IAM user with `AmazonSESFullAccess` policy
2. Verify your sender email/domain in SES console
3. Configure credentials in `appsettings.json` or environment variables
4. (Optional) Set up SPF, DKIM, and DMARC for better deliverability

### Backup Configuration (Optional)

For production deployments, configure Cloudflare R2 backups:

```json
{
  "CloudflareR2Settings": {
    "AccessKey": "your-r2-access-key",
    "SecretKey": "your-r2-secret-key",
    "BucketName": "your-bucket",
    "Endpoint": "https://account-id.r2.cloudflarestorage.com",
    "BackupPrefix": "backups/your-tenant"
  }
}
```

---

## 📁 Project Structure

```
agencycardpro/
├── src/                          # Main application
│   ├── Modules/                  # Feature modules
│   │   ├── Auth/                 # Authentication & users
│   │   ├── Audit/                # Audit logging
│   │   ├── Bookings/             # Booking workflow & vouchers
│   │   ├── Branding/             # Agency branding
│   │   ├── Calendar/             # Calendar view
│   │   ├── Clients/              # B2B client management
│   │   ├── Dashboard/            # Main dashboard
│   │   ├── Email/                # Email integration
│   │   ├── Inventory/            # Hotels, flights, etc.
│   │   ├── Invoicing/            # Invoice generation
│   │   ├── Onboarding/           # Setup wizard
│   │   ├── PlatformOps/          # Health and ops endpoints
│   │   ├── Quotes/               # Quote builder & PDF
│   │   ├── RateCards/            # Rate card management
│   │   ├── Settings/             # System settings
│   │   ├── SupplierPayments/     # Supplier payment tracking
│   │   └── WhatsApp/             # WhatsApp integration
│   ├── Data/                     # DbContext, configurations, seeding
│   ├── Migrations/               # EF Core migrations
│   ├── Services/                 # Shared services
│   ├── Views/                    # Shared views & layouts
│   └── wwwroot/                  # Static assets
├── tests/                        # Unit tests
├── docs/                         # Documentation
│   ├── MASTER.md                 # LLM context
│   ├── PROJECT_STRUCTURE.md      # Architecture guide
│   └── swap.htmx.llms.txt        # Swap.Htmx API reference
└── docker-compose.yml            # Docker setup
```

---

## 🖥️ Usage

### Creating a Rate Card

1. Navigate to **Rate Cards** → **Create New**
2. Select inventory type (Hotel, Flight, etc.)
3. Choose or create the property/service
4. Define seasons with date ranges
5. Add room types/categories with pricing
6. Save the rate card

### Building a Quote

1. Navigate to **Quotes** → **Create Quote**
2. Enter client details (name, email, travel dates)
3. Select rate cards from the sidebar
4. Drag to reorder, add custom notes/markups
5. Choose output currency and PDF template
6. Preview and download PDF, or send via email

### Sending Quotes via Email

1. From the quote list, click the 📧 button
2. Verify recipient email and subject
3. Add optional custom message
4. Click **Send Email** - PDF is attached automatically

### Managing Users

1. Navigate to **Settings** → **Users** tab
2. Create users with email and password
3. Assign Admin role or specific permissions:
   - Manage Inventory
   - Manage All Rate Cards
   - Delete Rate Cards
   - Manage All Quotes
   - Delete Quotes
   - Send Emails
   - View Email History
   - Access Settings
   - Manage Master Data
   - Manage Users

---

## 🔧 Development

### Tech Stack

- **Backend**: ASP.NET Core 9.0 MVC
- **Frontend**: HTMX + Swap.Htmx (server-driven UI)
- **Database**: SQLite with Entity Framework Core
- **PDF Generation**: QuestPDF (server-side, no browser dependency)
- **Email**: Amazon SES with MimeKit
- **Styling**: Custom CSS (no frameworks)
- **Icons**: Emoji only (no icon libraries)

### Architecture

AgencyCardPro follows a **modular monolith** architecture:
- Each feature is a self-contained module in `Modules/`
- Modules have their own entities, services, controllers, and views
- Shared code lives in `Services/`, `Data/`, and `Views/Shared/`

### Building

```bash
cd src
dotnet build
```

### Running Tests

```bash
cd tests
dotnet test
```

### Database Migrations

```bash
cd src

# Create migration
dotnet ef migrations add MigrationName --context AppDbContext

# Apply migrations
dotnet ef database update --context AppDbContext
```

---

## 🐳 Docker Deployment

### Build Image

```bash
docker build -t agencycardpro -f src/Dockerfile .
```

### Run Container

```bash
docker run -d \
  -p 8080:8080 \
  -v agencycardpro-data:/app/data \
  -v agencycardpro-keys:/app/keys \
  -e ASPNETCORE_ENVIRONMENT=Production \
  agencycardpro
```

### Docker Compose

```bash
docker-compose up -d
```

---

## 📋 API Endpoints

AgencyCardPro is primarily a server-rendered application, but exposes some useful endpoints:

| Endpoint | Method | Description |
|----------|--------|-------------|
| `/health` | GET | Health check for monitoring |
| `/Backup/Health` | GET | Backup status check |
| `/Quotes/DownloadPdf/{id}` | GET | Download quote PDF |
| `/Bookings/DownloadVoucher/{id}` | GET | Download booking voucher |
| `/Invoicing/DownloadPdf/{id}` | GET | Download invoice PDF |

---

## 🔒 Security

- **Authentication**: ASP.NET Core Identity with cookie auth
- **Authorization**: Role-based with granular permissions
- **Rate Limiting**: Built-in protection (global + stricter auth + PDF limits)
- **Audit Logging**: All changes tracked with user attribution
- **Data Protection**: Encrypted keys for cookie/token security

---

## 📚 Documentation

- [MASTER.md](docs/MASTER.md) - LLM context and project overview
- [PROJECT_STRUCTURE.md](docs/PROJECT_STRUCTURE.md) - Architecture and conventions
- [swap.htmx.llms.txt](docs/swap.htmx.llms.txt) - Swap.Htmx API reference

---

## 🤝 Support

For issues and feature requests, please contact the development team.

---

## 📄 License

Proprietary software. All rights reserved.

---

*Built with ❤️ for travel agencies*
