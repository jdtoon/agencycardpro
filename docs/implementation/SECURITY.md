# Security & Permissions (Actual)

## Authentication

- Controllers that require auth use `[Authorize]`.
- Example: [src/Modules/Bookings/Controllers/BookingController.cs](../../src/Modules/Bookings/Controllers/BookingController.cs)

## Authorization (permissions)

The app uses custom attributes for permissions/features:

- `RequirePermissionAttribute`: [src/Infrastructure/RequirePermissionAttribute.cs](../../src/Infrastructure/RequirePermissionAttribute.cs)
- `RequireFeatureAttribute`: [src/Infrastructure/RequireFeatureAttribute.cs](../../src/Infrastructure/RequireFeatureAttribute.cs)

Example usage:

- Settings is admin-only: [src/Modules/Settings/Controllers/SettingsController.cs](../../src/Modules/Settings/Controllers/SettingsController.cs)

## CSRF

- MVC config adds `AutoValidateAntiforgeryTokenAttribute` globally.
- See: [src/Infrastructure/MvcExtensions.cs](../../src/Infrastructure/MvcExtensions.cs)

Implication:

- Any HTMX POST needs the anti-forgery token included (usually via Razor form helpers).

## Security middleware

- Security headers + CSP are set in [src/Infrastructure/SecurityMiddleware.cs](../../src/Infrastructure/SecurityMiddleware.cs).
- There’s explicit recovery handling for corrupted auth cookies (Data Protection key mismatch).

## Rate limiting

Rate limiting is enabled with named policies:

- general: 100/min
- auth: 10/min
- pdf: 20/min

See: [src/Infrastructure/ServiceCollectionExtensions.cs](../../src/Infrastructure/ServiceCollectionExtensions.cs)
