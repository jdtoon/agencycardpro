using AgencyCardPro.Modules.Invoicing.Services;
using AgencyCardPro.Modules.Invoicing.Services.Pdf;

namespace AgencyCardPro.Modules.Invoicing;

public static class InvoicingModule
{
    public static IReadOnlyDictionary<string, (string ModuleName, string? SubFolder)> GetViewLocationMappings() =>
        new Dictionary<string, (string ModuleName, string? SubFolder)>(StringComparer.OrdinalIgnoreCase)
        {
            ["Invoice"] = ("Invoicing", null)
        };

    public static IServiceCollection AddInvoicingModule(this IServiceCollection services)
    {
        services.AddScoped<IInvoiceService, InvoiceService>();
        services.AddScoped<IInvoiceNumberingService, InvoiceNumberingService>();
        services.AddScoped<IInvoicePdfComposer, StandardInvoicePdfComposer>();
        
        return services;
    }
}
