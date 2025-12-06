using QuestPDF.Fluent;
using QuestPDF.Infrastructure;
using AgencyCardPro.Modules.Quotes.Services;
using AgencyCardPro.Modules.Quotes.Services.PdfTemplates;

namespace AgencyCardPro.Services;

/// <summary>
/// PDF generator using QuestPDF.
/// 10x more memory efficient than PuppeteerSharp (5-20MB vs 200-400MB per PDF).
/// </summary>
public class QuestPdfGeneratorService : IPdfGeneratorService
{
    private readonly IEnumerable<IQuotePdfComposer> _composers;
    private readonly ILogger<QuestPdfGeneratorService> _logger;

    public QuestPdfGeneratorService(
        IEnumerable<IQuotePdfComposer> composers,
        ILogger<QuestPdfGeneratorService> logger)
    {
        _composers = composers;
        _logger = logger;
        
        // Configure QuestPDF license (Community = free for commercial use)
        QuestPDF.Settings.License = LicenseType.Community;
    }

    /// <inheritdoc />
    /// <remarks>
    /// QuestPDF doesn't support HTML-to-PDF conversion.
    /// This method throws NotSupportedException - use PuppeteerPdfGeneratorService for HTML templates.
    /// </remarks>
    public Task<byte[]> GenerateFromHtmlAsync(string htmlContent)
    {
        throw new NotSupportedException(
            "QuestPDF does not support HTML-to-PDF conversion. " +
            "Use PuppeteerPdfGeneratorService for custom HTML templates.");
    }

    /// <inheritdoc />
    public Task<byte[]> GenerateQuotePdfAsync(QuotePdfViewModel viewModel, string templateLayout)
    {
        var normalizedLayout = templateLayout?.ToLowerInvariant() ?? "grid";
        
        // Find the appropriate composer
        var composer = _composers.FirstOrDefault(c => 
            c.TemplateLayout.Equals(normalizedLayout, StringComparison.OrdinalIgnoreCase));
        
        if (composer == null)
        {
            _logger.LogWarning("No composer found for template '{Template}', falling back to grid", templateLayout);
            composer = _composers.FirstOrDefault(c => c.TemplateLayout == "grid")
                ?? throw new InvalidOperationException("No PDF composers are registered. Ensure AddQuotesModule() is called.");
        }
        
        _logger.LogDebug("Generating PDF with {Composer} for reference {Reference}", 
            composer.GetType().Name, viewModel.ReferenceNumber);
        
        var document = Document.Create(container => composer.Compose(container, viewModel));
        
        var pdfBytes = document.GeneratePdf();
        
        _logger.LogInformation("Generated {Size:N0} byte PDF for {Reference} using {Template} template", 
            pdfBytes.Length, viewModel.ReferenceNumber, normalizedLayout);
        
        return Task.FromResult(pdfBytes);
    }
}
