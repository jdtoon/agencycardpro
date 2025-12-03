using Swap.Htmx.Attributes;

namespace AgencyCardPro.Modules.QuoteTemplates.Views;

/// <summary>
/// Type-safe element ID constants for QuoteTemplates module.
/// The generator will add form element IDs from views.
/// Container IDs must be manually defined since they're used in Razor expressions.
/// </summary>
[SwapElementSource("Modules/QuoteTemplates/Views")]
public static partial class QuoteTemplateElements
{
    // Container IDs (manually defined - used in Razor expressions)
    public const string TemplateList = "template-list";
    public const string ModalContainer = "template-modal-container";
    public const string DesignerCanvas = "designer-canvas";
    public const string BlockPalette = "block-palette";
    public const string BlockProperties = "block-properties";
    public const string StylesPanel = "styles-panel";
}
