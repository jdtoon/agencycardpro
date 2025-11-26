using Swap.Htmx.Attributes;
using Swap.Htmx.Events;

namespace AgencyCardPro.Events;

[SwapEventSource]
public static partial class AppEvents
{
    public const string Inventory_Item_Created = "inventory.item.created";
    public const string Inventory_Item_Updated = "inventory.item.updated";
    public const string Inventory_Item_Deleted = "inventory.item.deleted";
    public const string Inventory_Filters_Updated = "inventory.filters.updated";
    public const string Inventory_Data_Changed = "inventory.data.changed";
    public const string Inventory_State_Changed = "inventory.state.changed";
    public const string User_Clicked = "user.clicked";
}
