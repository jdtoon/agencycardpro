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
    public async Task<IActionResult> Index(int page = 1, InventoryType? type = null, string? search = null)
    {
        var query = _context.InventoryItems.AsQueryable();

        if (type.HasValue)
        {
            query = query.Where(x => x.Type == type.Value);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(x => x.Name.Contains(search) || (x.Supplier != null && x.Supplier.Contains(search)));
        }

        int pageSize = 10;
        var items = await PaginatedList<InventoryItem>.CreateAsync(
            query.OrderByDescending(x => x.Id), page, pageSize);

        ViewData["CurrentType"] = type;
        ViewData["CurrentSearch"] = search;

        // Only perform partial updates if specifically targeting the grid
        // Otherwise (e.g. sidebar navigation), return the full Index view
        if (Request.Headers["HX-Target"] == "inventory-grid")
        {
            return SwapResponse()
                .WithView("_InventoryGrid", items)
                .AlsoUpdate("inventory-filters", "_InventoryFilters")
                .Build();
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
