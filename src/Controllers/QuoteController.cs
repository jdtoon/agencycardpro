using AgencyCardPro.Data.Entities;
using AgencyCardPro.Domain.Quotes;
using AgencyCardPro.Events;
using AgencyCardPro.Services;
using AgencyCardPro.Views;
using Microsoft.AspNetCore.Mvc;
using Swap.Htmx;
using Swap.Htmx.State;

namespace AgencyCardPro.Controllers;

public class QuoteController : SwapController
{
    private readonly IQuoteService _quoteService;
    private readonly BrowserService _browserService;
    private readonly ViewRenderService _viewRenderService;

    public QuoteController(IQuoteService quoteService, BrowserService browserService, ViewRenderService viewRenderService)
    {
        _quoteService = quoteService;
        _browserService = browserService;
        _viewRenderService = viewRenderService;
    }

    // ===== QUOTE LIST =====

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var quotes = await _quoteService.GetAllQuotesAsync();
        return SwapView(quotes);
    }

    // ===== QUOTE BUILDER =====

    [HttpGet]
    public async Task<IActionResult> Builder(int? id = null)
    {
        ViewData["Currencies"] = await _quoteService.GetActiveCurrenciesAsync();
        
        QuoteBuilderState state;
        
        if (id.HasValue)
        {
            var quote = await _quoteService.GetQuoteByIdAsync(id.Value);
            if (quote == null) return NotFound();
            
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
            
            state = QuoteBuilderState.FromConfigDto(config);
            ViewData["QuoteId"] = quote.Id;
            ViewData["ReferenceNumber"] = quote.ReferenceNumber;
        }
        else
        {
            state = new QuoteBuilderState();
            ViewData["ReferenceNumber"] = Quote.GenerateReference();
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
    public async Task<IActionResult> RateCardSelector(string? type = null, string? search = null, string? selectedIds = null)
    {
        var items = await _quoteService.GetRateCardsForSelectorAsync(type, search);
        
        var selectedIdList = string.IsNullOrEmpty(selectedIds) 
            ? new List<int>() 
            : selectedIds.Split(',').Select(int.Parse).ToList();
        
        ViewData["SelectedIds"] = selectedIdList;
        ViewData["SelectedType"] = type;
        ViewData["SearchTerm"] = search;

        return PartialView(QuoteViews.Partials.RateCardSelector, items);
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
        [FromForm] string? referenceNumber)
    {
        if (string.IsNullOrWhiteSpace(state.ClientName))
        {
            return SwapResponse().WithErrorToast("Client name is required").Build();
        }

        var config = state.ToConfigDto();
        var quote = await _quoteService.SaveQuoteAsync(config, quoteId, referenceNumber);

        // Return success toast without redirect - state is preserved
        return SwapResponse()
            .WithTrigger(quoteId.HasValue ? AppEvents.Quote.Updated : AppEvents.Quote.Created)
            .WithSuccessToast(quoteId.HasValue ? "Quote updated" : "Quote saved")
            .Build();
    }

    // ===== PDF DOWNLOAD =====

    [HttpGet]
    public async Task<IActionResult> DownloadPdf(int id)
    {
        var quote = await _quoteService.GetQuoteWithDetailsAsync(id);
        if (quote == null) return NotFound();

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

        var viewModel = await _quoteService.BuildPreviewViewModelAsync(config);
        viewModel.ReferenceNumber = quote.ReferenceNumber;

        var templateName = config.TemplateLayout switch
        {
            "list" => QuoteViews.PdfTemplateList,
            "compact" => QuoteViews.PdfTemplateCompact,
            _ => QuoteViews.PdfTemplateGrid
        };

        var html = await _viewRenderService.RenderToStringAsync($"Quote/{templateName}", viewModel);
        var pdfBytes = await _browserService.GeneratePdfAsync(html);

        return File(pdfBytes, "application/pdf", $"{quote.ReferenceNumber}.pdf");
    }

    [HttpGet]
    public async Task<IActionResult> PreviewPdf(
        [FromSwapState] QuoteBuilderState state,
        [FromQuery] string? referenceNumber = null)
    {
        var config = state.ToConfigDto();
        var viewModel = await _quoteService.BuildPreviewViewModelAsync(config);
        viewModel.ReferenceNumber = referenceNumber ?? Quote.GenerateReference();

        var templateName = config.TemplateLayout switch
        {
            "list" => QuoteViews.PdfTemplateList,
            "compact" => QuoteViews.PdfTemplateCompact,
            _ => QuoteViews.PdfTemplateGrid
        };

        var html = await _viewRenderService.RenderToStringAsync($"Quote/{templateName}", viewModel);
        var pdfBytes = await _browserService.GeneratePdfAsync(html);

        return File(pdfBytes, "application/pdf", $"{viewModel.ReferenceNumber}.pdf");
    }

    // ===== DELETE =====

    [HttpDelete]
    public async Task<IActionResult> Delete(int id)
    {
        await _quoteService.DeleteQuoteAsync(id);

        return SwapResponse()
            .WithTrigger(AppEvents.Quote.Deleted)
            .Build();
    }
}
