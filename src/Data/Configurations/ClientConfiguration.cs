using AgencyCardPro.Modules.Clients.Entities;
using Microsoft.EntityFrameworkCore;

namespace AgencyCardPro.Data.Configurations;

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
    }
}
