using Swap.Htmx;
using AgencyCardPro.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.ResponseCompression;
using System.IO.Compression;
using AgencyCardPro.Settings;
using AgencyCardPro.Services;
using AgencyCardPro.Services.Storage;
using AgencyCardPro.Services.Backup;
using AgencyCardPro.Modules.Inventory;
using AgencyCardPro.Modules.RateCards;
using AgencyCardPro.Modules.Quotes;
using AgencyCardPro.Modules.Branding;
using AgencyCardPro.Modules.Settings;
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

// Only register R2 services if configuration is present to prevent startup crashes
var r2Settings = builder.Configuration.GetSection("CloudflareR2Settings").Get<CloudflareR2Settings>();
if (r2Settings != null && !string.IsNullOrEmpty(r2Settings.AccessKey) && !string.IsNullOrEmpty(r2Settings.Endpoint))
{
    builder.Services.AddSingleton<IR2StorageService, R2StorageService>();

    if (!builder.Environment.IsDevelopment())
    {
        builder.Services.AddHostedService<DatabaseBackupService>();
    }
}

// Add services to the container.
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddSingleton<BrowserService>();
builder.Services.AddScoped<ViewRenderService>();
builder.Services.AddHttpClient<ICurrencyService, CurrencyService>();
builder.Services.AddHttpClient<ICountryService, CountryService>();
builder.Services.AddScoped<IPricingService, PricingService>();

// Domain Services
builder.Services.AddInventoryModule();
builder.Services.AddRateCardsModule();
builder.Services.AddQuotesModule();

// === MODULE: Settings (Master Data) ===
builder.Services.AddSettingsModule();

// WebOptimizer - CSS bundling and minification
builder.Services.AddWebOptimizer(pipeline =>
{
    // Bundle all CSS files into a single minified file
    pipeline.AddCssBundle("/css/bundle.css",
        "css/base.css",
        "css/layout.css",
        "css/components.css",
        "css/forms.css",
        "css/quote-builder.css",
        "css/responsive.css"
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
    BrandingModule.ConfigureBrandingViews(options);
    SettingsModule.ConfigureSettingsViews(options);
    InventoryModule.ConfigureInventoryViews(options);
    RateCardsModule.ConfigureRateCardsViews(options);
    QuotesModule.ConfigureQuotesViews(options);
});
builder.Services.AddSwapHtmx(options =>
{
    options.AddConfig<AgencyCardPro.Modules.Inventory.Events.InventoryEventConfig>();
    options.AddConfig<AgencyCardPro.Modules.RateCards.Events.RateCardEventConfig>();
    options.AddConfig<AgencyCardPro.Modules.Quotes.Events.QuoteEventConfig>();
    options.AddConfig<AgencyCardPro.Modules.Settings.Events.SettingsEventConfig>();
    options.AddConfig<AgencyCardPro.Modules.Branding.Events.BrandingEventConfig>();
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

app.UseSwapHtmx();

app.UseAuthorization();

// app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
    // .WithStaticAssets();

app.Run();
