using AgencyCardPro.Infrastructure;
using AgencyCardPro.Data;
using AgencyCardPro.Modules.Auth;
using AgencyCardPro.Modules.Inventory;
using AgencyCardPro.Modules.RateCards;
using AgencyCardPro.Modules.Quotes;
using AgencyCardPro.Modules.Bookings;
using AgencyCardPro.Modules.Settings;
using AgencyCardPro.Modules.Audit;
using AgencyCardPro.Modules.Email;
using AgencyCardPro.Modules.Clients;
using AgencyCardPro.Modules.SupplierPayments;
using AgencyCardPro.Modules.Calendar;
using AgencyCardPro.Modules.Invoicing;
using AgencyCardPro.Modules.WhatsApp;
using AgencyCardPro.Modules.Dashboard;
using AgencyCardPro.Modules.PlatformOps;
using AgencyCardPro.Modules.Onboarding;
using AgencyCardPro.Settings;

var builder = WebApplication.CreateBuilder(args);

// =============================================================================
// INFRASTRUCTURE SERVICES
// =============================================================================

builder.Services.Configure<FeatureFlags>(builder.Configuration.GetSection(FeatureFlags.SectionName));
builder.Services.AddDataProtectionConfig(builder.Environment);
builder.Services.AddForwardedHeadersConfig(builder.Configuration, builder.Environment);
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
builder.Services.AddCoreServices(builder.Environment);

// =============================================================================
// DOMAIN MODULES
// =============================================================================

builder.Services.AddAuthModule(builder.Configuration, builder.Environment);
builder.Services.AddInventoryModule();
builder.Services.AddRateCardsModule();
builder.Services.AddQuotesModule();
builder.Services.AddBookingsModule();
builder.Services.AddSettingsModule();
builder.Services.AddEmailModule(builder.Configuration);
builder.Services.AddClientsModule();
builder.Services.AddSupplierPaymentsModule();
builder.Services.AddCalendarModule();
builder.Services.AddInvoicingModule();
builder.Services.AddWhatsAppModule(builder.Configuration);
builder.Services.AddDashboardModule();
builder.Services.AddPlatformOpsModule();
builder.Services.AddOnboardingModule();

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
