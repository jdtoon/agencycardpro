using Swap.Htmx.Attributes;

namespace AgencyCardPro.Modules.WhatsApp.Events;

[SwapEventSource]
public static partial class WhatsAppEvents
{
    public const string DeepLink_Generated = "whatsapp.deeplinkgenerated";
}
