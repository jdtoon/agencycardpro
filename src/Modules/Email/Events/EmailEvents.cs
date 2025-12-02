using Swap.Htmx.Attributes;

namespace AgencyCardPro.Modules.Email.Events;

/// <summary>
/// Type-safe event constants for Email module.
/// </summary>
[SwapEventSource]
public static partial class EmailEvents
{
    public const string Email_Sent = "email.sent";
    public const string Email_Failed = "email.failed";
    public const string Email_History_Refreshed = "email.history.refreshed";
}
