using AgencyCardPro.Modules.Quotes.Services;

namespace AgencyCardPro.Modules.Quotes;

/// <summary>
/// Module registration for Quotes functionality.
/// Handles: Quote builder, PDF generation, quote management, versioning.
/// </summary>
public static class QuotesModule
{
    /// <summary>
    /// Registers quote module services with the DI container.
    /// </summary>
    public static IServiceCollection AddQuotesModule(this IServiceCollection services)
    {
        services.AddScoped<IQuoteViewModelBuilder, QuoteViewModelBuilder>();
        services.AddScoped<IQuoteService, QuoteService>();
        services.AddScoped<IQuoteNumberingService, QuoteNumberingService>();
        services.AddScoped<IQuoteVersionService, QuoteVersionService>();
        return services;
    }
}
