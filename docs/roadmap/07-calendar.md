# Phase 7 — Operations Calendar

**Status:** ✅ Complete

## Goal / user value

One screen that answers: “What’s happening today?” (check-ins, activities, transfers) derived from booking items.

## Current codebase reality

- Booking items already have `ServiceDate` and optional `EndDate`.
- Bookings have travel date range.
- No calendar module exists.

## Scope

### In

- Day view + list view first
- Filter by date; service type is the primary grouping. Supplier and other filters can be added.

### Out

- Full month grid (can come later)
- iCal export (later)

## Data model

No new tables required (derived view).

Define a view model:

- `OperationsDayDto`
  - Date
  - List of “operations items” derived from booking items and their service types

## Services

- `IOperationsCalendarService`
  - `GetDayAsync(date)`
  - `GetRangeAsync(start, end)`

Queries should be optimized around:

- Booking items with `ServiceDate` in range
- Hotel stays where `ServiceDate <= date <= EndDate`

## Endpoints

- `GET /Calendar` (default to today)
- `GET /Calendar/Day?date=YYYY-MM-DD` (partial)
- `GET /Calendar/List?start=...&end=...` (partial)

## UI/UX

MVP screens:

- Day view: grouped by category (hotel, transfer, activity)
- List view: date-range list of items

## Swap.Htmx

- Date navigation triggers partial refresh of the day panel.
- Use stable ids:
  - `ops-day`
  - `ops-list`

## Tests

- Date-range inclusion rules (end dates)
- Service type grouping

## Acceptance criteria

- User can load a day and see all booking items relevant to that day.
- Hotel stays show **check-in day only** by default (expand to show full range later).
