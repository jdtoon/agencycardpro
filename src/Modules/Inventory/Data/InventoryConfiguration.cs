using AgencyCardPro.Modules.Inventory.Entities;
using Microsoft.EntityFrameworkCore;

namespace AgencyCardPro.Modules.Inventory.Data;

/// <summary>
/// EF Core configuration for Inventory entities.
/// </summary>
public static class InventoryConfiguration
{
    public static void Configure(ModelBuilder modelBuilder)
    {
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
    }
}
