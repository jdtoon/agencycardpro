using AgencyCardPro.Modules.Auth.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace AgencyCardPro.Infrastructure;

/// <summary>
/// Authorization filter that checks for specific permissions.
/// Redirects to AccessDenied if user lacks the required permission.
/// </summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
public class RequirePermissionAttribute : Attribute, IAuthorizationFilter
{
    private readonly string _permission;

    public RequirePermissionAttribute(string permission)
    {
        _permission = permission;
    }

    public void OnAuthorization(AuthorizationFilterContext context)
    {
        var user = context.HttpContext.User;

        // Not authenticated
        if (user.Identity?.IsAuthenticated != true)
        {
            context.Result = new ChallengeResult();
            return;
        }

        // Admin bypasses all permission checks
        if (user.HasClaim("IsAdmin", "true"))
        {
            return;
        }

        // Check specific permission
        if (!user.HasClaim(_permission, "true"))
        {
            // For HTMX requests, return 403 with redirect header
            if (context.HttpContext.Request.Headers.ContainsKey("HX-Request"))
            {
                context.HttpContext.Response.Headers["HX-Redirect"] = "/Account/AccessDenied";
                context.Result = new StatusCodeResult(403);
            }
            else
            {
                context.Result = new RedirectToActionResult("AccessDenied", "Account", null);
            }
        }
    }
}

/// <summary>
/// Filter factory for RequirePermission to allow constructor injection.
/// Usage: [TypeFilter(typeof(RequirePermissionFilter), Arguments = new object[] { "CanAccessSettings" })]
/// </summary>
public class RequirePermissionFilter : IAuthorizationFilter
{
    private readonly string _permission;
    private readonly IPermissionService _permissionService;

    public RequirePermissionFilter(string permission, IPermissionService permissionService)
    {
        _permission = permission;
        _permissionService = permissionService;
    }

    public void OnAuthorization(AuthorizationFilterContext context)
    {
        var user = context.HttpContext.User;

        // Not authenticated
        if (user.Identity?.IsAuthenticated != true)
        {
            context.Result = new ChallengeResult();
            return;
        }

        // Admin bypasses all permission checks
        if (_permissionService.IsAdmin)
        {
            return;
        }

        // Check specific permission based on claim
        if (!user.HasClaim(_permission, "true"))
        {
            // For HTMX requests, return 403 with redirect header
            if (context.HttpContext.Request.Headers.ContainsKey("HX-Request"))
            {
                context.HttpContext.Response.Headers["HX-Redirect"] = "/Account/AccessDenied";
                context.Result = new StatusCodeResult(403);
            }
            else
            {
                context.Result = new RedirectToActionResult("AccessDenied", "Account", null);
            }
        }
    }
}
