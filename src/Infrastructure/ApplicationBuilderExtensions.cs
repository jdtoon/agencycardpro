using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.EntityFrameworkCore;
using AgencyCardPro.Data;
using AgencyCardPro.Data.Seeding;
using AgencyCardPro.Modules.Audit;
using AgencyCardPro.Modules.Auth.Entities;
using Microsoft.AspNetCore.Identity;
using Swap.Htmx;

namespace AgencyCardPro.Infrastructure;

/// <summary>
/// Extension methods for configuring the application pipeline.
/// </summary>
public static class ApplicationBuilderExtensions
{
    /// <summary>
    /// Initializes the database: applies migrations, enables WAL, seeds data.
    /// </summary>
    public static async Task InitializeDatabaseAsync(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        if (db.Database.GetPendingMigrations().Any())
        {
            db.Database.Migrate();
        }

        // Enable WAL mode for better concurrent read performance
        await db.Database.ExecuteSqlRawAsync("PRAGMA journal_mode=WAL;");

        // Initialize the audit database (separate from main database)
        await AuditModule.InitializeAuditDatabaseAsync(app.Services);

        // Seed default admin user if no users exist
        await SeedDefaultAdminAsync(scope.ServiceProvider, app.Configuration, app.Logger);

        // Seed demo data if enabled (for development/testing only)
        if (app.Configuration.GetValue<bool>("SeedDemoData"))
        {
            var logger = scope.ServiceProvider.GetRequiredService<ILogger<DemoDataSeeder>>();
            var seeder = new DemoDataSeeder(db, logger);
            await seeder.SeedAsync();
        }
    }

    /// <summary>
    /// Configures the standard middleware pipeline.
    /// </summary>
    public static WebApplication ConfigurePipeline(this WebApplication app)
    {
        app.UseResponseCompression();

        if (!app.Environment.IsDevelopment())
        {
            app.UseExceptionHandler("/Home/Error");
            app.UseHsts();
        }

        app.UseHttpsRedirection();
        app.UseWebOptimizer();
        app.UseStaticFiles();
        app.UseRouting();

        app.UseRateLimiter();

        app.UseAuthentication();
        app.UseAuthorization();

        app.UseSession(); // Session for TempData (import files)
        app.UseSwapHtmx();

        return app;
    }

    /// <summary>
    /// Maps all application endpoints (health checks, controllers).
    /// </summary>
    public static WebApplication MapEndpoints(this WebApplication app)
    {
        // Health check endpoint (no auth required)
        app.MapHealthChecks("/health", new HealthCheckOptions
        {
            ResponseWriter = async (context, report) =>
            {
                context.Response.ContentType = "application/json";
                var result = new
                {
                    status = report.Status.ToString(),
                    checks = report.Entries.Select(e => new
                    {
                        name = e.Key,
                        status = e.Value.Status.ToString(),
                        duration = e.Value.Duration.TotalMilliseconds
                    })
                };
                await context.Response.WriteAsJsonAsync(result);
            }
        });

        app.MapControllerRoute(
            name: "default",
            pattern: "{controller=Home}/{action=Index}/{id?}");

        return app;
    }

    /// <summary>
    /// Seeds the default admin user if no users exist.
    /// </summary>
    private static async Task SeedDefaultAdminAsync(IServiceProvider services, IConfiguration config, ILogger logger)
    {
        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();

        // Check if any users exist
        if (userManager.Users.Any())
        {
            return;
        }

        // Get admin config
        var adminEmail = config["DefaultAdmin:Email"] ?? "admin@agency.local";
        var adminName = config["DefaultAdmin:FullName"] ?? "Administrator";

        // Generate random password
        var random = new Random();
        const string chars = "ABCDEFGHJKLMNPQRSTUVWXYZabcdefghijkmnpqrstuvwxyz23456789";
        var password = new string(Enumerable.Range(0, 12).Select(_ => chars[random.Next(chars.Length)]).ToArray());
        // Ensure at least one digit
        password = password[..8] + random.Next(10, 99).ToString() + password[10..];

        var admin = new ApplicationUser
        {
            UserName = adminEmail,
            Email = adminEmail,
            FullName = adminName,
            IsAdmin = true,
            IsActive = true,
            MustChangePassword = true
        };

        var result = await userManager.CreateAsync(admin, password);

        if (result.Succeeded)
        {
            logger.LogWarning("========================================");
            logger.LogWarning("DEFAULT ADMIN USER CREATED");
            logger.LogWarning("Email: {Email}", adminEmail);
            logger.LogWarning("Password: {Password}", password);
            logger.LogWarning("Please change this password on first login!");
            logger.LogWarning("========================================");
        }
        else
        {
            var errors = string.Join(", ", result.Errors.Select(e => e.Description));
            logger.LogError("Failed to create default admin user: {Errors}", errors);
        }
    }
}
