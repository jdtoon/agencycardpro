using Swap.Htmx;
using AgencyCardPro.Data;
using AgencyCardPro.Data.Seeding;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.ResponseCompression;
using Microsoft.AspNetCore.RateLimiting;
using System.IO.Compression;
using System.Threading.RateLimiting;
using AgencyCardPro.Settings;
using AgencyCardPro.Services;
using AgencyCardPro.Services.Storage;
using AgencyCardPro.Services.Backup;
using AgencyCardPro.Modules.Auth;
using AgencyCardPro.Modules.Auth.Entities;
using AgencyCardPro.Modules.Inventory;
using AgencyCardPro.Modules.RateCards;
using AgencyCardPro.Modules.Quotes;
using AgencyCardPro.Modules.Branding;
using AgencyCardPro.Modules.Settings;
using AgencyCardPro.Modules.Audit;
using AgencyCardPro.Modules.Email;
using AgencyCardPro.Modules.Clients;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using WebOptimizer;

var builder = WebApplication.CreateBuilder(args);

// Configure Data Protection
var keysPath = Path.Combine(builder.Environment.ContentRootPath, "keys");
var isDocker = Environment.GetEnvironmentVariable("DOTNET_RUNNING_IN_CONTAINER") == "true";

if (isDocker)
{
    keysPath = "/app/keys";
}

if (!Directory.Exists(keysPath))
{
    Directory.CreateDirectory(keysPath);
}

builder.Services.AddDataProtection()
    .PersistKeysToFileSystem(new DirectoryInfo(keysPath))
    .SetApplicationName("agencycardpro");

// Compression
builder.Services.AddResponseCompression(options =>
{
    options.EnableForHttps = true;
    options.Providers.Add<BrotliCompressionProvider>();
    options.Providers.Add<GzipCompressionProvider>();
});

builder.Services.Configure<BrotliCompressionProviderOptions>(options =>
{
    options.Level = CompressionLevel.Fastest;
});

builder.Services.Configure<GzipCompressionProviderOptions>(options =>
{
    options.Level = CompressionLevel.SmallestSize;
});

