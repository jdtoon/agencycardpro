# Phase 2C — Multiple Contacts per Client

**Status:** ✅ Done (Jan 2026)

## Goal

Allow multiple contacts per company account, with flags for quote/invoice recipients.

## Technical Plan

- Entities:
  - Add `ClientContact` entity with FK to `Client`.
  - Add `IsPrimary`, and communication preference flags.
- Data access:
  - Update client details view-model to include contacts.
- UI:
  - Client details modal shows contact list.
  - Add "Add/Edit contact" modal.
- Swap.Htmx:
  - New events for contact created/updated/deleted that refresh contacts list region.
- Tests:
  - Service tests for CRUD + primary contact enforcement.

## Acceptance Criteria

- ✅ A client can have multiple contacts.
- ✅ Exactly one primary contact (service-level enforcement).

## Codebase Reality

**Entities:**
- [src/Modules/Clients/Entities/ClientContact.cs](../../../src/Modules/Clients/Entities/ClientContact.cs)
  - Properties: ClientId, Name, Title, Email, Phone, IsPrimary, ReceivesQuotes, ReceivesInvoices, ReceivesBookingConfirmations, Notes
  - CreatedAt, UpdatedAt timestamps via IAuditableEntity
  - FK to Client with cascade delete
- [src/Modules/Clients/Entities/Client.cs](../../../src/Modules/Clients/Entities/Client.cs)
  - Added `public List<ClientContact> Contacts { get; set; } = new();` navigation property

**Service Layer:**
- [src/Modules/Clients/Services/ClientContactService.cs](../../../src/Modules/Clients/Services/ClientContactService.cs)
  - `IClientContactService` interface: GetByIdAsync, GetForClientAsync, GetFormDataAsync, CreateAsync, UpdateAsync, DeleteAsync
  - `ClientContactService` implementation
  - `UnmarkOtherPrimaryContactsAsync` helper enforces single primary contact per client
- [src/Modules/Clients/Services/ClientDtos.cs](../../../src/Modules/Clients/Services/ClientDtos.cs)
  - `ClientContactDto`: read-only DTO for displaying contacts
  - `ClientContactFormDto`: form DTO with validation attributes for add/edit
  - `ClientDetailsDto.Contacts` property added (List<ClientContactDto>)
- [src/Modules/Clients/Services/ClientService.cs](../../../src/Modules/Clients/Services/ClientService.cs)
  - `GetDetailsAsync` updated to include contacts (ordered by IsPrimary desc, then Name)
- [src/Modules/Clients/ClientsModule.cs](../../../src/Modules/Clients/ClientsModule.cs)
  - Registered `services.AddScoped<IClientContactService, ClientContactService>()`

**Controller:**
- [src/Modules/Clients/Controllers/ClientController.cs](../../../src/Modules/Clients/Controllers/ClientController.cs)
  - `GET Contacts(clientId)`: returns contacts list partial
  - `GET AddContact(clientId)`: returns contact add modal
  - `POST AddContact(dto)`: creates contact, triggers ContactCreated event
  - `GET EditContact(id)`: returns contact edit modal
  - `POST EditContact(id, dto)`: updates contact, triggers ContactUpdated event
  - `POST DeleteContact(id)`: deletes contact, triggers ContactDeleted event
  - All endpoints set `HttpContext.Items["clientId"]` for event handlers
  - Permission checks via `_permissions.CanManageClients()`

**Events:**
- [src/Modules/Clients/Events/ClientEvents.cs](../../../src/Modules/Clients/Events/ClientEvents.cs)
  - Added constants: `Contact_Created`, `Contact_Updated`, `Contact_Deleted`
  - Generator produces: `ClientEvents.Contact.Created`, etc.
- [src/Modules/Clients/Events/ClientEventConfig.cs](../../../src/Modules/Clients/Events/ClientEventConfig.cs)
  - Event handlers for ContactCreated/Updated/Deleted
  - Each refreshes `ClientElements.ClientContacts` partial
  - `GetClientId` helper resolves clientId from Items → Form → Query

**Views:**
- [src/Modules/Clients/Views/_ClientContacts.cshtml](../../../src/Modules/Clients/Views/_ClientContacts.cshtml)
  - Displays contacts list in table format with IsPrimary badge
  - Shows communication preferences (Q, I, B badges)
  - Edit/Delete buttons per contact with hx-get/hx-post
  - Empty state when no contacts
  - Modal container for add/edit forms
- [src/Modules/Clients/Views/_ContactModal.cshtml](../../../src/Modules/Clients/Views/_ContactModal.cshtml)
  - Modal form for add/edit contact
  - Fields: Name (required), Title, Email, Phone, IsPrimary checkbox, communication preferences, Notes
  - hx-post to AddContact or EditContact endpoint
  - Client-side validation via HTML5 attributes
- [src/Modules/Clients/Views/_ClientDetails.cshtml](../../../src/Modules/Clients/Views/_ClientDetails.cshtml)
  - Added contacts section with `<div id="client-contacts">` element
  - Loads contacts partial with `ViewData["ClientId"]` set
  - Shows empty state if no contacts
- [src/Modules/Clients/Views/ViewSources.cs](../../../src/Modules/Clients/Views/ViewSources.cs)
  - Added `Partials_ClientContacts = "_ClientContacts"`
  - Added `Partials_ContactModal = "_ContactModal"`
- [src/Modules/Clients/Views/ElementSources.cs](../../../src/Modules/Clients/Views/ElementSources.cs)
  - `ClientContacts = "client-contacts"` auto-generated from view

**Tests:**
- [tests/ClientContactServiceTests.cs](../../../tests/ClientContactServiceTests.cs)
  - 8 tests covering all CRUD operations
  - `CreateAsync_CreatesContact_WithAllFields`: verifies all properties saved
  - `CreateAsync_EnforcesSinglePrimaryContact_UnmarksExisting`: tests primary enforcement on create
  - `UpdateAsync_ChangesContactFields`: tests basic update
  - `UpdateAsync_ToIsPrimaryTrue_UnmarksOtherPrimary`: tests primary enforcement on update
  - `DeleteAsync_RemovesContact`: tests deletion
  - `GetForClientAsync_ReturnsContactsOrderedByIsPrimaryThenName`: tests ordering
  - `GetByIdAsync_ReturnsContact_WhenExists`: tests retrieval
  - `GetByIdAsync_ReturnsNull_WhenNotExists`: tests not found case
  - All 8 tests passing ✅

**Database:**
- Migration: `AddB2BClientFields` includes ClientContact table creation
- DbSet added: `DbContext.ClientContacts`
- Configuration: FK with cascade delete, indexes on ClientId and Email

**Patterns:**
- Primary contact enforcement: service-level logic in `UnmarkOtherPrimaryContactsAsync`
- Swap.Htmx event-driven refresh: ContactCreated/Updated/Deleted → refresh contacts list
- Modal-based editing: _ContactModal rendered via hx-get, submitted via hx-post
- HttpContext.Items for event data passing: controller sets clientId for event handlers
- Permission-based access: all endpoints check `CanManageClients()`
