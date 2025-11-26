using AgencyCardPro.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace AgencyCardPro.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<InventoryItem> InventoryItems { get; set; }
    public DbSet<RateCard> RateCards { get; set; }
    public DbSet<RateSeason> RateSeasons { get; set; }
    public DbSet<RoomRate> RoomRates { get; set; }
    public DbSet<Quote> Quotes { get; set; }
    public DbSet<QuoteLineItem> QuoteLineItems { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // InventoryItem
        modelBuilder.Entity<InventoryItem>()
            .Property(x => x.BaseCost)
            .HasPrecision(18, 2);

        // RateCard
        modelBuilder.Entity<RateCard>()
            .HasOne(x => x.InventoryItem)
            .WithMany(x => x.RateCards)
            .HasForeignKey(x => x.InventoryItemId)
            .OnDelete(DeleteBehavior.Cascade);

        // RateSeason
        modelBuilder.Entity<RateSeason>()
            .HasOne(x => x.RateCard)
            .WithMany(x => x.Seasons)
            .HasForeignKey(x => x.RateCardId)
            .OnDelete(DeleteBehavior.Cascade);

        // RoomRate
        modelBuilder.Entity<RoomRate>()
            .HasOne(x => x.Season)
            .WithMany(x => x.Rates)
            .HasForeignKey(x => x.RateSeasonId)
            .OnDelete(DeleteBehavior.Cascade);
            
        modelBuilder.Entity<RoomRate>()
            .Property(x => x.Price)
            .HasPrecision(18, 2);

        // Quote
        modelBuilder.Entity<Quote>()
            .Property(x => x.MarkupPercentage)
            .HasPrecision(5, 2);

        // QuoteLineItem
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
    }
}
