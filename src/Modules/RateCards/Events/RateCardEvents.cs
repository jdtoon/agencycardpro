using Swap.Htmx.Attributes;

namespace AgencyCardPro.Modules.RateCards.Events;

/// <summary>
/// Type-safe event constants for RateCards module.
/// Uses prefixed event names that generate nested classes.
/// </summary>
[SwapEventSource]
public static partial class RateCardEvents
{
    // RateCard lifecycle events
    public const string Ratecard_Created = "ratecard.created";
    public const string Ratecard_Updated = "ratecard.updated";
    public const string Ratecard_Deleted = "ratecard.deleted";
    public const string Ratecard_Activated = "ratecard.activated";
    public const string Ratecard_Archived = "ratecard.archived";
    
    // Season events
    public const string Ratecard_Season_Added = "ratecard.season.added";
    public const string Ratecard_Season_Updated = "ratecard.season.updated";
    public const string Ratecard_Season_Deleted = "ratecard.season.deleted";
    
    // Rate change events
    public const string Ratecard_Rate_Changed = "ratecard.rate.changed";
    
    // Data changed (aggregate event)
    public const string Ratecard_Data_Changed = "ratecard.data.changed";
}
