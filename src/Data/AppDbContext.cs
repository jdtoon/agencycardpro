using AgencyCardPro.Data.Configurations;
using AgencyCardPro.Data.Seeding;
using AgencyCardPro.Modules.Auth.Entities;
using AgencyCardPro.Modules.Branding.Entities;
using AgencyCardPro.Modules.Clients.Entities;
using AgencyCardPro.Modules.Bookings.Entities;
using AgencyCardPro.Modules.Email.Entities;
using AgencyCardPro.Modules.Email.Services;
using AgencyCardPro.Modules.Inventory.Entities;
using AgencyCardPro.Modules.Quotes.Entities;
using AgencyCardPro.Modules.RateCards.Entities;
using AgencyCardPro.Modules.Settings.Entities;
using AgencyCardPro.Modules.SupplierPayments.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace AgencyCardPro.Data;

public class AppDbContext : IdentityDbContext<ApplicationUser>
{
    private readonly IHttpContextAccessor? _httpContextAccessor;

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public AppDbContext(DbContextOptions<AppDbContext> options, IHttpContextAccessor httpContextAccessor) : base(options)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    #region DbSets

    // Master Data
    public DbSet<RoomType> RoomTypes { get; set; }
    public DbSet<MealPlan> MealPlans { get; set; }
    public DbSet<Currency> Currencies { get; set; }
    public DbSet<Destination> Destinations { get; set; }
    public DbSet<Supplier> Suppliers { get; set; }
    public DbSet<RateCategory> RateCategories { get; set; }

    // Settings
    public DbSet<AgencySettings> AgencySettings { get; set; }

    // Inventory
    public DbSet<InventoryItem> InventoryItems { get; set; }

    // Rate Cards
    public DbSet<RateCard> RateCards { get; set; }
    public DbSet<RateSeason> RateSeasons { get; set; }
    public DbSet<RoomRate> RoomRates { get; set; }
    public DbSet<RateCardTemplate> RateCardTemplates { get; set; }

    // Quotes
    public DbSet<Quote> Quotes { get; set; }
    public DbSet<QuoteLineItem> QuoteLineItems { get; set; }
    public DbSet<QuoteRateCard> QuoteRateCards { get; set; }
    public DbSet<QuoteVersion> QuoteVersions { get; set; }
    public DbSet<QuoteEmailLog> QuoteEmailLogs { get; set; }

    // Clients
    public DbSet<Client> Clients { get; set; }
    public DbSet<ClientContact> ClientContacts { get; set; }
    public DbSet<PricingTier> PricingTiers { get; set; }
    
    // Bookings
    public DbSet<Booking> Bookings { get; set; }
    public DbSet<BookingItem> BookingItems { get; set; }
    public DbSet<BookingPayment> BookingPayments { get; set; }
    public DbSet<RoomingListEntry> RoomingListEntries { get; set; }
    public DbSet<SupplierPayment> SupplierPayments { get; set; }
    public DbSet<SupplierPaymentAllocation> SupplierPaymentAllocations { get; set; }

    // Invoicing
    public DbSet<AgencyCardPro.Modules.Invoicing.Entities.Invoice> Invoices { get; set; }
    public DbSet<AgencyCardPro.Modules.Invoicing.Entities.InvoiceLine> InvoiceLines { get; set; }

    // System
    public DbSet<SystemSetting> SystemSettings { get; set; }

    #endregion

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        ApplyAuditFields();
        return await base.SaveChangesAsync(cancellationToken);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Apply all entity configurations
        modelBuilder.ApplyAppConfigurations();

        // Seed master data
        MasterDataSeeder.Seed(modelBuilder);
    }

    private void ApplyAuditFields()
    {
        var userId = _httpContextAccessor?.HttpContext?.User?
            .FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        var now = DateTime.UtcNow;

        foreach (var entry in ChangeTracker.Entries<IAuditableEntity>())
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    entry.Entity.CreatedByUserId = userId;
                    entry.Entity.CreatedAt = now;
                    break;

                case EntityState.Modified:
                    entry.Entity.ModifiedByUserId = userId;
                    entry.Entity.UpdatedAt = now;
                    break;
            }
        }
    }
}
