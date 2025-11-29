using Swap.Htmx.Attributes;

namespace AgencyCardPro.Events;

[SwapEventSource]
public static partial class AppEvents
{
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
