using AgencyCardPro.Modules.Dashboard.Services;
using AgencyCardPro.Infrastructure;

namespace AgencyCardPro.Modules.Dashboard;

/// <summary>
/// Module registration for Dashboard functionality.
/// </summary>
public static class DashboardModule
{
    public static ModuleManifest Manifest => new(
        "Dashboard",
        (services, _, _) => services.AddDashboardModule(),
        Array.Empty<Type>(),
        GetViewLocationMappings());

    private static IReadOnlyDictionary<string, (string ModuleName, string? SubFolder)> GetViewLocationMappings() =>
        new Dictionary<string, (string ModuleName, string? SubFolder)>(StringComparer.OrdinalIgnoreCase)
        {
            ["Home"] = ("Dashboard", null),
            ["Dashboard"] = ("Dashboard", null)
        };

    public static IServiceCollection AddDashboardModule(this IServiceCollection services)
    {
        services.AddScoped<DashboardService>();
        return services;
    }
}