using AgencyCardPro.Modules.Inventory.Entities;
using AgencyCardPro.Modules.Settings.Entities;
using Microsoft.EntityFrameworkCore;

namespace AgencyCardPro.Modules.Settings.Data;

/// <summary>
/// EF Core configuration for master data entities (RoomType, MealPlan, Currency, etc.)
/// </summary>
public static class MasterDataConfiguration
{
    public static void Configure(ModelBuilder modelBuilder)
    {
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

        // RateCategory
        modelBuilder.Entity<RateCategory>()
            .HasIndex(x => new { x.ForType, x.Code })
            .IsUnique();
    }
}
