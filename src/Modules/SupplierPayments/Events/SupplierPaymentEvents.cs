using Swap.Htmx.Attributes;

namespace AgencyCardPro.Modules.SupplierPayments.Events;

[SwapEventSource]
public static partial class SupplierPaymentEvents
{
    public const string Supplierpayment_Changed = "supplierpayment.changed";
}
