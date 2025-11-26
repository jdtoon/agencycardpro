using AgencyCardPro.Data;
using AgencyCardPro.Data.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Swap.Htmx;

using AgencyCardPro.Services;

namespace AgencyCardPro.Controllers;

public class QuoteController : SwapController
{
    private readonly AppDbContext _context;
    private readonly BrowserService _browserService;
    private readonly ViewRenderService _viewRenderService;

    public QuoteController(AppDbContext context, BrowserService browserService, ViewRenderService viewRenderService)
    {
        _context = context;
        _browserService = browserService;
        _viewRenderService = viewRenderService;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var quotes = await _context.Quotes.OrderByDescending(x => x.CreatedAt).ToListAsync();
        return SwapView(quotes);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var quote = new Quote { ClientName = "" };
        quote.LineItems.Add(new QuoteLineItem { Description = "" });
        
        ViewBag.InventoryItems = await _context.InventoryItems.ToListAsync();
        
        return SwapView("Builder", quote);
    }
    
    [HttpGet]
    public async Task<IActionResult> AddLineItem()
    {
        ViewBag.InventoryItems = await _context.InventoryItems.ToListAsync();
        
        // We need a way to index the collection for binding, but for now let's just return a partial
        // The client-side might need to handle the index or we use a GUID/Index helper
        // For simplicity, we'll use a helper in the view or just append
        
        return SwapView("_QuoteLineItem", new QuoteLineItem { Description = "" });
    }
    
    [HttpPost]
    public async Task<IActionResult> Save(Quote quote)
    {
        // Re-populate for validation failure
        ViewBag.InventoryItems = await _context.InventoryItems.ToListAsync();

        if (!ModelState.IsValid)
        {
             return SwapResponse()
                .WithView("Builder", quote)
                .WithErrorToast("Please fix errors")
                .Build();
        }
        
        _context.Quotes.Add(quote);
        await _context.SaveChangesAsync();
        
        return SwapResponse()
            .WithSuccessToast("Quote saved!")
            .WithTrigger("quote-saved")
            .Build();
    }

    [HttpGet]
    public async Task<IActionResult> DownloadPdf(int id)
    {
        var quote = await _context.Quotes
            .Include(q => q.LineItems)
            .ThenInclude(li => li.InventoryItem)
            .FirstOrDefaultAsync(q => q.Id == id);

        if (quote == null) return NotFound();

        var html = await _viewRenderService.RenderToStringAsync("PdfTemplate", quote);
        var pdfBytes = await _browserService.GeneratePdfAsync(html);

        return File(pdfBytes, "application/pdf", $"Quote-{quote.Id}.pdf");
    }
}
