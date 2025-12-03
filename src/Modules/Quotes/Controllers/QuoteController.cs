using AgencyCardPro.Modules.Quotes.Entities;
using AgencyCardPro.Modules.Quotes.Events;
using AgencyCardPro.Modules.Quotes.Services;
using AgencyCardPro.Modules.Quotes.Views;
using AgencyCardPro.Modules.QuoteTemplates.Services;
using AgencyCardPro.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Swap.Htmx;
using Swap.Htmx.State;

namespace AgencyCardPro.Modules.Quotes.Controllers;

[Authorize]
public class QuoteController : SwapController
{
    private readonly IQuoteService _quoteService;
    private readonly IQuoteNumberingService _numberingService;
    private readonly IQuoteVersionService _versionService;
    private readonly IQuoteTemplateService _templateService;
    private readonly BrowserService _browserService;
    private readonly ViewRenderService _viewRenderService;

    public QuoteController(
        IQuoteService quoteService, 
        IQuoteNumberingService numberingService,
        IQuoteVersionService versionService,
        IQuoteTemplateService templateService,
        BrowserService browserService, 
        ViewRenderService viewRenderService)
    {
        _quoteService = quoteService;
        _numberingService = numberingService;
        _versionService = versionService;
        _templateService = templateService;
        _browserService = browserService;
        _viewRenderService = viewRenderService;
    }

    // ===== QUOTE LIST =====

    [HttpGet]
    public async Task<IActionResult> Index(
        [FromQuery] string? status = null,
        [FromQuery] string? search = null,
        [FromQuery] int pageSize = 10,
        [FromQuery] int page = 1)
    {
        var filter = new QuoteFilterDto
        {
            Status = status,
            Search = search,
            PageSize = pageSize
        };
        
        var pagination = await _quoteService.GetPaginatedQuotesAsync(filter, page);
        
        ViewData["FilterModel"] = filter;
        
        // If this is an HTMX request targeting the grid, return just the grid partial
        if (Request.Headers["HX-Target"].ToString() == "quote-list")
        {
            return SwapResponse()
                .WithView(QuoteViews.Partials.QuoteList, pagination)
                .WithTrigger(QuoteEvents.Quote.State.Changed)
                .Build();
        }
        
        return SwapView(pagination);
    }
    
    [HttpGet]
    public async Task<IActionResult> Search(
        [FromQuery] string? status = null,
        [FromQuery] string? search = null,
        [FromQuery] int pageSize = 10)
    {
        var filter = new QuoteFilterDto
        {
            Status = status,
            Search = search,
            PageSize = pageSize
        };
        return PartialView(QuoteViews.Partials.QuoteSearch, filter);
    }
    
    [HttpGet]
    public async Task<IActionResult> StatusTabs(
        [FromQuery] string? status = null,
        [FromQuery] string? search = null,
        [FromQuery] int pageSize = 10)
    {
        var filter = new QuoteFilterDto
        {
            Status = status,
            Search = search,
            PageSize = pageSize
        };
        return PartialView(QuoteViews.Partials.QuoteStatusTabs, filter);
    }
    
    [HttpGet]
    public async Task<IActionResult> Pagination(
        [FromQuery] string? status = null,
        [FromQuery] string? search = null,
        [FromQuery] int pageSize = 10,
        [FromQuery] int page = 1)
    {
        var filter = new QuoteFilterDto
        {
            Status = status,
            Search = search,
            PageSize = pageSize
        };
        var pagination = await _quoteService.GetPaginatedQuotesAsync(filter, page);
        return PartialView(QuoteViews.Partials.QuotePagination, pagination);
    }

    // ===== QUOTE BUILDER =====

