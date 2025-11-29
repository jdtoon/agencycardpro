using Swap.Htmx;
using Swap.Htmx.Events;

namespace AgencyCardPro.Modules.Branding.Events;

/// <summary>
/// Event handlers for Branding module events - configures toast notifications.
/// </summary>
public class BrandingEventConfig : ISwapEventConfiguration
{
    public void Configure(SwapEventBusOptions events)
    {
        events.When(BrandingEvents.Agency.Updated)
              .SuccessToast("Agency settings saved");
    }
}
