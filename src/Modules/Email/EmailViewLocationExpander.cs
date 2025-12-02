using Microsoft.AspNetCore.Mvc.Razor;

namespace AgencyCardPro.Modules.Email;

/// <summary>
/// Expands view locations to include the Email module's Views folder.
/// </summary>
public class EmailViewLocationExpander : IViewLocationExpander
{
    public void PopulateValues(ViewLocationExpanderContext context)
    {
        // No values needed
    }

    public IEnumerable<string> ExpandViewLocations(ViewLocationExpanderContext context, IEnumerable<string> viewLocations)
    {
        // Add module view locations for Email controller only
        if (context.ControllerName == "Email")
        {
            var moduleLocations = new[]
            {
                "/Modules/Email/Views/{0}.cshtml",
                "/Modules/Email/Views/Shared/{0}.cshtml"
            };
            
            return moduleLocations.Concat(viewLocations);
        }
        
        return viewLocations;
    }
}
