using Swap.Htmx.Attributes;

namespace AgencyCardPro.Modules.Audit.Events;

/// <summary>
/// Event constants for the Audit module.
/// </summary>
[SwapEventSource]
public static partial class AuditEvents
{
    public const string Audit_List_Refreshed = "audit.list.refreshed";
    public const string Audit_Filters_Changed = "audit.filters.changed";
}
