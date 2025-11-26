using Swap.Htmx.Attributes;
using Swap.Htmx.Events;

namespace AgencyCardPro.Events;

[SwapEventSource]
public static partial class AppEvents
{
    public const string Inventory_Item_Created = "inventory.item.created";
    public const string User_Clicked = "user.clicked";
}
