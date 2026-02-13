using AgencyCardPro.Modules.Quotes.Events;
using AgencyCardPro.Modules.Quotes.Services;
using AgencyCardPro.Modules.Quotes.Services.PdfTemplates;
using AgencyCardPro.Infrastructure;

namespace AgencyCardPro.Modules.Quotes;

/// <summary>
/// Module registration for Quotes functionality.
/// Handles: Quote builder, PDF generation, quote management, versioning.
/// </summary>
public static class QuotesModule
{
    public static ModuleManifest Manifest => new(
        "Quotes",
        (services, _, _) => services.AddQuotesModule(),
        GetSwapEventConfigurations(),
        GetViewLocationMappings());

    private static IReadOnlyDictionary<string, (string ModuleName, string? SubFolder)> GetViewLocationMappings() =>
        new Dictionary<string, (string ModuleName, string? SubFolder)>(StringComparer.OrdinalIgnoreCase)
        {
            ["Quote"] = ("Quotes", null)
        };

    private static IReadOnlyList<Type> GetSwapEventConfigurations() =>
        new[] { typeof(QuoteEventConfig) };

    /// <summary>
    /// Registers quote module services with the DI container.
    /// </summary>
    public static IServiceCollection AddQuotesModule(this IServiceCollection services)
    {
        services.AddScoped<IQuoteViewModelBuilder, QuoteViewModelBuilder>();
        services.AddScoped<IQuoteService, QuoteService>();
        services.AddScoped<IQuoteNumberingService, QuoteNumberingService>();
        services.AddScoped<IQuoteVersionService, QuoteVersionService>();
        
        // QuestPDF Template Composers
        // Each composer handles a specific template layout
        services.AddSingleton<IQuotePdfComposer, GridQuotePdfComposer>();
        services.AddSingleton<IQuotePdfComposer, ListQuotePdfComposer>();
        services.AddSingleton<IQuotePdfComposer, CompactQuotePdfComposer>();
        services.AddSingleton<IQuotePdfComposer, ModernQuotePdfComposer>();
        services.AddSingleton<IQuotePdfComposer, ElegantQuotePdfComposer>();
        services.AddSingleton<IQuotePdfComposer, ExecutiveQuotePdfComposer>();
        
        return services;
    }
}
