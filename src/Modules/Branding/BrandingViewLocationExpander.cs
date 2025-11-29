using Microsoft.AspNetCore.Mvc.Razor;

namespace AgencyCardPro.Modules.Branding;

/// <summary>
/// Expands view locations to include the Branding module's Views folder.
/// </summary>
public class BrandingViewLocationExpander : IViewLocationExpander
{
    public IEnumerable<string> ExpandViewLocations(ViewLocationExpanderContext context, IEnumerable<string> viewLocations)
    {
        // Add our module's view location
        var moduleLocations = new[]
        {
            "Modules/Branding/Views/{0}.cshtml"
        };
        
        return moduleLocations.Concat(viewLocations);
    }

    public void PopulateValues(ViewLocationExpanderContext context)
    {
        // No values to populate
    }
}
