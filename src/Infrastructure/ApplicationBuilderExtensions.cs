using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.EntityFrameworkCore;
using AgencyCardPro.Data;
using AgencyCardPro.Data.Seeding;
using AgencyCardPro.Modules.Audit;
using AgencyCardPro.Modules.Auth.Entities;
using AgencyCardPro.Modules.Email.Services;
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

        // Skip migrations and WAL for InMemory database (used in tests)
        var isInMemory = db.Database.ProviderName == "Microsoft.EntityFrameworkCore.InMemory";
        
        if (!isInMemory)
        {
            if (db.Database.GetPendingMigrations().Any())
            {
                db.Database.Migrate();
            }

            // Enable WAL mode for better concurrent read performance
            await db.Database.ExecuteSqlRawAsync("PRAGMA journal_mode=WAL;");

            // Initialize the audit database (separate from main database)
            await AuditModule.InitializeAuditDatabaseAsync(app.Services);
        }
        else
        {
            // For InMemory, just ensure the schema is created
            await db.Database.EnsureCreatedAsync();
        }

        // Seed default admin user if no users exist
        await SeedDefaultAdminAsync(scope.ServiceProvider, app.Configuration, app.Logger);

        // Seed demo data if enabled (for development/testing only)
        if (app.Configuration.GetValue<bool>("SeedDemoData"))
        {
            var logger = scope.ServiceProvider.GetRequiredService<ILogger<DemoDataSeeder>>();
            var seeder = new DemoDataSeeder(db, logger);
            await seeder.SeedAsync();
        }

        // Send onboarding email if first setup (only runs once)
        if (!isInMemory)
        {
            var onboardingService = scope.ServiceProvider.GetRequiredService<IOnboardingEmailService>();
            await onboardingService.SendOnboardingEmailIfFirstSetupAsync();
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

        // Security Headers (CSP, X-Frame-Options, etc.)
        app.UseSecurityHeaders();

        // Handle corrupted auth cookies gracefully
        app.UseCookieErrorHandling();

        // Custom status code pages (404, 403, etc.)
        app.UseStatusCodePagesWithReExecute("/Home/StatusCode", "?code={0}");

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

        // Generate strong random password that meets policy requirements
        var random = new Random();
        const string upperChars = "ABCDEFGHJKLMNPQRSTUVWXYZ";
        const string lowerChars = "abcdefghjkmnpqrstuvwxyz";
        const string digitChars = "23456789";
        const string specialChars = "!@#$%&*";
        
        // Ensure password has all required character types
        var password = new char[12];
        password[0] = upperChars[random.Next(upperChars.Length)];
        password[1] = upperChars[random.Next(upperChars.Length)];
        password[2] = lowerChars[random.Next(lowerChars.Length)];
        password[3] = lowerChars[random.Next(lowerChars.Length)];
        password[4] = lowerChars[random.Next(lowerChars.Length)];
        password[5] = lowerChars[random.Next(lowerChars.Length)];
        password[6] = digitChars[random.Next(digitChars.Length)];
        password[7] = digitChars[random.Next(digitChars.Length)];
        password[8] = specialChars[random.Next(specialChars.Length)];
        password[9] = lowerChars[random.Next(lowerChars.Length)];
        password[10] = upperChars[random.Next(upperChars.Length)];
        password[11] = digitChars[random.Next(digitChars.Length)];
        
        // Shuffle the password to randomize character positions
        for (int i = password.Length - 1; i > 0; i--)
        {
            int j = random.Next(i + 1);
            (password[i], password[j]) = (password[j], password[i]);
        }
        
        var passwordString = new string(password);

        var admin = new ApplicationUser
        {
            UserName = adminEmail,
            Email = adminEmail,
            FullName = adminName,
            IsAdmin = true,
            IsActive = true,
            MustChangePassword = true
        };

        var result = await userManager.CreateAsync(admin, passwordString);

        if (result.Succeeded)
        {
            // Log to console (not persisted) for initial setup only
            Console.WriteLine();
            Console.WriteLine("========================================");
            Console.WriteLine("  DEFAULT ADMIN USER CREATED");
            Console.WriteLine($"  Email: {adminEmail}");
            Console.WriteLine($"  Password: {passwordString}");
            Console.WriteLine("  (You must change this on first login)");
            Console.WriteLine("========================================");
            Console.WriteLine();
            
            logger.LogInformation("Default admin user created: {Email}", adminEmail);
        }
        else
        {
            var errors = string.Join(", ", result.Errors.Select(e => e.Description));
            logger.LogError("Failed to create default admin user: {Errors}", errors);
        }
    }
}
