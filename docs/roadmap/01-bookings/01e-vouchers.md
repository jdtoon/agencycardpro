# Phase 1E — Voucher Generation + Sending

**Status:** ✅ Done

## Goal

Generate a service voucher PDF per booking item and send it to the supplier.

## Codebase Reality

- Fields + numbering: `BookingItem.VoucherGenerated`, `VoucherGeneratedAt`, `VoucherNumber`
- Migration: `src/Migrations/20251219072900_AddBookingItemVoucherGenerationFields.cs`
- Service:
  - `BookingService.GenerateVoucherAsync`
  - `BookingService.GetVoucherPdfAsync`
  - `BookingService.SendVoucherAsync`
- PDF: `src/Modules/Bookings/Services/BookingVoucherPdfService.cs`
- Controller:
  - `BookingController.GenerateVoucher`
  - `BookingController.VoucherPreview`
  - `BookingController.SendVoucher`

## Acceptance Criteria (Met)

- Voucher can be generated only after supplier confirmation.
- Voucher email includes PDF attachment.
