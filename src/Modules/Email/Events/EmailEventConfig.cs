using Swap.Htmx;
using Swap.Htmx.Events;

namespace AgencyCardPro.Modules.Email.Events;

/// <summary>
/// Event handlers for Email-related events.
/// </summary>
public class EmailEventConfig : ISwapEventConfiguration
{
    public void Configure(SwapEventBusOptions events)
    {
        events.When(EmailEvents.Email.Sent)
              .SuccessToast("Email sent successfully");

        events.When(EmailEvents.Email.Failed)
              .ErrorToast("Failed to send email");

        events.When(EmailEvents.Email.History.Refreshed);
    }
}
