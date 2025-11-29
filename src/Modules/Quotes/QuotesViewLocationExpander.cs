using Microsoft.AspNetCore.Mvc.Razor;

namespace AgencyCardPro.Modules.Quotes;

public class QuotesViewLocationExpander : IViewLocationExpander
{
    public void PopulateValues(ViewLocationExpanderContext context)
    {
        // No additional values needed
    }

    public IEnumerable<string> ExpandViewLocations(ViewLocationExpanderContext context, IEnumerable<string> viewLocations)
    {
        // Only apply to Quote controller
        if (context.ControllerName != "Quote")
        {
            return viewLocations;
        }
        
        // Add module view locations for Quote controller
        var moduleLocations = new List<string>
        {
            "/Modules/Quotes/Views/{0}.cshtml",
            "/Modules/Quotes/Views/Shared/{0}.cshtml"
        };

        return moduleLocations.Concat(viewLocations);
    }
}
