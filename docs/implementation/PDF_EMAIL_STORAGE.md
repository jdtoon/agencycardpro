# PDF, Email, Storage (Actual)

## PDF generation

- PDFs are generated server-side via QuestPDF (no headless browser dependency).
- Core generator service: [src/Services/QuestPdfGeneratorService.cs](../../src/Services/QuestPdfGeneratorService.cs)

### Quote PDFs

Quotes provide multiple templates via “composer” classes.

- See: [src/Modules/Quotes/Services/PdfTemplates](../../src/Modules/Quotes/Services/PdfTemplates)

### Voucher PDFs

Bookings generate voucher PDFs (per booking item).

- See: [src/Modules/Bookings/Services/BookingVoucherPdfService.cs](../../src/Modules/Bookings/Services/BookingVoucherPdfService.cs)

## Email

- Email module provides integration and quote-email workflow.
- Bookings also send supplier request emails and vouchers via the shared `IEmailService`.

Entry points to inspect:

- Quote emailing flows in [src/Modules/Email](../../src/Modules/Email)
- Booking request/voucher sending in [src/Modules/Bookings/Services/BookingService.cs](../../src/Modules/Bookings/Services/BookingService.cs)

## Storage + backups

- Cloudflare R2 storage for backups (required for production; optional for local/dev).
- Null implementation is used locally when R2 isn’t configured.

See:

- R2 service: [src/Services/Storage/R2StorageService.cs](../../src/Services/Storage/R2StorageService.cs)
- Backup orchestration: [src/Services/Backup/DatabaseBackupService.cs](../../src/Services/Backup/DatabaseBackupService.cs)
- Backup UI endpoints: [src/Modules/Settings/Controllers/BackupController.cs](../../src/Modules/Settings/Controllers/BackupController.cs)
