using Microsoft.Extensions.Options;

namespace AgencyCardPro.Settings;

/// <summary>
/// Deployment-based feature flags configuration.
/// These flags control feature availability at the deployment level (appsettings.json).
/// </summary>
public class FeatureFlags
{
    /// <summary>
    /// Configuration section name in appsettings.json.
    /// </summary>
    public const string SectionName = "FeatureFlags";
    
    // Add future feature flags here
}

/// <summary>
/// Service interface for checking feature flags.
/// Inject this into views and controllers to check feature availability.
/// </summary>
public interface IFeatureFlagService
{
    // Add future feature flag methods here
}

/// <summary>
/// Implementation of feature flag service.
/// Reads from IOptions&lt;FeatureFlags&gt; which binds to appsettings.json.
/// </summary>
public class FeatureFlagService : IFeatureFlagService
{
    private readonly FeatureFlags _flags;

    public FeatureFlagService(IOptions<FeatureFlags> options)
    {
        _flags = options.Value;
    }
    
    // Add future feature flag implementations here
}
