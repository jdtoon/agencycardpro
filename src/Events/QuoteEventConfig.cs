using Swap.Htmx;
using Swap.Htmx.Events;

namespace AgencyCardPro.Events;

/// <summary>
/// Event handlers for Quote-related events.
/// </summary>
public class QuoteEventConfig : ISwapEventConfiguration
{
    public void Configure(SwapEventBusOptions events)
    {
        // Quote Created - show success toast
        events.When(AppEvents.Quote.Created)
              .SuccessToast("Quote created successfully");

        // Quote Updated - show success toast
        events.When(AppEvents.Quote.Updated)
              .SuccessToast("Quote saved");

        // Quote Deleted - show success toast
        events.When(AppEvents.Quote.Deleted)
              .SuccessToast("Quote deleted");

        // Quote Downloaded - show success toast
        events.When(AppEvents.Quote.Downloaded)
              .SuccessToast("PDF generated!");

        // Preview Updated - no toast needed, visual feedback is the preview itself
        events.When(AppEvents.Quote.Preview.Updated);
        
        // Rate Cards Changed in quote builder
        events.When(AppEvents.Quote.Ratecards.Changed);
    }
}