    [HttpGet]
    public async Task<IActionResult> Builder(int? id = null)
    {
        ViewData["Currencies"] = await _quoteService.GetActiveCurrenciesAsync();
        ViewData["Destinations"] = await _quoteService.GetDistinctDestinationsAsync();
        
        QuoteBuilderState state;
        
        if (id.HasValue)
        {
            var quote = await _quoteService.GetQuoteByIdAsync(id.Value);
            if (quote == null) return NotFound();
            
            var config = new QuoteConfigDto
            {
                RateCardIds = quote.QuoteRateCards.OrderBy(qrc => qrc.SortOrder).Select(qrc => qrc.RateCardId).ToList(),
                GroupBy = quote.GroupBy,
                ClientId = quote.ClientId,
                ClientName = quote.ClientName,
                ClientEmail = quote.ClientEmail,
                ClientPhone = quote.ClientPhone,
                ValidUntil = quote.ValidUntil,
                OutputCurrency = quote.OutputCurrency,
                MarkupPercentage = quote.MarkupPercentage,
                TemplateLayout = quote.TemplateLayout,
                ShowImages = quote.ShowImages,
                ShowMealPlan = quote.ShowMealPlan,
                ShowFooter = quote.ShowFooter,
                ShowRoomDescriptions = quote.ShowRoomDescriptions,
                Notes = quote.Notes,
                InternalNotes = quote.InternalNotes,
                TravelStartDate = quote.TravelStartDate,
                TravelEndDate = quote.TravelEndDate,
                FilterByTravelDates = quote.FilterByTravelDates,
                ItemOverrides = quote.ItemOverrides ?? "{}"
            };
            
            state = QuoteBuilderState.FromConfigDto(config);
            ViewData["QuoteId"] = quote.Id;
            ViewData["ReferenceNumber"] = quote.ReferenceNumber;
        }
        else
        {
            state = new QuoteBuilderState();
            ViewData["ReferenceNumber"] = await _numberingService.PreviewNextReferenceAsync();
        }
        
        return SwapView(state);
    }
    
    [HttpGet]
    public IActionResult Create()
    {
        return RedirectToAction("Builder");
    }

    // ===== RATE CARD SELECTOR =====

    [HttpGet]
    public async Task<IActionResult> RateCardSelector(string? type = null, string? destination = null, string? search = null, string? selectedIds = null)
    {
        var items = await _quoteService.GetRateCardsForSelectorAsync(type, destination, search);
        
        var selectedIdList = string.IsNullOrEmpty(selectedIds) 
            ? new List<int>() 
            : selectedIds.Split(',').Select(int.Parse).ToList();
        
        ViewData["SelectedIds"] = selectedIdList;
        ViewData["SelectedType"] = type;
        ViewData["SelectedDestination"] = destination;
        ViewData["SearchTerm"] = search;

        return PartialView(QuoteViews.Partials.RateCardSelector, items);
    }

    // ===== SELECTED RATE CARDS PANEL =====

    [HttpGet]
    public async Task<IActionResult> SelectedRateCards([FromSwapState] QuoteBuilderState state)
    {
        var ids = state.GetRateCardIdList();
        var model = await _quoteService.GetSelectedRateCardsAsync(ids, state.GroupBy, state.ItemOverrides);
        return PartialView(QuoteViews.Partials.SelectedRateCards, model);
    }

    [HttpPost]
    public async Task<IActionResult> RemoveRateCard(
        [FromSwapState] QuoteBuilderState state,
        [FromForm] int rateCardId)
    {
        state.RemoveRateCardId(rateCardId);
        
        var model = await _quoteService.GetSelectedRateCardsAsync(state.GetRateCardIdList(), state.GroupBy, state.ItemOverrides);
        
        // Return the updated selected items panel
        // The client will handle updating the checkbox state via the event trigger
        return SwapResponse()
            .WithView(QuoteViews.Partials.SelectedRateCards, model)
            .WithTrigger(QuoteEvents.Quote.Selection.Changed)
            .Build();
    }

    // ===== LIVE PREVIEW =====

    [HttpGet]
    public async Task<IActionResult> Preview([FromSwapState] QuoteBuilderState state)
    {
        var config = state.ToConfigDto();
        var viewModel = await _quoteService.BuildPreviewViewModelAsync(config);
        return PartialView(QuoteViews.Partials.QuotePreview, viewModel);
    }

    // ===== SAVE QUOTE =====

    [HttpPost]
    public async Task<IActionResult> Save(
        [FromSwapState] QuoteBuilderState state,
        [FromForm] int? quoteId,
        [FromForm] string? referenceNumber,
        [FromForm] string? versionNotes)
    {
        if (string.IsNullOrWhiteSpace(state.ClientName))
        {
            return SwapResponse().WithErrorToast("Client name is required").Build();
        }

        var config = state.ToConfigDto();
        var isNewQuote = !quoteId.HasValue;
        
        // For new quotes, always generate a fresh reference number at save time
        // The referenceNumber from the form is just a preview and may be stale
        if (isNewQuote)
        {
            referenceNumber = await _numberingService.GenerateNextReferenceAsync();
        }
        
        var quote = await _quoteService.SaveQuoteAsync(config, quoteId, referenceNumber);
        
        // Create version snapshot (Sprint 9)
        await _versionService.CreateVersionAsync(quote.Id, config, versionNotes);

        // Return success toast and include quote ID for client-side state update
        var response = SwapResponse()
            .WithTrigger(isNewQuote ? QuoteEvents.Quote.Created : QuoteEvents.Quote.Updated, 
                         new { quoteId = quote.Id, referenceNumber = quote.ReferenceNumber })
            .WithTrigger(QuoteEvents.Quote.Version.Created)
            .WithSuccessToast(isNewQuote ? "Quote saved" : "Quote updated");
        
        return response.Build();
    }

