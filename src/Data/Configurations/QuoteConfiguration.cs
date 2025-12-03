using AgencyCardPro.Modules.Quotes.Entities;
using Microsoft.EntityFrameworkCore;

namespace AgencyCardPro.Data.Configurations;

/// <summary>
/// EF Core configuration for Quote, QuoteLineItem, and QuoteRateCard entities.
/// </summary>
public static class QuoteConfiguration
{
    public static void Configure(ModelBuilder modelBuilder)
    {
        // Quote
        modelBuilder.Entity<Quote>()
            .HasIndex(x => x.ReferenceNumber)
            .IsUnique();

        modelBuilder.Entity<Quote>()
            .Property(x => x.MarkupPercentage)
            .HasPrecision(5, 2);

        // Quote -> Client (optional)
        modelBuilder.Entity<Quote>()
            .HasOne(x => x.Client)
            .WithMany(x => x.Quotes)
            .HasForeignKey(x => x.ClientId)
            .OnDelete(DeleteBehavior.SetNull);

        // QuoteLineItem -> Quote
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
    }
}
