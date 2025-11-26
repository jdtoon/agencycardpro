using AgencyCardPro.Data;
using AgencyCardPro.Data.Entities;
using AgencyCardPro.Events;
using AgencyCardPro.Models;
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
    public async Task<IActionResult> Index(int page = 1, int pageSize = 10, InventoryType? type = null, string? search = null)
    {
        var query = _context.InventoryItems.AsQueryable();

        if (type.HasValue)
        {
            query = query.Where(x => x.Type == type.Value);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.ToLower();
            query = query.Where(x => x.Name.ToLower().Contains(term) || (x.Supplier != null && x.Supplier.ToLower().Contains(term)));
        }

        // Ensure valid page size
        if (pageSize < 5) pageSize = 5;
        if (pageSize > 50) pageSize = 50;

        var items = await PaginatedList<InventoryItem>.CreateAsync(
            query.OrderByDescending(x => x.Id), page, pageSize);

        var filterModel = new InventoryFilterModel 
        { 
            Type = type, 
            Search = search, 
            PageSize = pageSize 
        };

        // Only perform partial updates if specifically targeting the grid
        // Otherwise (e.g. sidebar navigation), return the full Index view
        if (Request.Headers["HX-Target"] == "inventory-grid")
        {
            return SwapResponse()
                .WithView("_InventoryGrid", items)
                .WithTrigger(AppEvents.Inventory.State.Changed)
                .Build();
        }
            
        ViewData["FilterModel"] = filterModel;
        return SwapView(items);
    }

    [HttpGet]
    public IActionResult Search(InventoryType? type = null, string? search = null, int pageSize = 10)
    {
        var model = new InventoryFilterModel 
        { 
            Type = type, 
            Search = search, 
            PageSize = pageSize 
        };
        return PartialView("_InventorySearch", model);
    }

    [HttpGet]
    public IActionResult Tabs(InventoryType? type = null, string? search = null, int pageSize = 10)
    {
        var model = new InventoryFilterModel 
        { 
            Type = type, 
            Search = search, 
            PageSize = pageSize 
        };
        return PartialView("_InventoryTabs", model);
    }

    [HttpGet]
    public async Task<IActionResult> Pagination(int page = 1, int pageSize = 10, InventoryType? type = null, string? search = null)
    {
        var query = _context.InventoryItems.AsQueryable();

        if (type.HasValue)
        {
            query = query.Where(x => x.Type == type.Value);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.ToLower();
            query = query.Where(x => x.Name.ToLower().Contains(term) || (x.Supplier != null && x.Supplier.ToLower().Contains(term)));
        }

        var items = await PaginatedList<InventoryItem>.CreateAsync(
            query.OrderByDescending(x => x.Id), page, pageSize);
            
        ViewData["FilterModel"] = new InventoryFilterModel 
        { 
            Type = type, 
            Search = search, 
            PageSize = pageSize 
        };

        return PartialView("_InventoryPagination", items);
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
