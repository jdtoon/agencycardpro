using AgencyCardPro.Modules.Auth.Entities;
using AgencyCardPro.Modules.Auth.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Security.Claims;

namespace AgencyCardPro.Infrastructure;

/// <summary>
/// Authorization filter that checks for specific permissions.
/// Redirects to AccessDenied if user lacks the required permission.
/// IMPORTANT: Checks database for admin status to handle stale cookies after app restart.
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

        // Option A (simplified): only enforce explicit admin-only gates.
        // Everything else is available to any authenticated user.
        if (!string.Equals(_permission, "IsAdmin", StringComparison.Ordinal))
        {
            return;
        }

        // Enforce admin status from DATABASE (not just claims) to handle stale cookies
        // This is important when app restarts and database is recreated but cookie persists
        var userManager = context.HttpContext.RequestServices.GetService<UserManager<ApplicationUser>>();
        if (userManager != null)
        {
            var userId = user.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!string.IsNullOrEmpty(userId))
            {
                var dbUser = userManager.FindByIdAsync(userId).GetAwaiter().GetResult();
                if (dbUser?.IsAdmin == true)
                {
                    return; // Admin bypasses all permission checks
                }

                DenyAccess(context);
                return;
            }
        }

        // Fallback: cookie/claim-based admin
        if (user.HasClaim("IsAdmin", "true")) return;

        DenyAccess(context);
    }
    
    private void DenyAccess(AuthorizationFilterContext context)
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

        // Option A: only enforce explicit admin-only gates.
        if (!string.Equals(_permission, "IsAdmin", StringComparison.Ordinal))
        {
            return;
        }

        // Enforce admin status
        if (_permissionService.IsAdmin) return;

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
