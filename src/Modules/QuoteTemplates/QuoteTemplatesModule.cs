using AgencyCardPro.Modules.QuoteTemplates.Services;

namespace AgencyCardPro.Modules.QuoteTemplates;

/// <summary>
/// Module registration for QuoteTemplates functionality.
/// </summary>
public static class QuoteTemplatesModule
{
    /// <summary>
    /// Registers quote templates module services with the DI container.
    /// </summary>
    public static IServiceCollection AddQuoteTemplatesModule(this IServiceCollection services)
    {
        services.AddScoped<IQuoteTemplateService, QuoteTemplateService>();
        return services;
    }
}
