using AgencyCardPro.Modules.Invoicing.Services;
using AgencyCardPro.Modules.Invoicing.Services.Pdf;
using AgencyCardPro.Infrastructure;

namespace AgencyCardPro.Modules.Invoicing;

public static class InvoicingModule
{
    public static ModuleManifest Manifest => new(
        "Invoicing",
        (services, _, _) => services.AddInvoicingModule(),
        Array.Empty<Type>(),
        GetViewLocationMappings());

    private static IReadOnlyDictionary<string, (string ModuleName, string? SubFolder)> GetViewLocationMappings() =>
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
