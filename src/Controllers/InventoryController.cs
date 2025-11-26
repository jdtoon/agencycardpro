using AgencyCardPro.Data;
using AgencyCardPro.Data.Entities;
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
    public async Task<IActionResult> Index()
    {
        var items = await _context.InventoryItems.ToListAsync();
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

        var items = await _context.InventoryItems.ToListAsync();

        return SwapResponse()
            .WithView("Index", items) // Refresh the whole list for now, or we could append
            .WithSuccessToast("Item added successfully!")
            .Build();
    }
}
