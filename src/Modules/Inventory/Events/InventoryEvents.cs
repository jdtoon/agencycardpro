using Swap.Htmx.Attributes;

namespace AgencyCardPro.Modules.Inventory.Events;

[SwapEventSource]
public static partial class InventoryEvents
{
    // Item lifecycle events
    public const string Item_Created = "item.created";
    public const string Item_Updated = "item.updated";
    public const string Item_Deleted = "item.deleted";
    
    // State change events (for refresh triggers)
    public const string Filters_Updated = "filters.updated";
    public const string Data_Changed = "data.changed";
    public const string State_Changed = "state.changed";
}
