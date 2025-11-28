using Swap.Htmx;
using Swap.Htmx.Events;

namespace AgencyCardPro.Events;

public class InventoryEventConfig : ISwapEventConfiguration
{
    public void Configure(SwapEventBusOptions events)
    {
        events.When(AppEvents.Inventory.Item.Created)
              .AlsoTrigger(AppEvents.Inventory.Data.Changed)
              .SuccessToast("Inventory item created successfully");

        events.When(AppEvents.Inventory.Item.Updated)
              .AlsoTrigger(AppEvents.Inventory.Data.Changed)
              .SuccessToast("Inventory item updated");

        events.When(AppEvents.Inventory.Item.Deleted)
              .AlsoTrigger(AppEvents.Inventory.Data.Changed)
              .SuccessToast("Inventory item deleted");
    }
}
