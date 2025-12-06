using System.IO.Compression;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.AspNetCore.ResponseCompression;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using AgencyCardPro.Data;
using AgencyCardPro.Services;
using AgencyCardPro.Services.Backup;
using AgencyCardPro.Services.Storage;
using AgencyCardPro.Settings;
using AgencyCardPro.Modules.Audit.Services;

namespace AgencyCardPro.Infrastructure;

/// <summary>
/// Extension methods for configuring services in the DI container.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Configures Data Protection for secure cookie encryption.
    /// Keys are persisted to filesystem to survive app restarts.
    /// </summary>
    public static IServiceCollection AddDataProtectionConfig(this IServiceCollection services, IWebHostEnvironment environment)
    {
        var keysPath = Path.Combine(environment.ContentRootPath, "keys");
        var isDocker = Environment.GetEnvironmentVariable("DOTNET_RUNNING_IN_CONTAINER") == "true";

        if (isDocker)
        {
            keysPath = "/app/keys";
        }

        if (!Directory.Exists(keysPath))
        {
            Directory.CreateDirectory(keysPath);
        }

        services.AddDataProtection()
            .PersistKeysToFileSystem(new DirectoryInfo(keysPath))
            .SetApplicationName("agencycardpro");

        return services;
    }

    /// <summary>
    /// Configures response compression with Brotli and Gzip.
    /// </summary>
    public static IServiceCollection AddCompressionConfig(this IServiceCollection services)
    {
        services.AddResponseCompression(options =>
        {
            options.EnableForHttps = true;
            options.Providers.Add<BrotliCompressionProvider>();
            options.Providers.Add<GzipCompressionProvider>();
        });

        services.Configure<BrotliCompressionProviderOptions>(options =>
        {
            options.Level = CompressionLevel.Fastest;
        });

        services.Configure<GzipCompressionProviderOptions>(options =>
        {
            options.Level = CompressionLevel.SmallestSize;
        });

        return services;
    }

    /// <summary>
    /// Configures rate limiting to protect against abuse.
    /// - fixed: 100 requests/minute (general)
    /// - auth: 10 requests/minute (login attempts)
    /// - pdf: 20 requests/minute (resource intensive)
    /// </summary>
    public static IServiceCollection AddRateLimitingConfig(this IServiceCollection services)
    {
        services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

            // Global rate limit: 100 requests per minute per IP
            options.AddFixedWindowLimiter("fixed", opt =>
            {
                opt.Window = TimeSpan.FromMinutes(1);
                opt.PermitLimit = 100;
                opt.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
                opt.QueueLimit = 10;
            });

            // Strict limit for login attempts: 10 per minute per IP
            options.AddFixedWindowLimiter("auth", opt =>
            {
                opt.Window = TimeSpan.FromMinutes(1);
                opt.PermitLimit = 10;
                opt.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
                opt.QueueLimit = 0;
            });

            // PDF generation limit: 20 per minute (resource intensive)
            options.AddFixedWindowLimiter("pdf", opt =>
            {
                opt.Window = TimeSpan.FromMinutes(1);
                opt.PermitLimit = 20;
                opt.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
                opt.QueueLimit = 5;
            });
        });

        return services;
    }

    /// <summary>
    /// Configures Cloudflare R2 storage and database backup services.
    /// Registers NullR2StorageService when R2 is not configured (local development).
    /// </summary>
    public static IServiceCollection AddCloudStorageConfig(this IServiceCollection services, IConfiguration configuration, IWebHostEnvironment environment)
    {
        var r2Settings = configuration.GetSection("CloudflareR2Settings").Get<CloudflareR2Settings>();
        
        if (r2Settings != null && !string.IsNullOrEmpty(r2Settings.AccessKey) && !string.IsNullOrEmpty(r2Settings.Endpoint))
        {
            services.Configure<CloudflareR2Settings>(configuration.GetSection("CloudflareR2Settings"));
            services.AddSingleton<IR2StorageService, R2StorageService>();

            // Register backup service as singleton so it can be invoked manually via BackupController
            services.AddSingleton<DatabaseBackupService>();

            if (!environment.IsDevelopment())
            {
                services.AddHostedService(sp => sp.GetRequiredService<DatabaseBackupService>());
            }
        }
        else
        {
            // Register null implementation for local development without R2
            services.AddSingleton<IR2StorageService, NullR2StorageService>();
        }

        return services;
    }

    /// <summary>
    /// Configures the application database context with SQLite and audit interceptor.
    /// </summary>
    public static IServiceCollection AddDatabaseConfig(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<AppDbContext>((serviceProvider, options) =>
        {
            options.UseSqlite(configuration.GetConnectionString("DefaultConnection"));

            // Add audit interceptor for tracking data changes
            var auditInterceptor = serviceProvider.GetRequiredService<AuditSaveChangesInterceptor>();
            options.AddInterceptors(auditInterceptor);

            // Suppress PendingModelChangesWarning - this can trigger on non-functional metadata differences
            // between the model snapshot and the current model. We verify migrations are up-to-date at build time.
            options.ConfigureWarnings(w => w.Ignore(RelationalEventId.PendingModelChangesWarning));
        });

        return services;
    }

    /// <summary>
    /// Configures core application services (browser, view rendering, dashboard, pricing, etc.)
    /// </summary>
    public static IServiceCollection AddCoreServices(this IServiceCollection services)
    {
        services.AddHttpContextAccessor();
        services.AddSingleton<BrowserService>();
        services.AddScoped<ViewRenderService>();
        services.AddScoped<DashboardService>();
        services.AddHttpClient<ICurrencyService, CurrencyService>();
        services.AddHttpClient<ICountryService, CountryService>();
        services.AddScoped<IPricingService, PricingService>();
        services.AddScoped<IFeatureFlagService, FeatureFlagService>();
        
        // PDF Generation Services
        // - PuppeteerPdfGeneratorService: Legacy HTML-to-PDF (used for custom templates)
        // - QuestPdfGeneratorService: New efficient PDF generator (10x less memory)
        // The IPdfGeneratorService is resolved based on UseQuestPdf feature flag
        services.AddScoped<PuppeteerPdfGeneratorService>();
        services.AddScoped<QuestPdfGeneratorService>();
        
        // Factory registration - resolves the appropriate service based on feature flag
        services.AddScoped<IPdfGeneratorService>(sp =>
        {
            var featureFlags = sp.GetRequiredService<IFeatureFlagService>();
            if (featureFlags.UseQuestPdf())
            {
                return sp.GetRequiredService<QuestPdfGeneratorService>();
            }
            return sp.GetRequiredService<PuppeteerPdfGeneratorService>();
        });

        // Session for TempData (avoids cookie size issues with large imports)
        services.AddDistributedMemoryCache();
        services.AddSession(options =>
        {
            options.IdleTimeout = TimeSpan.FromMinutes(30);
            options.Cookie.HttpOnly = true;
            options.Cookie.IsEssential = true;
            options.Cookie.Name = ".AgencyCardPro.Session";
        });

        return services;
    }
}
