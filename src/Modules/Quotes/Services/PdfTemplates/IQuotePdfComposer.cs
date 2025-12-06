using QuestPDF.Infrastructure;
using AgencyCardPro.Modules.Quotes.Services;

namespace AgencyCardPro.Modules.Quotes.Services.PdfTemplates;

/// <summary>
/// Interface for QuestPDF template composers.
/// Each template (Grid, List, Modern, etc.) implements this interface.
/// </summary>
public interface IQuotePdfComposer
{
    /// <summary>
    /// The template layout name this composer handles.
    /// </summary>
    string TemplateLayout { get; }
    
    /// <summary>
    /// Composes the PDF document using QuestPDF fluent API.
    /// </summary>
    /// <param name="container">The QuestPDF document container.</param>
    /// <param name="model">The quote view model with all data.</param>
    void Compose(IDocumentContainer container, QuotePdfViewModel model);
}
