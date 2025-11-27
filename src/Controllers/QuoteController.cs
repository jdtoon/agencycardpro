using AgencyCardPro.Data;
using AgencyCardPro.Data.Entities;
using AgencyCardPro.Events;
using AgencyCardPro.ViewDtos;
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

    // ===== QUOTE LIST =====

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var quotes = await _context.Quotes
            .Include(q => q.QuoteRateCards)
                .ThenInclude(qrc => qrc.RateCard)
                    .ThenInclude(rc => rc!.InventoryItem)
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync();
        return SwapView(quotes);
    }

    // ===== QUOTE BUILDER =====

    [HttpGet]
    public async Task<IActionResult> Builder(int? id = null)
    {
        await LoadBuilderData();
        
        if (id.HasValue)
        {
            // Edit existing quote
            var quote = await _context.Quotes
                .Include(q => q.QuoteRateCards)
                .FirstOrDefaultAsync(q => q.Id == id);
                
            if (quote == null) return NotFound();
            
            // Map to config DTO
            var config = new QuoteConfigDto
            {
                RateCardIds = quote.QuoteRateCards.Select(qrc => qrc.RateCardId).ToList(),
                ClientName = quote.ClientName,
                ClientEmail = quote.ClientEmail,
                OutputCurrency = quote.OutputCurrency,
                MarkupPercentage = quote.MarkupPercentage,
                TemplateLayout = quote.TemplateLayout,
                ShowImages = quote.ShowImages,
                ShowMealPlan = quote.ShowMealPlan,
                ShowFooter = quote.ShowFooter,
                ShowRoomDescriptions = quote.ShowRoomDescriptions,
                Notes = quote.Notes
            };
            
            ViewData["QuoteId"] = quote.Id;
            ViewData["ReferenceNumber"] = quote.ReferenceNumber;
            return SwapView(config);
        }
        
        // New quote
        ViewData["ReferenceNumber"] = Quote.GenerateReference();
        return SwapView(new QuoteConfigDto());
    }
    
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        // Redirect to Builder for creating new quotes
        return RedirectToAction("Builder");
    }

    // ===== RATE CARD SELECTOR =====

    [HttpGet]
    public async Task<IActionResult> RateCardSelector(string? type = null, string? search = null, string? selectedIds = null)
    {
        var query = _context.RateCards
            .Include(r => r.InventoryItem)
                .ThenInclude(i => i!.Destination)
            .Include(r => r.DefaultMealPlan)
            .Include(r => r.Seasons)
            .Where(r => r.Status == RateCardStatus.Active)  // Only active rate cards
            .AsQueryable();

        // Filter by type
        if (!string.IsNullOrEmpty(type) && Enum.TryParse<InventoryType>(type, out var inventoryType))
        {
            query = query.Where(r => r.InventoryItem != null && r.InventoryItem.Type == inventoryType);
        }

        // Search filter
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.ToLower();
            query = query.Where(r => 
                r.Name.ToLower().Contains(term) || 
                (r.InventoryItem != null && r.InventoryItem.Name.ToLower().Contains(term)));
        }

        var rateCards = await query
            .OrderBy(r => r.InventoryItem!.Type)
            .ThenBy(r => r.InventoryItem!.Name)
            .ThenBy(r => r.Name)
            .ToListAsync();

        // Map to selector DTOs
        var items = rateCards.Select(rc => new RateCardSelectorDto
        {
            Id = rc.Id,
            Name = rc.Name,
            Status = rc.Status,
            InventoryName = rc.InventoryItem?.Name ?? "Unknown",
            InventoryType = rc.InventoryItem?.Type ?? InventoryType.Hotel,
            DestinationName = rc.InventoryItem?.Destination?.Name,
            Rating = rc.InventoryItem?.Rating,
            ContractCurrency = rc.ContractCurrency,
            SeasonCount = rc.Seasons.Count,
            ValidFrom = rc.ValidFrom,
            ValidTo = rc.ValidTo,
            MealPlanName = rc.DefaultMealPlan?.Name
        }).ToList();

        // Parse selected IDs
        var selectedIdList = string.IsNullOrEmpty(selectedIds) 
            ? new List<int>() 
            : selectedIds.Split(',').Select(int.Parse).ToList();
        
        ViewData["SelectedIds"] = selectedIdList;
        ViewData["SelectedType"] = type;
        ViewData["SearchTerm"] = search;

        return PartialView("_RateCardSelector", items);
    }

    // ===== LIVE PREVIEW =====

    [HttpGet]
    public async Task<IActionResult> Preview(
        [FromQuery] string? rateCardIds,
        [FromQuery] string? clientName,
        [FromQuery] string outputCurrency = "USD",
        [FromQuery] decimal markupPercentage = 10,
        [FromQuery] string templateLayout = "grid",
        [FromQuery] bool showImages = true,
        [FromQuery] bool showMealPlan = true,
        [FromQuery] bool showFooter = true,
        [FromQuery] bool showRoomDescriptions = false,
        [FromQuery] string? notes = null)
    {
        var config = new QuoteConfigDto
        {
            RateCardIds = string.IsNullOrEmpty(rateCardIds) 
                ? new List<int>() 
                : rateCardIds.Split(',').Where(s => int.TryParse(s, out _)).Select(int.Parse).ToList(),
            ClientName = clientName,
            OutputCurrency = outputCurrency,
            MarkupPercentage = markupPercentage,
            TemplateLayout = templateLayout,
            ShowImages = showImages,
            ShowMealPlan = showMealPlan,
            ShowFooter = showFooter,
            ShowRoomDescriptions = showRoomDescriptions,
            Notes = notes
        };

        var viewModel = await BuildPreviewViewModel(config);
        return PartialView("_QuotePreview", viewModel);
    }

    // ===== SAVE QUOTE =====

    [HttpPost]
    public async Task<IActionResult> Save(QuoteConfigDto config, int? quoteId = null, string? referenceNumber = null)
    {
        if (string.IsNullOrWhiteSpace(config.ClientName))
        {
            return SwapResponse().WithErrorToast("Client name is required").Build();
        }

        Quote? quote;
        
        if (quoteId.HasValue)
        {
            // Update existing quote
            quote = await _context.Quotes
                .Include(q => q.QuoteRateCards)
                .FirstOrDefaultAsync(q => q.Id == quoteId);
                
            if (quote == null) return NotFound();
            
            // Clear existing rate cards
            _context.QuoteRateCards.RemoveRange(quote.QuoteRateCards);
        }
        else
        {
            // Create new quote
            quote = new Quote
            {
                ReferenceNumber = referenceNumber ?? Quote.GenerateReference(),
                ClientName = config.ClientName ?? "Client"
            };
            _context.Quotes.Add(quote);
        }

        // Update quote properties
        quote.ClientName = config.ClientName ?? "Client";
        quote.ClientEmail = config.ClientEmail;
        quote.OutputCurrency = config.OutputCurrency;
        quote.MarkupPercentage = config.MarkupPercentage;
        quote.TemplateLayout = config.TemplateLayout;
        quote.ShowImages = config.ShowImages;
        quote.ShowMealPlan = config.ShowMealPlan;
        quote.ShowFooter = config.ShowFooter;
        quote.ShowRoomDescriptions = config.ShowRoomDescriptions;
        quote.Notes = config.Notes;
        quote.UpdatedAt = DateTime.UtcNow;

        // Add selected rate cards
        var sortOrder = 0;
        foreach (var rateCardId in config.RateCardIds)
        {
            quote.QuoteRateCards.Add(new QuoteRateCard
            {
                RateCardId = rateCardId,
                SortOrder = sortOrder++
            });
        }

        await _context.SaveChangesAsync();

        return SwapResponse()
            .WithTrigger(quoteId.HasValue ? AppEvents.Quote.Updated : AppEvents.Quote.Created)
            .WithRedirect($"/Quote/Builder/{quote.Id}")
            .Build();
    }

    // ===== PDF DOWNLOAD =====

    [HttpGet]
    public async Task<IActionResult> DownloadPdf(int id)
    {
        var quote = await _context.Quotes
            .Include(q => q.QuoteRateCards)
                .ThenInclude(qrc => qrc.RateCard)
                    .ThenInclude(rc => rc!.InventoryItem)
                        .ThenInclude(i => i!.Destination)
            .Include(q => q.QuoteRateCards)
                .ThenInclude(qrc => qrc.RateCard)
                    .ThenInclude(rc => rc!.DefaultMealPlan)
            .Include(q => q.QuoteRateCards)
                .ThenInclude(qrc => qrc.RateCard)
                    .ThenInclude(rc => rc!.Seasons)
                        .ThenInclude(s => s.Rates)
                            .ThenInclude(r => r.RoomType)
            .Include(q => q.QuoteRateCards)
                .ThenInclude(qrc => qrc.RateCard)
                    .ThenInclude(rc => rc!.Seasons)
                        .ThenInclude(s => s.Rates)
                            .ThenInclude(r => r.RateCategory)
            .FirstOrDefaultAsync(q => q.Id == id);

        if (quote == null) return NotFound();

        // Build config from quote
        var config = new QuoteConfigDto
        {
            RateCardIds = quote.QuoteRateCards.Select(qrc => qrc.RateCardId).ToList(),
            ClientName = quote.ClientName,
            ClientEmail = quote.ClientEmail,
            OutputCurrency = quote.OutputCurrency,
            MarkupPercentage = quote.MarkupPercentage,
            TemplateLayout = quote.TemplateLayout,
            ShowImages = quote.ShowImages,
            ShowMealPlan = quote.ShowMealPlan,
            ShowFooter = quote.ShowFooter,
            ShowRoomDescriptions = quote.ShowRoomDescriptions,
            Notes = quote.Notes
        };

        var viewModel = await BuildPreviewViewModel(config);
        viewModel.ReferenceNumber = quote.ReferenceNumber;

        // Select template based on layout
        var templateName = config.TemplateLayout switch
        {
            "list" => "PdfTemplateList",
            "compact" => "PdfTemplateCompact",
            _ => "PdfTemplateGrid"
        };

        var html = await _viewRenderService.RenderToStringAsync($"Quote/{templateName}", viewModel);
        var pdfBytes = await _browserService.GeneratePdfAsync(html);

        return File(pdfBytes, "application/pdf", $"{quote.ReferenceNumber}.pdf");
    }

    [HttpGet]
    public async Task<IActionResult> PreviewPdf(
        [FromQuery] string? rateCardIds,
        [FromQuery] string? clientName,
        [FromQuery] string outputCurrency = "USD",
        [FromQuery] decimal markupPercentage = 10,
        [FromQuery] string templateLayout = "grid",
        [FromQuery] bool showImages = true,
        [FromQuery] bool showMealPlan = true,
        [FromQuery] bool showFooter = true,
        [FromQuery] bool showRoomDescriptions = false,
        [FromQuery] string? notes = null,
        [FromQuery] string? referenceNumber = null)
    {
        var config = new QuoteConfigDto
        {
            RateCardIds = string.IsNullOrEmpty(rateCardIds) 
                ? new List<int>() 
                : rateCardIds.Split(',').Where(s => int.TryParse(s, out _)).Select(int.Parse).ToList(),
            ClientName = clientName,
            OutputCurrency = outputCurrency,
            MarkupPercentage = markupPercentage,
            TemplateLayout = templateLayout,
            ShowImages = showImages,
            ShowMealPlan = showMealPlan,
            ShowFooter = showFooter,
            ShowRoomDescriptions = showRoomDescriptions,
            Notes = notes
        };

        var viewModel = await BuildPreviewViewModel(config);
        viewModel.ReferenceNumber = referenceNumber ?? Quote.GenerateReference();

        // Select template based on layout
        var templateName = config.TemplateLayout switch
        {
            "list" => "PdfTemplateList",
            "compact" => "PdfTemplateCompact",
            _ => "PdfTemplateGrid"
        };

        var html = await _viewRenderService.RenderToStringAsync($"Quote/{templateName}", viewModel);
        var pdfBytes = await _browserService.GeneratePdfAsync(html);

        return File(pdfBytes, "application/pdf", $"{viewModel.ReferenceNumber}.pdf");
    }

    // ===== DELETE =====

    [HttpDelete]
    public async Task<IActionResult> Delete(int id)
    {
        var quote = await _context.Quotes.FindAsync(id);
        if (quote == null) return NotFound();

        _context.Quotes.Remove(quote);
        await _context.SaveChangesAsync();

        return SwapResponse()
            .WithTrigger(AppEvents.Quote.Deleted)
            .Build();
    }

    // ===== HELPER METHODS =====

    private async Task LoadBuilderData()
    {
        ViewData["Currencies"] = await _context.Currencies
            .Where(c => c.IsActive)
            .OrderBy(c => c.Code)
            .ToListAsync();
    }

    private async Task<QuotePdfViewModel> BuildPreviewViewModel(QuoteConfigDto config)
    {
        // Load selected rate cards with all related data
        var rateCards = await _context.RateCards
            .Include(r => r.InventoryItem)
                .ThenInclude(i => i!.Destination)
            .Include(r => r.DefaultMealPlan)
            .Include(r => r.Seasons.OrderBy(s => s.SortOrder))
                .ThenInclude(s => s.Rates.Where(rate => rate.IsIncluded))
                    .ThenInclude(rate => rate.RoomType)
            .Include(r => r.Seasons)
                .ThenInclude(s => s.Rates.Where(rate => rate.IsIncluded))
                    .ThenInclude(rate => rate.RateCategory)
            .Where(r => config.RateCardIds.Contains(r.Id))
            .ToListAsync();

        // Load currency data for conversion
        var outputCurrency = await _context.Currencies.FirstOrDefaultAsync(c => c.Code == config.OutputCurrency);
        var baseCurrency = await _context.Currencies.FirstOrDefaultAsync(c => c.IsBaseCurrency);
        
        // Build currency conversion helper
        // Rate stored: Contract Currency -> need to convert to Output Currency
        // Exchange rates are stored relative to ZAR (base currency)
        var currencySymbol = outputCurrency?.Symbol ?? "$";

        // Group rate cards by inventory type
        var inventoryGroups = rateCards
            .GroupBy(rc => rc.InventoryItem?.Type ?? InventoryType.Hotel)
            .Select(g => new QuoteInventoryGroupDto
            {
                Type = g.Key,
                Items = g.Select(rc => MapToQuoteItem(rc, config, outputCurrency, baseCurrency)).ToList()
            })
            .OrderBy(g => g.Type)
            .ToList();

        return new QuotePdfViewModel
        {
            ReferenceNumber = Quote.GenerateReference(),
            ClientName = config.ClientName ?? "Valued Client",
            CreatedAt = DateTime.UtcNow,
            Notes = config.Notes,
            TemplateLayout = config.TemplateLayout,
            ShowImages = config.ShowImages,
            ShowMealPlan = config.ShowMealPlan,
            ShowFooter = config.ShowFooter,
            ShowRoomDescriptions = config.ShowRoomDescriptions,
            CurrencyCode = config.OutputCurrency,
            CurrencySymbol = currencySymbol,
            MarkupPercentage = config.MarkupPercentage,
            InventoryGroups = inventoryGroups
        };
    }

    private QuoteItemDto MapToQuoteItem(RateCard rc, QuoteConfigDto config, Currency? outputCurrency, Currency? baseCurrency)
    {
        var item = new QuoteItemDto
        {
            RateCardId = rc.Id,
            Name = rc.InventoryItem?.Name ?? "Unknown",
            Destination = rc.InventoryItem?.Destination?.Name,
            ImageUrl = rc.InventoryItem?.ImageUrl,
            Rating = rc.InventoryItem?.Rating,
            MealPlan = rc.DefaultMealPlan?.Name,
            MealPlanCode = rc.DefaultMealPlan?.Code,
            Type = rc.InventoryItem?.Type ?? InventoryType.Hotel,
            ContractCurrency = rc.ContractCurrency,
            Notes = rc.Notes
        };

        // Get conversion rate
        var conversionRate = GetConversionRate(rc.ContractCurrency, config.OutputCurrency, outputCurrency, baseCurrency);

        if (item.Type == InventoryType.Hotel)
        {
            // Hotels use Room Types × Seasons grid
            var roomTypes = rc.Seasons
                .SelectMany(s => s.Rates)
                .Where(r => r.RoomType != null)
                .Select(r => r.RoomType!)
                .DistinctBy(rt => rt.Id)
                .OrderBy(rt => rt.SortOrder)
                .ToList();

            item.RoomTypes = roomTypes.Select(rt => new QuoteRoomTypeDto
            {
                Id = rt.Id,
                Code = rt.Code,
                Name = rt.Name,
                Description = rt.Description
            }).ToList();

            item.Seasons = rc.Seasons.Where(s => !s.IsBlackout).Select(s => new QuoteSeasonDto
            {
                Id = s.Id,
                Name = s.Name,
                StartDate = s.StartDate,
                EndDate = s.EndDate,
                IsBlackout = s.IsBlackout,
                Notes = s.Notes,
                Rates = s.Rates.Where(r => r.RoomType != null && r.IsIncluded).Select(r => new QuoteRateDto
                {
                    RoomTypeId = r.RoomTypeId,
                    RoomTypeName = r.RoomType?.Name ?? "",
                    RoomTypeCode = r.RoomType?.Code ?? "",
                    CostPrice = r.WeekdayRate,
                    ConvertedPrice = r.WeekdayRate * conversionRate,
                    SellingPrice = Math.Round(r.WeekdayRate * conversionRate * (1 + config.MarkupPercentage / 100), 0),
                    WeekendCostPrice = r.WeekendRate,
                    WeekendSellingPrice = r.WeekendRate.HasValue 
                        ? Math.Round(r.WeekendRate.Value * conversionRate * (1 + config.MarkupPercentage / 100), 0) 
                        : null,
                    IsIncluded = r.IsIncluded
                }).ToList()
            }).ToList();
        }
        else
        {
            // Non-hotels use Categories × Seasons
            var categories = rc.Seasons
                .SelectMany(s => s.Rates)
                .Where(r => r.RateCategory != null)
                .Select(r => r.RateCategory!)
                .DistinctBy(c => c.Id)
                .OrderBy(c => c.SortOrder)
                .ToList();

            item.Categories = categories.Select(cat => new QuoteCategoryDto
            {
                Id = cat.Id,
                Code = cat.Code,
                Name = cat.Name,
                Description = cat.Description,
                Capacity = cat.Capacity,
                SeasonRates = rc.Seasons.Where(s => !s.IsBlackout).Select(s =>
                {
                    var rate = s.Rates.FirstOrDefault(r => r.RateCategoryId == cat.Id && r.IsIncluded);
                    return new QuoteCategoryRateDto
                    {
                        SeasonId = s.Id,
                        SeasonName = s.Name,
                        CostPrice = rate?.WeekdayRate ?? 0,
                        SellingPrice = rate != null 
                            ? Math.Round(rate.WeekdayRate * conversionRate * (1 + config.MarkupPercentage / 100), 0) 
                            : 0,
                        IsBlackout = s.IsBlackout
                    };
                }).ToList()
            }).ToList();

            // Also add seasons for reference
            item.Seasons = rc.Seasons.Where(s => !s.IsBlackout).Select(s => new QuoteSeasonDto
            {
                Id = s.Id,
                Name = s.Name,
                StartDate = s.StartDate,
                EndDate = s.EndDate,
                IsBlackout = s.IsBlackout,
                Notes = s.Notes
            }).ToList();
        }

        return item;
    }

    private decimal GetConversionRate(string fromCurrency, string toCurrency, Currency? outputCurrency, Currency? baseCurrency)
    {
        if (fromCurrency == toCurrency) return 1m;
        if (outputCurrency == null || baseCurrency == null) return 1m;
        
        // All rates are stored relative to base currency (ZAR)
        // To convert FROM_CURRENCY to TO_CURRENCY:
        // 1. Convert FROM_CURRENCY to ZAR (divide by FROM exchange rate)
        // 2. Convert ZAR to TO_CURRENCY (multiply by TO exchange rate)
        
        // For simplicity, if we have direct rates to ZAR:
        // FROM_CURRENCY rate = how many FROM_CURRENCY per 1 ZAR
        // TO_CURRENCY rate = how many TO_CURRENCY per 1 ZAR
        
        // So to convert X FROM_CURRENCY to TO_CURRENCY:
        // X * (TO_RATE / FROM_RATE)
        
        // But we need to look up the from currency rate too
        var fromRate = _context.Currencies.FirstOrDefault(c => c.Code == fromCurrency)?.ExchangeRate ?? 1m;
        var toRate = outputCurrency.ExchangeRate;
        
        if (fromRate == 0) return 1m;
        
        return toRate / fromRate;
    }
}
