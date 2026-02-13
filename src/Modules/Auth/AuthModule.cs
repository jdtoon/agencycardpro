using AgencyCardPro.Modules.Auth.Entities;
using AgencyCardPro.Modules.Auth.Events;
using AgencyCardPro.Modules.Auth.Services;
using AgencyCardPro.Infrastructure;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;

namespace AgencyCardPro.Modules.Auth;

/// <summary>
/// Module registration for Auth (Authentication & Authorization) functionality.
/// </summary>
public static class AuthModule
{
    public static ModuleManifest Manifest => new(
        "Auth",
        (services, configuration, environment) => services.AddAuthModule(configuration, environment),
        GetSwapEventConfigurations(),
        GetViewLocationMappings());

    private static IReadOnlyDictionary<string, (string ModuleName, string? SubFolder)> GetViewLocationMappings() =>
        new Dictionary<string, (string ModuleName, string? SubFolder)>(StringComparer.OrdinalIgnoreCase)
        {
            ["Account"] = ("Auth", null)
        };

    private static IReadOnlyList<Type> GetSwapEventConfigurations() =>
        new[] { typeof(AuthEventConfig) };

    /// <summary>
    /// Password policy constants for UI display.
    /// </summary>
    public static class PasswordPolicy
    {
        public const int MinLength = 10;
        public const bool RequireDigit = true;
        public const bool RequireUppercase = true;
        public const bool RequireLowercase = true;
        public const bool RequireNonAlphanumeric = true;
        
        public static string GetRequirementsText() =>
            $"At least {MinLength} characters with uppercase, lowercase, number, and special character";
    }

    /// <summary>
    /// Registers auth module services with the DI container.
    /// </summary>
    public static IServiceCollection AddAuthModule(this IServiceCollection services, IConfiguration configuration, IWebHostEnvironment environment)
    {
        // Add Identity
        services.AddIdentity<ApplicationUser, IdentityRole>(options =>
        {
            // Password policy - strong requirements for production
            options.Password.RequireDigit = PasswordPolicy.RequireDigit;
            options.Password.RequiredLength = PasswordPolicy.MinLength;
            options.Password.RequireNonAlphanumeric = PasswordPolicy.RequireNonAlphanumeric;
            options.Password.RequireUppercase = PasswordPolicy.RequireUppercase;
            options.Password.RequireLowercase = PasswordPolicy.RequireLowercase;
            
            // Lockout
            options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
            options.Lockout.MaxFailedAccessAttempts = 5;
            
            // User
            options.User.RequireUniqueEmail = true;
            options.SignIn.RequireConfirmedAccount = false;
        })
        .AddEntityFrameworkStores<Data.AppDbContext>()
        .AddDefaultTokenProviders();

        // Cookie configuration
        services.ConfigureApplicationCookie(options =>
        {
            options.Cookie.Name = ".AgencyCardPro.Auth";
            options.LoginPath = "/Account/Login";
            options.LogoutPath = "/Account/Logout";
            options.AccessDeniedPath = "/Account/AccessDenied";
            options.ExpireTimeSpan = TimeSpan.FromDays(14);
            options.SlidingExpiration = true;
            options.Cookie.HttpOnly = true;
            // Behind Coolify/reverse-proxy, app traffic is often HTTP internally.
            // In production we still want Secure cookies because the external scheme is HTTPS.
            options.Cookie.SecurePolicy = environment.IsDevelopment()
                ? CookieSecurePolicy.SameAsRequest
                : CookieSecurePolicy.Always;
            options.Cookie.SameSite = SameSiteMode.Lax;

            // Handle invalid/corrupted cookies AND stale user sessions gracefully
            options.Events.OnValidatePrincipal = async context =>
            {
                // If the principal is null or identity is not authenticated,
                // the cookie is likely corrupted or encrypted with an old key
                if (context.Principal?.Identity?.IsAuthenticated != true)
                {
                    context.RejectPrincipal();
                    await context.HttpContext.SignOutAsync();
                    return;
                }

                // CRITICAL: Validate that the user still exists in the database
                // This handles the case where DB was reset but cookie persists
                var userManager = context.HttpContext.RequestServices.GetRequiredService<UserManager<ApplicationUser>>();
                var userId = context.Principal.FindFirst(ClaimTypes.NameIdentifier)?.Value;

                if (string.IsNullOrWhiteSpace(userId))
                {
                    context.RejectPrincipal();
                    await context.HttpContext.SignOutAsync();
                    return;
                }

                var user = await userManager.FindByIdAsync(userId);
                if (user == null)
                {
                    // User no longer exists (DB was reset) - clear the stale cookie
                    context.RejectPrincipal();
                    await context.HttpContext.SignOutAsync();
                    return;
                }

                // Check if user is still active
                if (!user.IsActive)
                {
                    context.RejectPrincipal();
                    await context.HttpContext.SignOutAsync();
                    return;
                }

                // User exists and is active - allow the request to proceed
            };
        });

        // Auth services
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IPermissionService, PermissionService>();

        return services;
    }
}
