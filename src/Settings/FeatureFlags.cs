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
    
    /// <summary>
    /// Enables the Quote Template Builder feature.
    /// When false, hides the Quote Templates navigation and custom template options.
    /// Default: false (feature in development)
    /// </summary>
    public bool QuoteTemplateBuilder { get; set; } = false;
}

/// <summary>
/// Service interface for checking feature flags.
/// Inject this into views and controllers to check feature availability.
/// </summary>
public interface IFeatureFlagService
{
    /// <summary>
    /// Returns true if the Quote Template Builder feature is enabled.
    /// </summary>
    bool IsQuoteTemplateBuilderEnabled();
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

    public bool IsQuoteTemplateBuilderEnabled() => _flags.QuoteTemplateBuilder;
}
