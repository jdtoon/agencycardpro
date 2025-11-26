using AgencyCardPro.Data;
using AgencyCardPro.Events;
using Microsoft.EntityFrameworkCore;
using Swap.Htmx;
using Swap.Htmx.Events;

namespace AgencyCardPro.Events;

public class InventoryEventConfig : ISwapEventConfiguration
{
    public void Configure(SwapEventBusOptions events)
    {
        events.When(AppEvents.Inventory.Item.Created)
              .AlsoTrigger(AppEvents.Inventory.Data.Changed)
              .SuccessToast("Item added successfully!");
    }
}
