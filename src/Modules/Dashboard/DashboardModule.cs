using AgencyCardPro.Modules.Dashboard.Services;

namespace AgencyCardPro.Modules.Dashboard;

/// <summary>
/// Module registration for Dashboard functionality.
/// </summary>
public static class DashboardModule
{
    public static IServiceCollection AddDashboardModule(this IServiceCollection services)
    {
        services.AddScoped<DashboardService>();
        return services;
    }
}