using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.Sqlite;
using AgencyCardPro.Data;
using AgencyCardPro.Data.Seeding;
using AgencyCardPro.Modules.Audit;
using AgencyCardPro.Modules.Auth.Entities;
using AgencyCardPro.Modules.Email.Services;
using Microsoft.AspNetCore.Identity;
using Swap.Htmx;
using System.Data.Common;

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
                try
                {
                    await db.Database.MigrateAsync();
                }
                catch (SqliteException ex) when (app.Environment.IsDevelopment() && IsBookingsAlreadyExists(ex))
                {
                    // Dev convenience: if a local SQLite DB got into a partially-applied state
                    // (tables created but the migration history row was not written), auto-repair.
                    var repaired = await TryRepairBookingsMigrationHistoryAsync(app, db);
                    if (!repaired)
                    {
                        throw;
                    }

                    await db.Database.MigrateAsync();
                }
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

        // Seed default admin user if no users exist (returns credentials if new user was created)
        var adminCredentials = await SeedDefaultAdminAsync(scope.ServiceProvider, app.Configuration, app.Logger);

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
            await onboardingService.SendOnboardingEmailIfFirstSetupAsync(adminCredentials);
        }
    }

    private static bool IsBookingsAlreadyExists(SqliteException ex)
        => ex.SqliteErrorCode == 1
           && ex.Message.Contains("table \"Bookings\" already exists", StringComparison.OrdinalIgnoreCase);

    private static async Task<bool> TryRepairBookingsMigrationHistoryAsync(WebApplication app, AppDbContext db)
    {
        var pending = (await db.Database.GetPendingMigrationsAsync()).ToList();
        const string bookingsMigrationId = "20251218210322_AddBookingsModule";

        if (!pending.Contains(bookingsMigrationId))
        {
            return false;
        }

        await db.Database.OpenConnectionAsync();
        try
        {
            var connection = db.Database.GetDbConnection();

            var bookingsExists = await TableExistsAsync(connection, "Bookings");
            var bookingItemsExists = await TableExistsAsync(connection, "BookingItems");
            if (!bookingsExists || !bookingItemsExists)
            {
                return false;
            }

            // Ensure history table exists (should already, but keep it safe).
            await ExecuteNonQueryAsync(
                connection,
                "CREATE TABLE IF NOT EXISTS \"__EFMigrationsHistory\" (\"MigrationId\" TEXT NOT NULL CONSTRAINT \"PK___EFMigrationsHistory\" PRIMARY KEY, \"ProductVersion\" TEXT NOT NULL);");

            var productVersion = GetEfCoreProductVersion();
            await ExecuteNonQueryAsync(
                connection,
                "INSERT OR IGNORE INTO \"__EFMigrationsHistory\" (\"MigrationId\", \"ProductVersion\") VALUES ($id, $v);",
                ("$id", bookingsMigrationId),
                ("$v", productVersion));

            app.Logger.LogWarning(
                "Auto-repaired SQLite migration history: marked {MigrationId} as applied because Bookings tables already exist.",
                bookingsMigrationId);

            return true;
        }
        finally
        {
            await db.Database.CloseConnectionAsync();
        }
    }

    private static async Task<bool> TableExistsAsync(DbConnection connection, string tableName)
    {
        await using var cmd = connection.CreateCommand();
        cmd.CommandText = "SELECT COUNT(*) FROM sqlite_master WHERE type='table' AND name=$name;";
        var p = cmd.CreateParameter();
        p.ParameterName = "$name";
        p.Value = tableName;
        cmd.Parameters.Add(p);
        var result = await cmd.ExecuteScalarAsync();
        var count = result switch
        {
            long l => l,
            int i => i,
            _ => Convert.ToInt64(result ?? 0)
        };
        return count > 0;
    }

    private static async Task ExecuteNonQueryAsync(DbConnection connection, string sql, params (string Name, object? Value)[] parameters)
    {
        await using var cmd = connection.CreateCommand();
        cmd.CommandText = sql;
        foreach (var (name, value) in parameters)
        {
            var p = cmd.CreateParameter();
            p.ParameterName = name;
            p.Value = value ?? DBNull.Value;
            cmd.Parameters.Add(p);
        }
        await cmd.ExecuteNonQueryAsync();
    }

    private static string GetEfCoreProductVersion()
    {
        var v = typeof(DbContext).Assembly.GetName().Version;
        if (v is null)
        {
            return "unknown";
        }

        // EF stores ProductVersion like "9.0.11" (no trailing .0).
        return v.Revision <= 0
            ? $"{v.Major}.{v.Minor}.{v.Build}"
            : $"{v.Major}.{v.Minor}.{v.Build}.{v.Revision}";
    }

    /// <summary>
    /// Configures the standard middleware pipeline.
    /// </summary>
    public static WebApplication ConfigurePipeline(this WebApplication app)
    {
        app.UseResponseCompression();

        // Reverse proxy support (Coolify, Traefik, Nginx): must run early
        // so scheme/remote IP are correct for auth cookies and redirects.
        var forwardedHeadersEnabled = app.Configuration.GetValue<bool?>("ForwardedHeaders:Enabled")
            ?? !app.Environment.IsDevelopment();
        if (forwardedHeadersEnabled)
        {
            app.UseForwardedHeaders();
        }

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
    /// Returns credentials if a new admin was created (for onboarding email).
    /// </summary>
    private static async Task<AdminCredentials?> SeedDefaultAdminAsync(IServiceProvider services, IConfiguration config, ILogger logger)
    {
        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();

        // Check if any users exist
        if (userManager.Users.Any())
        {
            return null;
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
            // Log credentials - uses both Console (for Docker) and Logger (for local dev)
            var credentialsMessage = $"""

========================================
  DEFAULT ADMIN USER CREATED
  Email: {adminEmail}
  Password: {passwordString}
  (You must change this on first login)
========================================

""";
            // Console.WriteLine for Docker container logs
            Console.WriteLine(credentialsMessage);
            
            // Also log via ILogger so it shows in dotnet run output
            logger.LogWarning(credentialsMessage);
            
            // Return credentials for onboarding email
            return new AdminCredentials(adminEmail, passwordString);
        }
        else
        {
            var errors = string.Join(", ", result.Errors.Select(e => e.Description));
            logger.LogError("Failed to create default admin user: {Errors}", errors);
        }
        
        return null;
    }
}

/// <summary>
/// Admin credentials for onboarding email.
/// </summary>
public record AdminCredentials(string Email, string Password);
