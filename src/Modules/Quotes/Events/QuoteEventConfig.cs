using Swap.Htmx;
using Swap.Htmx.Events;

namespace AgencyCardPro.Modules.Quotes.Events;

/// <summary>
/// Event handlers for Quote-related events.
/// </summary>
public class QuoteEventConfig : ISwapEventConfiguration
{
    public void Configure(SwapEventBusOptions events)
    {
        // Quote Created - show success toast
        events.When(QuoteEvents.Quote.Created)
              .SuccessToast("Quote created successfully");

        // Quote Updated - show success toast
        events.When(QuoteEvents.Quote.Updated)
              .SuccessToast("Quote saved");

        // Quote Deleted - show success toast
        events.When(QuoteEvents.Quote.Deleted)
              .SuccessToast("Quote deleted");

        // Quote Downloaded - show success toast
        events.When(QuoteEvents.Quote.Downloaded)
              .SuccessToast("PDF generated!");

        // Preview Updated - no toast needed, visual feedback is the preview itself
        events.When(QuoteEvents.Quote.Preview.Updated);
        
        // Rate Cards Changed in quote builder
        events.When(QuoteEvents.Quote.Ratecards.Changed);
        
        // Version Created - no additional action needed
        events.When(QuoteEvents.Quote.Version.Created);
        
        // Version Restored - modal refresh handled by controller returning partial view
        events.When(QuoteEvents.Quote.Version.Restored);
    }
}
