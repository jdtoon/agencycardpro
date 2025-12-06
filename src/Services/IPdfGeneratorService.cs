namespace AgencyCardPro.Services;

/// <summary>
/// Interface for PDF generation services.
/// Allows swapping between PuppeteerSharp (HTML-to-PDF) and QuestPDF implementations.
/// </summary>
public interface IPdfGeneratorService
{
    /// <summary>
    /// Generates a PDF from HTML content.
    /// Used for custom templates that are HTML-based.
    /// </summary>
    /// <param name="htmlContent">Full HTML document content.</param>
    /// <returns>PDF bytes.</returns>
    Task<byte[]> GenerateFromHtmlAsync(string htmlContent);
    
    /// <summary>
    /// Generates a PDF from a quote view model using the specified template.
    /// </summary>
    /// <param name="viewModel">The quote data to render.</param>
    /// <param name="templateLayout">Template name: grid, list, compact, modern, elegant, executive.</param>
    /// <returns>PDF bytes.</returns>
    Task<byte[]> GenerateQuotePdfAsync(AgencyCardPro.Modules.Quotes.Services.QuotePdfViewModel viewModel, string templateLayout);
}
