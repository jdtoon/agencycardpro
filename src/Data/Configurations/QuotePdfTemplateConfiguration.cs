using AgencyCardPro.Modules.QuoteTemplates.Entities;
using Microsoft.EntityFrameworkCore;

namespace AgencyCardPro.Data.Configurations;

/// <summary>
/// Entity configuration for Quote PDF Templates.
/// </summary>
public static class QuotePdfTemplateConfiguration
{
    public static void Configure(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<QuotePdfTemplate>(entity =>
        {
            entity.HasKey(e => e.Id);
            
            entity.Property(e => e.Name)
                .IsRequired()
                .HasMaxLength(100);
            
            entity.Property(e => e.Description)
                .HasMaxLength(500);
            
            entity.Property(e => e.TemplateDefinition)
                .HasDefaultValue("{}");
            
            entity.HasIndex(e => e.IsActive);
            entity.HasIndex(e => e.IsSystem);
            entity.HasIndex(e => e.SortOrder);
            
            // Audit relations
            entity.HasOne(e => e.CreatedBy)
                .WithMany()
                .HasForeignKey(e => e.CreatedByUserId)
                .OnDelete(DeleteBehavior.SetNull);
            
            entity.HasOne(e => e.ModifiedBy)
                .WithMany()
                .HasForeignKey(e => e.ModifiedByUserId)
                .OnDelete(DeleteBehavior.SetNull);
        });
    }
}
