# Phase 5 — Rooming Lists

**Status:** ✅ Complete (Jan 2026)

## Goal / user value

Store guest details and room allocations for group bookings and make it easy to export/share with suppliers.

## Current codebase reality

- Booking has only a lead guest field today.
- Booking items already have date ranges (useful for hotel allocations).

## Scope

### In

- Manual rooming list CRUD on a booking
- Simple CSV export (MVP)

### Out

- Excel import with mapping UI (later)
- Supplier-specific rooming list formats

## Data model

Decision (MVP): one rooming list per booking.

Add a booking-owned table.

### Entity: `RoomingListEntry`

Suggested fields:

- `Id`
- `BookingId` (FK)
- `SortOrder` (for stable ordering)
- `Title` / `FirstName` / `LastName`
- `GuestType` (Adult/Child/Infant/Leader/FOC)
- Optional travel/admin:
  - `Nationality`, `PassportNumber`, `DateOfBirth`
- Room allocation:
  - `RoomLabel` (e.g. `"Room 1"`)
  - `RoomType` (string)
  - `ShareWith` (string)
- Notes (dietary/special requests)

Indexes:

- `(BookingId, SortOrder)`

## Services

- `IRoomingListService`
  - CRUD entries
  - `ExportCsvAsync(bookingId)`

## Endpoints

Add booking-screen partial endpoints:

- `GET /Booking/RoomingList?bookingId=...` (partial)
- `POST /Booking/AddRoomingListEntry`
- `POST /Booking/UpdateRoomingListEntry`
- `POST /Booking/DeleteRoomingListEntry`
- `GET /Booking/RoomingListCsv?bookingId=...`

## UI/UX

Booking details gets a “Rooming List” section:

- Stable id: `booking-rooming-list`
- Inline table with add/edit (modal is optional)
- Export CSV button

## Swap.Htmx

Event: `booking.roominglist.changed` refreshes:

- `booking-rooming-list`

## Tests

- CRUD ordering
- CSV export contains all entries

## Acceptance criteria

- User can add/edit/delete guest entries.
- CSV export matches what’s shown.
