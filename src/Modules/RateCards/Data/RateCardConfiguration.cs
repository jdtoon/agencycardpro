using AgencyCardPro.Modules.RateCards.Entities;
using Microsoft.EntityFrameworkCore;

namespace AgencyCardPro.Modules.RateCards.Data;

/// <summary>
/// EF Core configuration for RateCard, RateSeason, and RoomRate entities.
/// </summary>
public static class RateCardConfiguration
{
    public static void Configure(ModelBuilder modelBuilder)
    {
        // RateCard -> InventoryItem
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

        // RateSeason -> RateCard
        modelBuilder.Entity<RateSeason>()
            .HasOne(x => x.RateCard)
            .WithMany(x => x.Seasons)
            .HasForeignKey(x => x.RateCardId)
            .OnDelete(DeleteBehavior.Cascade);

        // RoomRate -> RateSeason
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

        // Precision for rate columns
        modelBuilder.Entity<RoomRate>()
            .Property(x => x.WeekdayRate)
            .HasPrecision(18, 2);

        modelBuilder.Entity<RoomRate>()
            .Property(x => x.WeekendRate)
            .HasPrecision(18, 2);
    }
}
