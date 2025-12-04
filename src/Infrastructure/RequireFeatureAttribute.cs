using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using AgencyCardPro.Settings;

namespace AgencyCardPro.Infrastructure;

/// <summary>
/// Action filter that checks if a feature flag is enabled.
/// Returns 404 Not Found if the feature is disabled.
/// </summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
public class RequireFeatureAttribute : Attribute, IAsyncActionFilter
{
    private readonly string _featureName;

    public RequireFeatureAttribute(string featureName)
    {
        _featureName = featureName;
    }

    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var featureService = context.HttpContext.RequestServices.GetRequiredService<IFeatureFlagService>();
        
        var isEnabled = _featureName switch
        {
            nameof(FeatureFlags.QuoteTemplateBuilder) => featureService.IsQuoteTemplateBuilderEnabled(),
            _ => false
        };

        if (!isEnabled)
        {
            // Return 404 to hide the existence of the feature
            context.Result = new NotFoundResult();
            return;
        }

        await next();
    }
}
