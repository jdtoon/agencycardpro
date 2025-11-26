using AgencyCardPro.Data;
using AgencyCardPro.Data.Entities;
using AgencyCardPro.Events;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Swap.Htmx;

namespace AgencyCardPro.Controllers;

public class InventoryController : SwapController
{
    private readonly AppDbContext _context;

    public InventoryController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> Index(int page = 1)
    {
        int pageSize = 10;
        var items = await PaginatedList<InventoryItem>.CreateAsync(
            _context.InventoryItems.OrderByDescending(x => x.Id), page, pageSize);

        if (Request.Headers["HX-Target"] == "inventory-grid")
        {
            return PartialView("_InventoryGrid", items);
        }
            
        return SwapView(items);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return SwapView("_CreateModal");
    }

    [HttpPost]
    public async Task<IActionResult> Create(InventoryItem item)
    {
        if (!ModelState.IsValid)
        {
            return SwapResponse()
                .WithView("_CreateModal", item)
                .WithErrorToast("Please fix the errors.")
                .Build();
        }

        _context.InventoryItems.Add(item);
        await _context.SaveChangesAsync();

        // Use the event system to trigger the update
        // The configuration in InventoryEventConfig will handle the partial refresh
        return SwapEvent(AppEvents.Inventory.Item.Created).Build();
    }
}
