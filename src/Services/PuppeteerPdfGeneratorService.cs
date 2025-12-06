using PuppeteerSharp;
using PuppeteerSharp.Media;
using AgencyCardPro.Modules.Quotes.Services;

namespace AgencyCardPro.Services;

/// <summary>
/// PDF generator using PuppeteerSharp (headless Chrome).
/// This is the legacy implementation being replaced by QuestPDF.
/// Kept for HTML-based custom templates and as a fallback.
/// </summary>
public class PuppeteerPdfGeneratorService : IPdfGeneratorService, IDisposable
{
    private readonly BrowserService _browserService;
    private readonly ViewRenderService _viewRenderService;
    private bool _disposed;

    public PuppeteerPdfGeneratorService(
        BrowserService browserService,
        ViewRenderService viewRenderService)
    {
        _browserService = browserService;
        _viewRenderService = viewRenderService;
    }

    /// <inheritdoc />
    public async Task<byte[]> GenerateFromHtmlAsync(string htmlContent)
    {
        return await _browserService.GeneratePdfAsync(htmlContent);
    }

    /// <inheritdoc />
    public async Task<byte[]> GenerateQuotePdfAsync(QuotePdfViewModel viewModel, string templateLayout)
    {
        var templateName = templateLayout switch
        {
            "list" => "PdfTemplateList",
            "compact" => "PdfTemplateCompact",
            "modern" => "PdfTemplateModern",
            "elegant" => "PdfTemplateElegant",
            "executive" => "PdfTemplateExecutive",
            _ => "PdfTemplateGrid"
        };

        var html = await _viewRenderService.RenderToStringAsync($"Quote/{templateName}", viewModel);
        return await _browserService.GeneratePdfAsync(html);
    }

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    protected virtual void Dispose(bool disposing)
    {
        if (!_disposed)
        {
            // BrowserService is a singleton, don't dispose it here
            _disposed = true;
        }
    }
}
