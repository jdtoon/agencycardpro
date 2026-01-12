# Phase 9 — WhatsApp Integration (BYOK)

**Status:** ⬜ Planned

## Goal / user value

Send quick, templated messages without turning the app into a messaging platform.

## Current codebase reality

- Email flows exist; no messaging integration exists.
- CSP currently allows inline scripts/styles; keep WhatsApp integration simple (link-based).

## Scope

### In

- Click-to-chat deep links (no credentials stored)
- Templated message composition (server-side, locked templates for now)

### Out

- WhatsApp Business API integration (BYOK can be a separate later doc)
- Message logging/delivery status

## Design

Template set (start small):

- Booking confirmation to client
- Supplier request / reminder
- Payment reminder

## Implementation plan (testable increments)

### 9.1 Template rendering

- Add a small template service that takes a booking/client context and returns message text.
- Ensure output is URL-encoded for deep link usage.

### 9.2 UI entry points

- Add “WhatsApp” button(s) on:
  - booking details (client message)
  - booking item rows (supplier message)

### 9.3 Deep link behavior

- Use `https://wa.me/<number>?text=<encoded>`
- Also support `https://web.whatsapp.com/send?phone=...&text=...`

## Tests

- Template output contains required values
- URL encoding correctness

## Acceptance criteria

- User can click a button and WhatsApp opens with a prefilled message.
