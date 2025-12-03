using Swap.Htmx.Attributes;

namespace AgencyCardPro.Modules.QuoteTemplates.Events;

/// <summary>
/// Type-safe event constants for QuoteTemplates module.
/// </summary>
[SwapEventSource]
public static partial class QuoteTemplateEvents
{
    public const string Template_Created = "template.created";
    public const string Template_Updated = "template.updated";
    public const string Template_Deleted = "template.deleted";
    public const string Template_Duplicated = "template.duplicated";
    public const string Template_Toggled = "template.toggled";
}
