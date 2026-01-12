# Workflows (Actual)

This is a description of what the UI supports today (based on code).

## Quotes → Booking

- Quote list and builder exist.
- A quote can be converted into a booking.

Entry points:

- Quote UI endpoints: [src/Modules/Quotes/Controllers/QuoteController.cs](../../src/Modules/Quotes/Controllers/QuoteController.cs)
- Booking conversion endpoint: [src/Modules/Bookings/Controllers/BookingController.cs](../../src/Modules/Bookings/Controllers/BookingController.cs)

## Supplier confirmation workflow

- Booking items carry supplier status.
- UI triggers status changes and refreshes booking header + items.

Entry points:

- Booking endpoints: [src/Modules/Bookings/Controllers/BookingController.cs](../../src/Modules/Bookings/Controllers/BookingController.cs)
- Booking event orchestration: [src/Modules/Bookings/Events/BookingEventConfig.cs](../../src/Modules/Bookings/Events/BookingEventConfig.cs)

## Vouchers

- Voucher generation and sending exist at booking-item level.

Entry points:

- Voucher PDF: [src/Modules/Bookings/Services/BookingVoucherPdfService.cs](../../src/Modules/Bookings/Services/BookingVoucherPdfService.cs)
- Voucher endpoints: [src/Modules/Bookings/Controllers/BookingController.cs](../../src/Modules/Bookings/Controllers/BookingController.cs)

## Admin & master data

- Settings module manages shared master data (room types, meal plans, currencies, destinations, suppliers).
- Uses Swap events to refresh list partials.

Entry points:

- Settings controller: [src/Modules/Settings/Controllers/SettingsController.cs](../../src/Modules/Settings/Controllers/SettingsController.cs)
- Settings events: [src/Modules/Settings/Events/SettingsEvents.cs](../../src/Modules/Settings/Events/SettingsEvents.cs)
