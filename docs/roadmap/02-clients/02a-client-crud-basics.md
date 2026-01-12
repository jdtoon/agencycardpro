# Phase 2A — Clients (Basic CRUD)

**Status:** ✅ Done

## Goal

Maintain a basic client/contact list and allow linking clients to quotes.

## Codebase Reality

- Module: `src/Modules/Clients/*`
- Entity: `src/Modules/Clients/Entities/Client.cs`
- CRUD UI: `src/Modules/Clients/Views/*`
- Controller: `src/Modules/Clients/Controllers/ClientController.cs`
- Service: `src/Modules/Clients/Services/ClientService.cs`
- Swap.Htmx refresh: `src/Modules/Clients/Events/ClientEventConfig.cs`

## Notes

This is **not** the B2B company-account model yet; it’s a basic contact model.

## Acceptance Criteria (Met)

- Create/edit/delete clients.
- Search/filter clients.
- Select clients in quote builder.
