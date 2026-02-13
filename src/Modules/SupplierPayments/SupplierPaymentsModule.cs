using Microsoft.Extensions.DependencyInjection;
using AgencyCardPro.Modules.SupplierPayments.Services;

namespace AgencyCardPro.Modules.SupplierPayments;

public static class SupplierPaymentsModule
{
    public static IServiceCollection AddSupplierPaymentsModule(this IServiceCollection services)
    {
        services.AddScoped<ISupplierPaymentsService, SupplierPaymentsService>();
        return services;
    }
}
