using AgencyCardPro.Modules.Auth.Entities;
using AgencyCardPro.Modules.Auth.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Razor;

namespace AgencyCardPro.Modules.Auth;

/// <summary>
/// Module registration for Auth (Authentication & Authorization) functionality.
/// </summary>
public static class AuthModule
{
    /// <summary>
    /// Registers auth module services with the DI container.
    /// </summary>
    public static IServiceCollection AddAuthModule(this IServiceCollection services, IConfiguration configuration)
    {
        // Add Identity
        services.AddIdentity<ApplicationUser, IdentityRole>(options =>
        {
            // Password policy
            options.Password.RequireDigit = true;
            options.Password.RequiredLength = 8;
            options.Password.RequireNonAlphanumeric = false;
            options.Password.RequireUppercase = false;
            options.Password.RequireLowercase = false;
            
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
            options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
            options.Cookie.SameSite = SameSiteMode.Lax;
        });

        // Auth services
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IPermissionService, PermissionService>();

        return services;
    }
    
    /// <summary>
    /// Configures Razor view engine to find Auth module views.
    /// </summary>
    public static void ConfigureAuthViews(RazorViewEngineOptions options)
    {
        options.ViewLocationExpanders.Add(new AuthViewLocationExpander());
    }
}
