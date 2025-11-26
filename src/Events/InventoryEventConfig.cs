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
              .RefreshPartial("inventory-grid", "_InventoryGrid", ctx => 
              {
                  var db = ctx.RequestServices.GetRequiredService<AppDbContext>();
                  
                  // Re-fetch the first page
                  var count = db.InventoryItems.Count();
                  var items = db.InventoryItems
                      .OrderByDescending(x => x.Id)
                      .Take(10)
                      .ToList();
                      
                  return new PaginatedList<AgencyCardPro.Data.Entities.InventoryItem>(items, count, 1, 10);
              })
              .RefreshPartial("inventory-pagination", "_InventoryPagination", ctx => 
              {
                  var db = ctx.RequestServices.GetRequiredService<AppDbContext>();
                  
                  // Re-fetch the first page
                  var count = db.InventoryItems.Count();
                  var items = db.InventoryItems
                      .OrderByDescending(x => x.Id)
                      .Take(10)
                      .ToList();
                      
                  return new PaginatedList<AgencyCardPro.Data.Entities.InventoryItem>(items, count, 1, 10);
              })
              .SuccessToast("Item added successfully!");
    }
}
