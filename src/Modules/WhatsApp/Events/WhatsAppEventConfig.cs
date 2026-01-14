using Swap.Htmx;
using Swap.Htmx.Events;

namespace AgencyCardPro.Modules.WhatsApp.Events;

/// <summary>
/// Event configuration for WhatsApp deep link generation.
/// </summary>
public class WhatsAppEventConfig : ISwapEventConfiguration
{
    public void Configure(SwapEventBusOptions events)
    {
        // No automatic refreshes needed for deep link generation
        // Links open in a new tab/window, so no UI updates required
    }
}
