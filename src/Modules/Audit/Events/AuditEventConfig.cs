using Swap.Htmx;
using Swap.Htmx.Events;

namespace AgencyCardPro.Modules.Audit.Events;

/// <summary>
/// Event handlers for Audit module events.
/// </summary>
public class AuditEventConfig : ISwapEventConfiguration
{
    public void Configure(SwapEventBusOptions events)
    {
        // Audit list doesn't need toast notifications - just UI updates
    }
}
