using Swap.Htmx.Attributes;

namespace AgencyCardPro.Modules.Quotes.Events;

/// <summary>
/// Type-safe event constants for Quotes module.
/// Uses prefixed event names that generate nested classes.
/// </summary>
[SwapEventSource]
public static partial class QuoteEvents
{
    // Quote lifecycle events
    public const string Quote_Created = "quote.created";
    public const string Quote_Updated = "quote.updated";
    public const string Quote_Deleted = "quote.deleted";
    public const string Quote_Downloaded = "quote.downloaded";
    
    // Builder events
    public const string Quote_Preview_Updated = "quote.preview.updated";
    public const string Quote_Ratecards_Changed = "quote.ratecards.changed";
    public const string Quote_Ratecards_Reordered = "quote.ratecards.reordered";
    public const string Quote_State_Changed = "quote.state.changed";
    public const string Quote_Selection_Changed = "quote.selection.changed";
    
    // Version events (Sprint 9)
    public const string Quote_Version_Created = "quote.version.created";
    public const string Quote_Version_Restored = "quote.version.restored";
}
