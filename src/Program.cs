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
builder.Services.AddControllersWithViews(options =>
{
    // Accept both 123.45 and 123,45 for decimal inputs
    options.ModelBinderProviders.Insert(0, new AgencyCardPro.Infrastructure.InvariantDecimalModelBinderProvider());
});
builder.Services.AddSwapHtmx(options =>
{
    options.AddConfig<AgencyCardPro.Events.InventoryEventConfig>();
    options.AddConfig<AgencyCardPro.Events.SettingsEventConfig>();
    options.AddConfig<AgencyCardPro.Events.RateCardEventConfig>();
});

var app = builder.Build();

app.UseResponseCompression();

// Ensure database is created and apply data fixes
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    if (db.Database.GetPendingMigrations().Any())
    {
        db.Database.Migrate();
    }
    
    // Fix: Set IsIncluded = true for any existing RoomRates that defaulted to false
    await db.Database.ExecuteSqlRawAsync("UPDATE RoomRates SET IsIncluded = 1 WHERE IsIncluded = 0");
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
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
