# Phase 8 — Invoicing & Statements

**Status:** ⬜ Planned

## Goal / user value

Generate professional invoices for B2B clients (credit terms), attach/download PDFs, and support basic lifecycle states.

## Current codebase reality

- PDF generation exists via QuestPDF: [src/Services/QuestPdfGeneratorService.cs](../../src/Services/QuestPdfGeneratorService.cs)
- Quote PDFs exist (multiple templates) and voucher PDFs exist.
- No invoice entity, no invoice numbering, no UI.

## Scope

### In

- Booking-anchored invoices (recommended)
- PDF download
- Basic statuses: Draft → Issued → Paid/PartPaid (derived from payments)

### Out

- Tax/VAT complexity by jurisdiction (MVP can be “VAT line optional”)
- Full credit note workflow (can be a follow-up)

## Data model

### Entity: `Invoice`

- `Id`
- `BookingId` (FK)
- `InvoiceNumber` (unique)
- `Type` (Proforma/Deposit/Balance/Full/CreditNote)
- `Status` (Draft/Issued/Voided)
- `IssueDate`, `DueDate`
- `CurrencyCode`
- `Subtotal`, `TaxAmount`, `Total`
- `Notes`
- `CreatedAt`, `CreatedByUserId`

### Entity: `InvoiceLine`

- `Id`
- `InvoiceId` (FK)
- `Description`
- `Quantity`
- `UnitPrice`
- `LineTotal`
- Optional: `BookingItemId` (for traceability)

Indexes:

- `Invoice(InvoiceNumber)` unique
- `Invoice(BookingId, IssueDate)`

## Services

- `IInvoiceNumberingService`
  - Preview next invoice number
  - Allocate on issue
- `IInvoiceService`
  - Create from booking (build line items from booking items)
  - Issue/void
  - Get PDF bytes

## Endpoints

Booking-centric UI endpoints:

- `POST /Invoice/CreateFromBooking` (or `POST /Booking/CreateInvoice`)
- `POST /Invoice/Issue`
- `GET /Invoice/Download?id=...`
- `GET /Invoice/ListForBooking?bookingId=...` (partial)

## UI/UX

On booking details:

- “Invoices” section
- List invoices (number, status, total, due date)
- Actions: Create, Download, Issue, Void

Stable ids:

- `booking-invoices`

## Swap.Htmx

Event: `invoice.changed` refreshes:

- `booking-invoices`
- booking header totals (if you show invoiced vs paid)

## Tests

- Invoice totals from booking items
- Number allocation uniqueness
- PDF generation returns bytes

## Acceptance criteria

- User can create and download an invoice PDF for a booking.
- Invoice numbers are unique and stable.
