using Swap.Htmx;
using Swap.Htmx.Events;

namespace AgencyCardPro.Events;

public class RateCardEventConfig : ISwapEventConfiguration
{
    public void Configure(SwapEventBusOptions events)
    {
        events.When(AppEvents.Ratecard.Created)
              .AlsoTrigger(AppEvents.Ratecard.Data.Changed)
              .SuccessToast("Rate card created successfully");

        events.When(AppEvents.Ratecard.Updated)
              .AlsoTrigger(AppEvents.Ratecard.Data.Changed)
              .SuccessToast("Rate card updated");

        events.When(AppEvents.Ratecard.Deleted)
              .AlsoTrigger(AppEvents.Ratecard.Data.Changed)
              .SuccessToast("Rate card deleted");

        events.When(AppEvents.Ratecard.Activated)
              .AlsoTrigger(AppEvents.Ratecard.Data.Changed)
              .SuccessToast("Rate card activated");

        events.When(AppEvents.Ratecard.Archived)
              .AlsoTrigger(AppEvents.Ratecard.Data.Changed)
              .SuccessToast("Rate card archived");

        events.When(AppEvents.Ratecard.Season.Added)
              .SuccessToast("Season created successfully");

        events.When(AppEvents.Ratecard.Season.Updated)
              .SuccessToast("Season updated");

        events.When(AppEvents.Ratecard.Season.Deleted)
              .SuccessToast("Season deleted");

        // Rate changes don't show toast - too frequent
        events.When(AppEvents.Ratecard.Rate.Changed);
    }
}
