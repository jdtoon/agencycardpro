using Microsoft.Extensions.DependencyInjection;
using AgencyCardPro.Modules.SupplierPayments.Services;
using AgencyCardPro.Infrastructure;

namespace AgencyCardPro.Modules.SupplierPayments;

public static class SupplierPaymentsModule
{
    public static ModuleManifest Manifest => new(
        "SupplierPayments",
        (services, _, _) => services.AddSupplierPaymentsModule(),
        Array.Empty<Type>(),
        GetViewLocationMappings());

    private static IReadOnlyDictionary<string, (string ModuleName, string? SubFolder)> GetViewLocationMappings() =>
        new Dictionary<string, (string ModuleName, string? SubFolder)>(StringComparer.OrdinalIgnoreCase)
        {
            ["SupplierPayments"] = ("SupplierPayments", null)
        };

    public static IServiceCollection AddSupplierPaymentsModule(this IServiceCollection services)
    {
        services.AddScoped<ISupplierPaymentsService, SupplierPaymentsService>();
        return services;
    }
}
