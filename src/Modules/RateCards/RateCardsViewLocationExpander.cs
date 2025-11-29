using Microsoft.AspNetCore.Mvc.Razor;

namespace AgencyCardPro.Modules.RateCards;

/// <summary>
/// Expands view locations to include the RateCards module's Views folder.
/// </summary>
public class RateCardsViewLocationExpander : IViewLocationExpander
{
    public void PopulateValues(ViewLocationExpanderContext context)
    {
        // No values needed
    }

    public IEnumerable<string> ExpandViewLocations(ViewLocationExpanderContext context, IEnumerable<string> viewLocations)
    {
        // Add module view locations for RateCard controller
        if (context.ControllerName == "RateCard")
        {
            var moduleLocations = new[]
            {
                "/Modules/RateCards/Views/{0}.cshtml",
                "/Modules/RateCards/Views/Shared/{0}.cshtml"
            };
            
            return moduleLocations.Concat(viewLocations);
        }
        
        return viewLocations;
    }
}