// Rate Limiting - protect against abuse
builder.Services.AddRateLimiter(options =>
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

// Only register R2 services if configuration is present to prevent startup crashes
var r2Settings = builder.Configuration.GetSection("CloudflareR2Settings").Get<CloudflareR2Settings>();
if (r2Settings != null && !string.IsNullOrEmpty(r2Settings.AccessKey) && !string.IsNullOrEmpty(r2Settings.Endpoint))
{
    builder.Services.Configure<CloudflareR2Settings>(builder.Configuration.GetSection("CloudflareR2Settings"));
    builder.Services.AddSingleton<IR2StorageService, R2StorageService>();
    
    // Register backup service as singleton so it can be invoked manually via BackupController
    builder.Services.AddSingleton<DatabaseBackupService>();

    if (!builder.Environment.IsDevelopment())
    {
        builder.Services.AddHostedService(sp => sp.GetRequiredService<DatabaseBackupService>());
    }
}

// Add services to the container.
builder.Services.AddHttpContextAccessor();

// === MODULE: Audit (must be registered BEFORE AppDbContext so interceptor is available) ===
builder.Services.AddAuditModule(builder.Configuration);

builder.Services.AddDbContext<AppDbContext>((serviceProvider, options) =>
{
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection"));
    
    // Add audit interceptor for tracking data changes
    var auditInterceptor = serviceProvider.GetRequiredService<AgencyCardPro.Modules.Audit.Services.AuditSaveChangesInterceptor>();
    options.AddInterceptors(auditInterceptor);
});

// Health Checks
builder.Services.AddHealthChecks()
    .AddDbContextCheck<AppDbContext>("database");

// === MODULE: Auth (Authentication & Authorization) ===
builder.Services.AddAuthModule(builder.Configuration);

builder.Services.AddSingleton<BrowserService>();
builder.Services.AddScoped<ViewRenderService>();
builder.Services.AddScoped<DashboardService>();
builder.Services.AddHttpClient<ICurrencyService, CurrencyService>();
builder.Services.AddHttpClient<ICountryService, CountryService>();
builder.Services.AddScoped<IPricingService, PricingService>();

// Domain Services
builder.Services.AddInventoryModule();
builder.Services.AddRateCardsModule();
builder.Services.AddQuotesModule();

// === MODULE: Settings (Master Data) ===
builder.Services.AddSettingsModule();

// === MODULE: Email (Amazon SES) ===
builder.Services.AddEmailModule(builder.Configuration);

// === MODULE: Clients ===
builder.Services.AddClientsModule();

// NOTE: Audit module registered earlier (before AppDbContext) so interceptor is available

// WebOptimizer - CSS and JS bundling and minification
builder.Services.AddWebOptimizer(pipeline =>
{
    // Bundle all CSS files into a single minified file
    pipeline.AddCssBundle("/css/bundle.css",
        "css/base.css",
        "css/layout.css",
        "css/components.css",
        "css/forms.css",
        "css/quote-builder.css",
        "css/responsive.css",
        "css/shortcuts.css",
        "css/dashboard.css",
        "css/users.css",
        "css/branding.css",
        "css/audit.css"
    ).MinifyCss();
    
    // Bundle all JS files into a single minified file
    pipeline.AddJavaScriptBundle("/js/bundle.js",
        "js/layout.js",
        "js/rate-cards.js",
        "js/settings.js",
        "js/quote-builder.js",
        "js/branding.js"
    ).MinifyJavaScript();
    
    // Separate auth CSS bundle (used only on auth pages)
    pipeline.AddCssBundle("/css/auth.css",
        "css/auth.css"
    ).MinifyCss();
});

builder.Services.AddControllersWithViews(options =>
{
    // Accept both 123.45 and 123,45 for decimal inputs
    options.ModelBinderProviders.Insert(0, new AgencyCardPro.Infrastructure.InvariantDecimalModelBinderProvider());
    
    // === MODULE: Branding ===
    BrandingModule.ConfigureBrandingMvc(options);
}).AddRazorOptions(options =>
{
    // === MODULE: Views ===
    AuthModule.ConfigureAuthViews(options);
    BrandingModule.ConfigureBrandingViews(options);
    SettingsModule.ConfigureSettingsViews(options);
    InventoryModule.ConfigureInventoryViews(options);
    RateCardsModule.ConfigureRateCardsViews(options);
    QuotesModule.ConfigureQuotesViews(options);
    AuditModule.ConfigureAuditViews(options);
    EmailModule.ConfigureEmailViews(options);
    ClientsModule.ConfigureClientsViews(options);
});
builder.Services.AddSwapHtmx(options =>
{
    options.AddConfig<AgencyCardPro.Modules.Auth.Events.AuthEventConfig>();
    options.AddConfig<AgencyCardPro.Modules.Inventory.Events.InventoryEventConfig>();
    options.AddConfig<AgencyCardPro.Modules.RateCards.Events.RateCardEventConfig>();
    options.AddConfig<AgencyCardPro.Modules.Quotes.Events.QuoteEventConfig>();
    options.AddConfig<AgencyCardPro.Modules.Settings.Events.SettingsEventConfig>();
    options.AddConfig<AgencyCardPro.Modules.Branding.Events.BrandingEventConfig>();
    options.AddConfig<AgencyCardPro.Modules.Audit.Events.AuditEventConfig>();
    options.AddConfig<AgencyCardPro.Modules.Email.Events.EmailEventConfig>();
    options.AddConfig<AgencyCardPro.Modules.Clients.Events.ClientEventConfig>();
});

var app = builder.Build();

app.UseResponseCompression();

// Ensure database is created and migrations are applied
using (var scope = app.Services.CreateScope())
{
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
        seeder.SeedAsync().GetAwaiter().GetResult();
    }
}

// Configure the HTTP request pipeline.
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

app.UseSwapHtmx();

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

// app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
    // .WithStaticAssets();

app.Run();

// === Helper: Seed default admin user ===
static async Task SeedDefaultAdminAsync(IServiceProvider services, IConfiguration config, ILogger logger)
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
};
