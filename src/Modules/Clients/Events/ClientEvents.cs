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
    
    /// <summary>
    /// Client-side event for quick create modal - triggers JS handler in Quote Builder
    /// to auto-select the newly created client. Uses camelCase for JS compatibility.
    /// The generator converts the value "clientCreated" to EventKey named ClientCreated.
    /// </summary>
    public const string QuoteBuilderClientCreated = "clientCreated";
}
