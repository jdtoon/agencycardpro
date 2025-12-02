using Swap.Htmx.Attributes;

namespace AgencyCardPro.Modules.Clients.Events;

/// <summary>
/// Type-safe event constants for Clients module.
/// </summary>
[SwapEventSource]
public static partial class ClientEvents
{
    public const string Client_Created = "client.created";
    public const string Client_Updated = "client.updated";
    public const string Client_Deleted = "client.deleted";
    public const string Client_Selected = "client.selected";
}
