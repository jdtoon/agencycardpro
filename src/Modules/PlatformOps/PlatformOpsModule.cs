using AgencyCardPro.Infrastructure;

namespace AgencyCardPro.Modules.PlatformOps;

/// <summary>
/// Module registration for Platform Operations functionality.
/// </summary>
public static class PlatformOpsModule
{
    public static ModuleManifest Manifest => new(
        "PlatformOps",
        (services, _, _) => services.AddPlatformOpsModule(),
        Array.Empty<Type>(),
        new Dictionary<string, (string ModuleName, string? SubFolder)>(StringComparer.OrdinalIgnoreCase));

    public static IServiceCollection AddPlatformOpsModule(this IServiceCollection services)
    {
        return services;
    }
}