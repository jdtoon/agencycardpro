using AgencyCardPro.Infrastructure;
using AgencyCardPro.Data;
using AgencyCardPro.Modules.Auth;
using AgencyCardPro.Modules.Inventory;
using AgencyCardPro.Modules.RateCards;
using AgencyCardPro.Modules.Quotes;
using AgencyCardPro.Modules.Settings;
using AgencyCardPro.Modules.Audit;
using AgencyCardPro.Modules.Email;
using AgencyCardPro.Modules.Clients;
using AgencyCardPro.Modules.QuoteTemplates;
using AgencyCardPro.Settings;

var builder = WebApplication.CreateBuilder(args);

// =============================================================================
// INFRASTRUCTURE SERVICES
// =============================================================================

builder.Services.Configure<FeatureFlags>(builder.Configuration.GetSection(FeatureFlags.SectionName));
builder.Services.AddDataProtectionConfig(builder.Environment);
builder.Services.AddCompressionConfig();
builder.Services.AddRateLimitingConfig();
builder.Services.AddCloudStorageConfig(builder.Configuration, builder.Environment);

// =============================================================================
// DATABASE & CORE SERVICES
// =============================================================================

// Audit module must be registered BEFORE AppDbContext so interceptor is available
builder.Services.AddAuditModule(builder.Configuration);
builder.Services.AddDatabaseConfig(builder.Configuration);
builder.Services.AddHealthChecks().AddDbContextCheck<AppDbContext>("database");
builder.Services.AddCoreServices();

// =============================================================================
// DOMAIN MODULES
// =============================================================================

builder.Services.AddAuthModule(builder.Configuration);
builder.Services.AddInventoryModule();
builder.Services.AddRateCardsModule();
builder.Services.AddQuotesModule();
builder.Services.AddSettingsModule();
builder.Services.AddEmailModule(builder.Configuration);
builder.Services.AddClientsModule();
builder.Services.AddQuoteTemplatesModule();

// =============================================================================
// MVC & WEB
// =============================================================================

builder.Services.AddWebOptimizerConfig(builder.Environment);
builder.Services.AddMvcConfig();
builder.Services.AddSwapHtmxConfig();

// =============================================================================
// BUILD & RUN
// =============================================================================

var app = builder.Build();

await app.InitializeDatabaseAsync();
app.ConfigurePipeline();
app.MapEndpoints();

app.Run();

// Make Program class accessible for integration tests
public partial class Program { }
