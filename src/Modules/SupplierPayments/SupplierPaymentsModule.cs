using Microsoft.Extensions.DependencyInjection;

namespace AgencyCardPro.Modules.SupplierPayments;

public static class SupplierPaymentsModule
{
    public static IServiceCollection AddSupplierPaymentsModule(this IServiceCollection services)
    {
        // No services needed here - services are registered in BookingsModule
        // This module only contains UI (controllers/views)
        return services;
    }
}
