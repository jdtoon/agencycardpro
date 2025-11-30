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

        // Check admin status from DATABASE (not just claims) to handle stale cookies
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
                
                // User exists in DB but is not admin - check specific permission
                if (dbUser != null && !user.HasClaim(_permission, "true"))
                {
                    DenyAccess(context);
                    return;
                }
                
                // User exists and has permission (or is checking claim-based)
                if (dbUser != null)
                {
                    return;
                }
            }
        }

        // Fallback: Admin bypasses all permission checks (cookie-based)
        if (user.HasClaim("IsAdmin", "true"))
        {
            return;
        }

        // Check specific permission from claims
        if (!user.HasClaim(_permission, "true"))
        {
            DenyAccess(context);
        }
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
