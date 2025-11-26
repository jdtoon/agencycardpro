using AgencyCardPro.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace AgencyCardPro.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    // Master Data
    public DbSet<RoomType> RoomTypes { get; set; }
    public DbSet<MealPlan> MealPlans { get; set; }
    public DbSet<Currency> Currencies { get; set; }
    public DbSet<Destination> Destinations { get; set; }
    public DbSet<Supplier> Suppliers { get; set; }
    
    // Core Entities
    public DbSet<InventoryItem> InventoryItems { get; set; }
    public DbSet<RateCard> RateCards { get; set; }
    public DbSet<RateSeason> RateSeasons { get; set; }
    public DbSet<RoomRate> RoomRates { get; set; }
    public DbSet<Quote> Quotes { get; set; }
    public DbSet<QuoteLineItem> QuoteLineItems { get; set; }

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
            .Property(x => x.WeekdayRate)
            .HasPrecision(18, 2);
            
        modelBuilder.Entity<RoomRate>()
            .Property(x => x.WeekendRate)
            .HasPrecision(18, 2);

        // === QUOTES ===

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
    }
}
