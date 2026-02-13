using Microsoft.Extensions.DependencyInjection;
using AgencyCardPro.Modules.SupplierPayments.Services;

namespace AgencyCardPro.Modules.SupplierPayments;

public static class SupplierPaymentsModule
{
    public static IReadOnlyDictionary<string, (string ModuleName, string? SubFolder)> GetViewLocationMappings() =>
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