    // ===== AUTO-SAVE DRAFT (Sprint 5) =====

    [HttpPost]
    public async Task<IActionResult> AutoSave(
        [FromSwapState] QuoteBuilderState state,
        [FromForm] int? quoteId,
        [FromForm] string? referenceNumber)
    {
        // Don't auto-save without client name
        if (string.IsNullOrWhiteSpace(state.ClientName))
        {
            return Json(new { success = false, message = "Client name required" });
        }

        try
        {
            var config = state.ToConfigDto();
            var isNewQuote = !quoteId.HasValue;
            
            // For new quotes, always generate a fresh reference number at save time
            // The referenceNumber from the form is just a preview and may be stale
            if (isNewQuote)
            {
                referenceNumber = await _numberingService.GenerateNextReferenceAsync();
            }
            
            var quote = await _quoteService.SaveQuoteAsync(config, quoteId, referenceNumber);
            
            // Create version snapshot for auto-save too (Sprint 9)
            await _versionService.CreateVersionAsync(quote.Id, config, "Auto-save");
            
            return Json(new { success = true, quoteId = quote.Id, referenceNumber = quote.ReferenceNumber });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = ex.Message });
        }
    }

    // ===== PDF DOWNLOAD =====

    [HttpGet]
    [EnableRateLimiting("pdf")]
    public async Task<IActionResult> DownloadPdf(int id)
    {
        var quote = await _quoteService.GetQuoteWithDetailsAsync(id);
        if (quote == null) return NotFound();

        var config = new QuoteConfigDto
        {
            RateCardIds = quote.QuoteRateCards.Select(qrc => qrc.RateCardId).ToList(),
            GroupBy = quote.GroupBy,
            ClientName = quote.ClientName,
            ClientEmail = quote.ClientEmail,
            ClientPhone = quote.ClientPhone,
            ValidUntil = quote.ValidUntil,
            OutputCurrency = quote.OutputCurrency,
            MarkupPercentage = quote.MarkupPercentage,
            TemplateLayout = quote.TemplateLayout,
            ShowImages = quote.ShowImages,
            ShowMealPlan = quote.ShowMealPlan,
            ShowFooter = quote.ShowFooter,
            ShowRoomDescriptions = quote.ShowRoomDescriptions,
            Notes = quote.Notes,
            TravelStartDate = quote.TravelStartDate,
            TravelEndDate = quote.TravelEndDate,
            FilterByTravelDates = quote.FilterByTravelDates,
            ItemOverrides = quote.ItemOverrides ?? "{}"
        };

        var viewModel = await _quoteService.BuildPreviewViewModelAsync(config);
        viewModel.ReferenceNumber = quote.ReferenceNumber;

        // Check if using a custom template
        string html;
        if (config.TemplateLayout?.StartsWith("custom:") == true)
        {
            var templateId = int.Parse(config.TemplateLayout.Replace("custom:", ""));
            html = await _templateService.RenderTemplateAsync(templateId, viewModel);
        }
        else
        {
            var templateName = config.TemplateLayout switch
            {
                "list" => QuoteViews.PdfTemplateList,
                "compact" => QuoteViews.PdfTemplateCompact,
                "modern" => QuoteViews.PdfTemplateModern,
                "elegant" => QuoteViews.PdfTemplateElegant,
                "executive" => QuoteViews.PdfTemplateExecutive,
                _ => QuoteViews.PdfTemplateGrid
            };
            html = await _viewRenderService.RenderToStringAsync($"Quote/{templateName}", viewModel);
        }

        var pdfBytes = await _browserService.GeneratePdfAsync(html);

        return File(pdfBytes, "application/pdf", $"{quote.ReferenceNumber}.pdf");
    }

    [HttpPost]
    public async Task<IActionResult> PreviewPdf(
        [FromSwapState] QuoteBuilderState state,
        [FromForm] string? referenceNumber = null)
    {
        var config = state.ToConfigDto();
        var viewModel = await _quoteService.BuildPreviewViewModelAsync(config);
        viewModel.ReferenceNumber = referenceNumber ?? await _numberingService.PreviewNextReferenceAsync();

        // Check if using a custom template
        string html;
        if (config.TemplateLayout?.StartsWith("custom:") == true)
        {
            var templateId = int.Parse(config.TemplateLayout.Replace("custom:", ""));
            html = await _templateService.RenderTemplateAsync(templateId, viewModel);
        }
        else
        {
            var templateName = config.TemplateLayout switch
            {
                "list" => QuoteViews.PdfTemplateList,
                "compact" => QuoteViews.PdfTemplateCompact,
                "modern" => QuoteViews.PdfTemplateModern,
                "elegant" => QuoteViews.PdfTemplateElegant,
                "executive" => QuoteViews.PdfTemplateExecutive,
                _ => QuoteViews.PdfTemplateGrid
            };
            html = await _viewRenderService.RenderToStringAsync($"Quote/{templateName}", viewModel);
        }

        var pdfBytes = await _browserService.GeneratePdfAsync(html);

        return File(pdfBytes, "application/pdf", $"{viewModel.ReferenceNumber}.pdf");
    }

    // ===== DELETE =====

    [HttpDelete]
    public async Task<IActionResult> Delete(
        int id,
        [FromQuery] string? status = null,
        [FromQuery] string? search = null,
        [FromQuery] int pageSize = 10,
        [FromQuery] int page = 1)
    {
        await _quoteService.DeleteQuoteAsync(id);

        // Refresh the list after deletion
        var filter = new QuoteFilterDto
        {
            Status = status,
            Search = search,
            PageSize = pageSize
        };
        
        var pagination = await _quoteService.GetPaginatedQuotesAsync(filter, page);
        ViewData["FilterModel"] = filter;

        return SwapResponse()
            .WithView(QuoteViews.Partials.QuoteList, pagination)
            .WithTrigger(QuoteEvents.Quote.Deleted)
            .WithSuccessToast("Quote deleted")
            .Build();
    }

    // ===== UPDATE STATUS =====

    [HttpPost]
    public async Task<IActionResult> UpdateStatus(
        int id,
        [FromForm] string newStatus,
        [FromQuery] string? status = null,
        [FromQuery] string? search = null,
        [FromQuery] int pageSize = 10,
        [FromQuery] int page = 1)
    {
        if (!Enum.TryParse<QuoteStatus>(newStatus, out var parsedStatus))
        {
            return SwapResponse().WithErrorToast("Invalid status").Build();
        }

        await _quoteService.UpdateStatusAsync(id, parsedStatus);

        // Refresh the list after status change
        var filter = new QuoteFilterDto
        {
            Status = status,
            Search = search,
            PageSize = pageSize
        };
        
        var pagination = await _quoteService.GetPaginatedQuotesAsync(filter, page);
        ViewData["FilterModel"] = filter;

        return SwapResponse()
            .WithView(QuoteViews.Partials.QuoteList, pagination)
            .WithTrigger(QuoteEvents.Quote.State.Changed)
            .WithSuccessToast($"Quote status updated to {parsedStatus}")
            .Build();
    }

    // ===== VERSION HISTORY (Sprint 9) =====

    /// <summary>
    /// Shows the version history modal for a quote.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> VersionHistory(int id)
    {
        var model = await _versionService.GetVersionHistoryAsync(id);
        return PartialView(QuoteViews.Partials.VersionHistory, model);
    }

    /// <summary>
    /// Compares two versions and shows the diff modal.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> CompareVersions(int quoteId, int versionId, int compareToId)
    {
        var diff = await _versionService.CompareVersionsAsync(versionId, compareToId);
        return PartialView(QuoteViews.Partials.VersionDiff, diff);
    }

    /// <summary>
    /// Restores a quote to a previous version.
    /// Creates a new version with the restored configuration.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> RestoreVersion(int quoteId, int versionId)
    {
        try
        {
            var version = await _versionService.GetVersionDetailAsync(versionId);
            await _versionService.RestoreVersionAsync(quoteId, versionId, 
                $"Restored from v{version?.VersionNumber}");
            
            // Return refreshed version history modal with toast
            var history = await _versionService.GetVersionHistoryAsync(quoteId);
            
            Response.Headers.Append("HX-Trigger", System.Text.Json.JsonSerializer.Serialize(new { 
                showToast = new { message = $"Restored to v{version?.VersionNumber}", type = "success" }
            }));
            
            return PartialView(QuoteViews.Partials.VersionHistory, history);
        }
        catch (Exception ex)
        {
            return SwapResponse().WithErrorToast($"Failed to restore: {ex.Message}").Build();
        }
    }
}
