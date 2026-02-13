using AgencyCardPro.Infrastructure;

namespace AgencyCardPro.Modules.Onboarding;

/// <summary>
/// Module registration for Onboarding functionality.
/// </summary>
public static class OnboardingModule
{
    public static ModuleManifest Manifest => new(
        "Onboarding",
        (services, _, _) => services.AddOnboardingModule(),
        Array.Empty<Type>(),
        GetViewLocationMappings());

    private static IReadOnlyDictionary<string, (string ModuleName, string? SubFolder)> GetViewLocationMappings() =>
        new Dictionary<string, (string ModuleName, string? SubFolder)>(StringComparer.OrdinalIgnoreCase)
        {
            ["Onboarding"] = ("Onboarding", null)
        };

    public static IServiceCollection AddOnboardingModule(this IServiceCollection services)
    {
        return services;
    }
}