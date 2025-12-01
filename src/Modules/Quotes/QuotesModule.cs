using AgencyCardPro.Modules.Quotes.Services;
using Microsoft.AspNetCore.Mvc.Razor;

namespace AgencyCardPro.Modules.Quotes;

public static class QuotesModule
{
    public static IServiceCollection AddQuotesModule(this IServiceCollection services)
    {
        services.AddScoped<IQuoteService, QuoteService>();
        services.AddScoped<IQuoteNumberingService, QuoteNumberingService>();
        return services;
    }
    
    public static void ConfigureQuotesViews(RazorViewEngineOptions options)
    {
        options.ViewLocationExpanders.Add(new QuotesViewLocationExpander());
    }
}
