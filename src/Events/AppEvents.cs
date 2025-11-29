using Swap.Htmx.Attributes;

namespace AgencyCardPro.Events;

[SwapEventSource]
public static partial class AppEvents
{
    // Inventory Events
    public const string Inventory_Item_Created = "inventory.item.created";
    public const string Inventory_Item_Updated = "inventory.item.updated";
    public const string Inventory_Item_Deleted = "inventory.item.deleted";
    public const string Inventory_Filters_Updated = "inventory.filters.updated";
    public const string Inventory_Data_Changed = "inventory.data.changed";
    public const string Inventory_State_Changed = "inventory.state.changed";
    
    // Rate Card Events
    public const string Ratecard_Created = "ratecard.created";
    public const string Ratecard_Updated = "ratecard.updated";
    public const string Ratecard_Deleted = "ratecard.deleted";
    public const string Ratecard_Activated = "ratecard.activated";
    public const string Ratecard_Archived = "ratecard.archived";
    public const string Ratecard_Season_Added = "ratecard.season.added";
    public const string Ratecard_Season_Updated = "ratecard.season.updated";
    public const string Ratecard_Season_Deleted = "ratecard.season.deleted";
    public const string Ratecard_Rate_Changed = "ratecard.rate.changed";
    public const string Ratecard_Data_Changed = "ratecard.data.changed";
    
    // Quote Events
    public const string Quote_Created = "quote.created";
    public const string Quote_Updated = "quote.updated";
    public const string Quote_Deleted = "quote.deleted";
    public const string Quote_Downloaded = "quote.downloaded";
    public const string Quote_Preview_Updated = "quote.preview.updated";
    public const string Quote_Ratecards_Changed = "quote.ratecards.changed";
    public const string Quote_State_Changed = "quote.state.changed";
    
    // Legacy
    public const string User_Clicked = "user.clicked";
}
