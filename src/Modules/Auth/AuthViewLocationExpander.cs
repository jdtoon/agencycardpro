using Microsoft.AspNetCore.Mvc.Razor;

namespace AgencyCardPro.Modules.Auth;

/// <summary>
/// Expands view locations to include the Auth module's Views folder.
/// </summary>
public class AuthViewLocationExpander : IViewLocationExpander
{
    public void PopulateValues(ViewLocationExpanderContext context)
    {
        // No values needed
    }

    public IEnumerable<string> ExpandViewLocations(ViewLocationExpanderContext context, IEnumerable<string> viewLocations)
    {
        // Add module view locations for Account controller
        if (context.ControllerName == "Account")
        {
            var moduleLocations = new[]
            {
                "/Modules/Auth/Views/{0}.cshtml",
                "/Modules/Auth/Views/Shared/{0}.cshtml"
            };
            
            return moduleLocations.Concat(viewLocations);
        }
        
        return viewLocations;
    }
}
