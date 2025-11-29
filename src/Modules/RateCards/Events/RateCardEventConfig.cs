using Swap.Htmx;
using Swap.Htmx.Events;

namespace AgencyCardPro.Modules.RateCards.Events;

public class RateCardEventConfig : ISwapEventConfiguration
{
    public void Configure(SwapEventBusOptions events)
    {
        events.When(RateCardEvents.Ratecard.Created)
              .AlsoTrigger(RateCardEvents.Ratecard.Data.Changed)
              .SuccessToast("Rate card created successfully");

        events.When(RateCardEvents.Ratecard.Updated)
              .AlsoTrigger(RateCardEvents.Ratecard.Data.Changed)
              .SuccessToast("Rate card updated");

        events.When(RateCardEvents.Ratecard.Deleted)
              .AlsoTrigger(RateCardEvents.Ratecard.Data.Changed)
              .SuccessToast("Rate card deleted");

        events.When(RateCardEvents.Ratecard.Activated)
              .AlsoTrigger(RateCardEvents.Ratecard.Data.Changed)
              .SuccessToast("Rate card activated");

        events.When(RateCardEvents.Ratecard.Archived)
              .AlsoTrigger(RateCardEvents.Ratecard.Data.Changed)
              .SuccessToast("Rate card archived");

        events.When(RateCardEvents.Ratecard.Season.Added)
              .SuccessToast("Season created successfully");

        events.When(RateCardEvents.Ratecard.Season.Updated)
              .SuccessToast("Season updated");

        events.When(RateCardEvents.Ratecard.Season.Deleted)
              .SuccessToast("Season deleted");

        // Rate changes don't show toast - too frequent
        events.When(RateCardEvents.Ratecard.Rate.Changed);
    }
}
