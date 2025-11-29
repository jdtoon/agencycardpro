using Swap.Htmx;
using Swap.Htmx.Events;

namespace AgencyCardPro.Modules.Inventory.Events;

public class InventoryEventConfig : ISwapEventConfiguration
{
    public void Configure(SwapEventBusOptions events)
    {
        events.When(InventoryEvents.Item.Created)
              .AlsoTrigger(InventoryEvents.Data.Changed)
              .SuccessToast("Inventory item created successfully");

        events.When(InventoryEvents.Item.Updated)
              .AlsoTrigger(InventoryEvents.Data.Changed)
              .SuccessToast("Inventory item updated");

        events.When(InventoryEvents.Item.Deleted)
              .AlsoTrigger(InventoryEvents.Data.Changed)
              .SuccessToast("Inventory item deleted");
    }
}
