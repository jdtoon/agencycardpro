using AgencyCardPro.Modules.Clients.Entities;
using Microsoft.EntityFrameworkCore;

namespace AgencyCardPro.Modules.Clients.Data;

/// <summary>
/// EF Core configuration for Client entity.
/// </summary>
public static class ClientConfiguration
{
    public static void Configure(ModelBuilder modelBuilder)
    {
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
        
        // ClientContact configuration (Phase 2C)
        modelBuilder.Entity<ClientContact>()
            .HasOne(c => c.Client)
            .WithMany(c => c.Contacts)
            .HasForeignKey(c => c.ClientId)
            .OnDelete(DeleteBehavior.Cascade);
        
        modelBuilder.Entity<ClientContact>()
            .HasIndex(c => c.ClientId);
        
        modelBuilder.Entity<ClientContact>()
            .HasIndex(c => c.Email);
        
        // PricingTier configuration (Phase 2D)
        modelBuilder.Entity<PricingTier>()
            .HasIndex(x => x.Name);
        
        modelBuilder.Entity<PricingTier>()
            .Property(x => x.DefaultMarkupPercentage)
            .HasPrecision(5, 2);
        
        modelBuilder.Entity<PricingTier>()
            .HasOne(x => x.CreatedBy)
            .WithMany()
            .HasForeignKey(x => x.CreatedByUserId)
            .OnDelete(DeleteBehavior.SetNull);
        
        modelBuilder.Entity<PricingTier>()
            .HasOne(x => x.ModifiedBy)
            .WithMany()
            .HasForeignKey(x => x.ModifiedByUserId)
            .OnDelete(DeleteBehavior.SetNull);
        
        // Client -> PricingTier relationship
        modelBuilder.Entity<Client>()
            .HasOne(x => x.PricingTier)
            .WithMany(x => x.Clients)
            .HasForeignKey(x => x.PricingTierId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
