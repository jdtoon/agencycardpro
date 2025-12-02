using AgencyCardPro.Modules.Auth.Entities;
using AgencyCardPro.Modules.Branding.Entities;
using AgencyCardPro.Modules.Clients.Entities;
using AgencyCardPro.Modules.Email.Entities;
using AgencyCardPro.Modules.Inventory.Entities;
using AgencyCardPro.Modules.Quotes.Entities;
using AgencyCardPro.Modules.RateCards.Entities;
using AgencyCardPro.Modules.Settings.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using InventoryItem = AgencyCardPro.Modules.Inventory.Entities.InventoryItem;
using InventoryType = AgencyCardPro.Modules.Inventory.Entities.InventoryType;
using Quote = AgencyCardPro.Modules.Quotes.Entities.Quote;
using QuoteLineItem = AgencyCardPro.Modules.Quotes.Entities.QuoteLineItem;
using QuoteRateCard = AgencyCardPro.Modules.Quotes.Entities.QuoteRateCard;
using QuoteStatus = AgencyCardPro.Modules.Quotes.Entities.QuoteStatus;
using RateCard = AgencyCardPro.Modules.RateCards.Entities.RateCard;
using RateSeason = AgencyCardPro.Modules.RateCards.Entities.RateSeason;
using RoomRate = AgencyCardPro.Modules.RateCards.Entities.RoomRate;
using Client = AgencyCardPro.Modules.Clients.Entities.Client;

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
    
    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var userId = _httpContextAccessor?.HttpContext?.User?.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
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

        return await base.SaveChangesAsync(cancellationToken);
    }

    // Master Data
    public DbSet<RoomType> RoomTypes { get; set; }
    public DbSet<MealPlan> MealPlans { get; set; }
    public DbSet<Currency> Currencies { get; set; }
    public DbSet<Destination> Destinations { get; set; }
    public DbSet<Supplier> Suppliers { get; set; }
    public DbSet<RateCategory> RateCategories { get; set; }
    
    // Settings
    public DbSet<AgencySettings> AgencySettings { get; set; }
    
    // Core Entities
    public DbSet<InventoryItem> InventoryItems { get; set; }
    public DbSet<RateCard> RateCards { get; set; }
    public DbSet<RateSeason> RateSeasons { get; set; }
    public DbSet<RoomRate> RoomRates { get; set; }
    public DbSet<Quote> Quotes { get; set; }
    public DbSet<QuoteLineItem> QuoteLineItems { get; set; }
    public DbSet<QuoteRateCard> QuoteRateCards { get; set; }
    public DbSet<QuoteEmailLog> QuoteEmailLogs { get; set; }
    
    // Clients
    public DbSet<Client> Clients { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // === MASTER DATA ===
        
        // RoomType
        modelBuilder.Entity<RoomType>()
            .HasIndex(x => x.Name)
            .IsUnique();

        // MealPlan
        modelBuilder.Entity<MealPlan>()
            .HasIndex(x => x.Code)
            .IsUnique();

        // Currency
        modelBuilder.Entity<Currency>()
            .HasIndex(x => x.Code)
            .IsUnique();
            
        modelBuilder.Entity<Currency>()
            .Property(x => x.ExchangeRate)
            .HasPrecision(18, 6);
            
        modelBuilder.Entity<Currency>()
            .Property(x => x.DefaultMarkup)
            .HasPrecision(5, 2);

        // Destination
        modelBuilder.Entity<Destination>()
            .HasIndex(x => x.Name);

        // Supplier
        modelBuilder.Entity<Supplier>()
            .HasIndex(x => x.Name);

        // === INVENTORY ===
        
        modelBuilder.Entity<InventoryItem>()
            .Property(x => x.BaseCost)
            .HasPrecision(18, 2);
            
        modelBuilder.Entity<InventoryItem>()
            .HasOne(x => x.Destination)
            .WithMany(x => x.InventoryItems)
            .HasForeignKey(x => x.DestinationId)
            .OnDelete(DeleteBehavior.SetNull);
            
        modelBuilder.Entity<InventoryItem>()
            .HasOne(x => x.SupplierEntity)
            .WithMany(x => x.InventoryItems)
            .HasForeignKey(x => x.SupplierId)
            .OnDelete(DeleteBehavior.SetNull);

        // === RATE CARDS ===

        modelBuilder.Entity<RateCard>()
            .HasOne(x => x.InventoryItem)
            .WithMany(x => x.RateCards)
            .HasForeignKey(x => x.InventoryItemId)
            .OnDelete(DeleteBehavior.Cascade);
            
        modelBuilder.Entity<RateCard>()
            .HasOne(x => x.DefaultMealPlan)
            .WithMany(x => x.RateCards)
            .HasForeignKey(x => x.DefaultMealPlanId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<RateSeason>()
            .HasOne(x => x.RateCard)
            .WithMany(x => x.Seasons)
            .HasForeignKey(x => x.RateCardId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<RoomRate>()
            .HasOne(x => x.Season)
            .WithMany(x => x.Rates)
            .HasForeignKey(x => x.RateSeasonId)
            .OnDelete(DeleteBehavior.Cascade);
            
        modelBuilder.Entity<RoomRate>()
            .HasOne(x => x.RoomType)
            .WithMany(x => x.RoomRates)
            .HasForeignKey(x => x.RoomTypeId)
            .OnDelete(DeleteBehavior.Restrict);
            
        modelBuilder.Entity<RoomRate>()
            .HasOne(x => x.MealPlan)
            .WithMany(x => x.RoomRates)
            .HasForeignKey(x => x.MealPlanId)
            .OnDelete(DeleteBehavior.SetNull);
            
        modelBuilder.Entity<RoomRate>()
            .HasOne(x => x.RateCategory)
            .WithMany(x => x.RoomRates)
            .HasForeignKey(x => x.RateCategoryId)
            .OnDelete(DeleteBehavior.Restrict);
            
        modelBuilder.Entity<RoomRate>()
            .Property(x => x.WeekdayRate)
            .HasPrecision(18, 2);
            
        modelBuilder.Entity<RoomRate>()
            .Property(x => x.WeekendRate)
            .HasPrecision(18, 2);

        // === RATE CATEGORIES ===
        
        modelBuilder.Entity<RateCategory>()
            .HasIndex(x => new { x.ForType, x.Code })
            .IsUnique();

        // === QUOTES ===

        modelBuilder.Entity<Quote>()
            .HasIndex(x => x.ReferenceNumber)
            .IsUnique();

        modelBuilder.Entity<Quote>()
            .Property(x => x.MarkupPercentage)
            .HasPrecision(5, 2);

        modelBuilder.Entity<QuoteLineItem>()
            .HasOne(x => x.Quote)
            .WithMany(x => x.LineItems)
            .HasForeignKey(x => x.QuoteId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<QuoteLineItem>()
            .Property(x => x.UnitCost)
            .HasPrecision(18, 2);

        modelBuilder.Entity<QuoteLineItem>()
            .Property(x => x.Price)
            .HasPrecision(18, 2);
            
        // QuoteRateCard junction table
        modelBuilder.Entity<QuoteRateCard>()
            .HasOne(x => x.Quote)
            .WithMany(x => x.QuoteRateCards)
            .HasForeignKey(x => x.QuoteId)
            .OnDelete(DeleteBehavior.Cascade);
            
        modelBuilder.Entity<QuoteRateCard>()
            .HasOne(x => x.RateCard)
            .WithMany()
            .HasForeignKey(x => x.RateCardId)
            .OnDelete(DeleteBehavior.Cascade);

        // === EMAIL LOGS ===
        
        modelBuilder.Entity<QuoteEmailLog>()
            .HasOne(x => x.Quote)
            .WithMany()
            .HasForeignKey(x => x.QuoteId)
            .OnDelete(DeleteBehavior.Cascade);
            
        modelBuilder.Entity<QuoteEmailLog>()
            .HasOne(x => x.SentBy)
            .WithMany()
            .HasForeignKey(x => x.SentByUserId)
            .OnDelete(DeleteBehavior.SetNull);
        
        // === CLIENTS ===
        
        modelBuilder.Entity<Client>()
            .HasIndex(x => x.Email);
        
        modelBuilder.Entity<Client>()
            .HasOne(x => x.CreatedBy)
            .WithMany()
            .HasForeignKey(x => x.CreatedByUserId)
            .OnDelete(DeleteBehavior.SetNull);
        
        modelBuilder.Entity<Client>()
            .HasOne(x => x.ModifiedBy)
            .WithMany()
            .HasForeignKey(x => x.ModifiedByUserId)
            .OnDelete(DeleteBehavior.SetNull);
        
        // Quote -> Client relationship
        modelBuilder.Entity<Quote>()
            .HasOne(x => x.Client)
            .WithMany(x => x.Quotes)
            .HasForeignKey(x => x.ClientId)
            .OnDelete(DeleteBehavior.SetNull);
            
        // === SEED DATA (Master Data Only - required for app to function) ===
        SeedMasterData(modelBuilder);
    }
    
    private static void SeedMasterData(ModelBuilder modelBuilder)
    {
        // Seed common room types
        modelBuilder.Entity<RoomType>().HasData(
            new RoomType { Id = 1, Code = "SGL", Name = "Single Room", SortOrder = 1 },
            new RoomType { Id = 2, Code = "DBL", Name = "Double Room", SortOrder = 2 },
            new RoomType { Id = 3, Code = "TWN", Name = "Twin Room", SortOrder = 3 },
            new RoomType { Id = 4, Code = "TRP", Name = "Triple Room", SortOrder = 4 },
            new RoomType { Id = 5, Code = "QAD", Name = "Quad Room", SortOrder = 5 },
            new RoomType { Id = 6, Code = "STE", Name = "Suite", SortOrder = 6 },
            new RoomType { Id = 7, Code = "FAM", Name = "Family Room", SortOrder = 7 }
        );
        
        // Seed common meal plans
        modelBuilder.Entity<MealPlan>().HasData(
            new MealPlan { Id = 1, Code = "RO", Name = "Room Only", Description = "No meals included", SortOrder = 1 },
            new MealPlan { Id = 2, Code = "BB", Name = "Bed & Breakfast", Description = "Breakfast included", SortOrder = 2 },
            new MealPlan { Id = 3, Code = "HB", Name = "Half Board", Description = "Breakfast and dinner included", SortOrder = 3 },
            new MealPlan { Id = 4, Code = "FB", Name = "Full Board", Description = "All meals included", SortOrder = 4 },
            new MealPlan { Id = 5, Code = "AI", Name = "All Inclusive", Description = "All meals, snacks, and beverages included", SortOrder = 5 }
        );
        
        // Seed common currencies (rates relative to ZAR as base)
        modelBuilder.Entity<Currency>().HasData(
            new Currency { Id = 1, Code = "ZAR", Name = "South African Rand", Symbol = "R", ExchangeRate = 1m, IsBaseCurrency = true },
            new Currency { Id = 2, Code = "USD", Name = "US Dollar", Symbol = "$", ExchangeRate = 0.055m },
            new Currency { Id = 3, Code = "EUR", Name = "Euro", Symbol = "€", ExchangeRate = 0.051m },
            new Currency { Id = 4, Code = "GBP", Name = "British Pound", Symbol = "£", ExchangeRate = 0.044m },
            new Currency { Id = 5, Code = "SAR", Name = "Saudi Riyal", Symbol = "﷼", ExchangeRate = 0.21m },
            new Currency { Id = 6, Code = "AED", Name = "UAE Dirham", Symbol = "د.إ", ExchangeRate = 0.20m },
            new Currency { Id = 7, Code = "INR", Name = "Indian Rupee", Symbol = "₹", ExchangeRate = 4.6m },
            new Currency { Id = 8, Code = "PKR", Name = "Pakistani Rupee", Symbol = "₨", ExchangeRate = 15.3m },
            new Currency { Id = 9, Code = "EGP", Name = "Egyptian Pound", Symbol = "E£", ExchangeRate = 1.7m }
        );
        
        // Seed rate categories for non-hotel inventory types
        modelBuilder.Entity<RateCategory>().HasData(
            // Flight Classes
            new RateCategory { Id = 1, ForType = InventoryType.Flight, Code = "ECO", Name = "Economy Class", SortOrder = 1 },
            new RateCategory { Id = 2, ForType = InventoryType.Flight, Code = "PRM", Name = "Premium Economy", SortOrder = 2 },
            new RateCategory { Id = 3, ForType = InventoryType.Flight, Code = "BUS", Name = "Business Class", SortOrder = 3 },
            new RateCategory { Id = 4, ForType = InventoryType.Flight, Code = "FST", Name = "First Class", SortOrder = 4 },
            
            // Excursion Ticket Types
            new RateCategory { Id = 5, ForType = InventoryType.Excursion, Code = "ADT", Name = "Adult", Description = "12+ years", SortOrder = 1 },
            new RateCategory { Id = 6, ForType = InventoryType.Excursion, Code = "CHD", Name = "Child", Description = "2-11 years", SortOrder = 2 },
            new RateCategory { Id = 7, ForType = InventoryType.Excursion, Code = "INF", Name = "Infant", Description = "0-2 years", SortOrder = 3 },
            new RateCategory { Id = 8, ForType = InventoryType.Excursion, Code = "SNR", Name = "Senior", Description = "60+ years", SortOrder = 4 },
            new RateCategory { Id = 9, ForType = InventoryType.Excursion, Code = "PVT", Name = "Private Tour", Description = "Exclusive private tour", SortOrder = 5 },
            
            // Transfer Vehicle Types
            new RateCategory { Id = 10, ForType = InventoryType.Transfer, Code = "SDN", Name = "Sedan", Description = "Standard sedan car", Capacity = 3, SortOrder = 1 },
            new RateCategory { Id = 11, ForType = InventoryType.Transfer, Code = "SUV", Name = "SUV", Description = "Sport utility vehicle", Capacity = 5, SortOrder = 2 },
            new RateCategory { Id = 12, ForType = InventoryType.Transfer, Code = "VAN", Name = "Van", Description = "Passenger van", Capacity = 7, SortOrder = 3 },
            new RateCategory { Id = 13, ForType = InventoryType.Transfer, Code = "MNB", Name = "Minibus", Description = "Mini coach", Capacity = 14, SortOrder = 4 },
            new RateCategory { Id = 14, ForType = InventoryType.Transfer, Code = "BUS", Name = "Coach", Description = "Full-size coach bus", Capacity = 45, SortOrder = 5 },
            new RateCategory { Id = 15, ForType = InventoryType.Transfer, Code = "LUX", Name = "Luxury", Description = "Premium luxury vehicle", Capacity = 3, SortOrder = 6 },
            
            // Visa Processing Types
            new RateCategory { Id = 16, ForType = InventoryType.Visa, Code = "STD", Name = "Standard", Description = "Normal processing (5-7 days)", SortOrder = 1 },
            new RateCategory { Id = 17, ForType = InventoryType.Visa, Code = "EXP", Name = "Express", Description = "Fast processing (2-3 days)", SortOrder = 2 },
            new RateCategory { Id = 18, ForType = InventoryType.Visa, Code = "URG", Name = "Urgent", Description = "Rush processing (24-48 hours)", SortOrder = 3 },
            new RateCategory { Id = 19, ForType = InventoryType.Visa, Code = "VIP", Name = "VIP Service", Description = "Premium concierge service", SortOrder = 4 }
        );
        
        // Seed default agency settings (singleton)
        modelBuilder.Entity<AgencySettings>().HasData(
            new AgencySettings 
            { 
                Id = 1, 
                AgencyName = "Travel Agency",
                PrimaryColor = "#10B981",
                SecondaryColor = "#064E3B",
                PdfFooterText = "Terms & Conditions Apply. Rates are subject to availability.",
                CreatedAt = new DateTime(2025, 11, 28, 0, 0, 0, DateTimeKind.Utc),
                UpdatedAt = new DateTime(2025, 11, 28, 0, 0, 0, DateTimeKind.Utc)
            }
        );
    }
}
