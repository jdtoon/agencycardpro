using AgencyCardPro.Modules.Audit.Entities;
using Microsoft.EntityFrameworkCore;

namespace AgencyCardPro.Modules.Audit.Data;

/// <summary>
/// Separate database context for audit logging.
/// Uses audit.db for isolation from the main application database.
/// </summary>
public class AuditDbContext : DbContext
{
    public AuditDbContext(DbContextOptions<AuditDbContext> options) : base(options)
    {
    }
    
    public DbSet<AuditLog> AuditLogs { get; set; }
    public DbSet<LoginAudit> LoginAudits { get; set; }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        // AuditLog configuration
        modelBuilder.Entity<AuditLog>(entity =>
        {
            entity.ToTable("AuditLogs");
            
            entity.HasKey(e => e.Id);
            
            entity.Property(e => e.EntityType)
                .IsRequired()
                .HasMaxLength(100);
                
            entity.Property(e => e.EntityId)
                .IsRequired()
                .HasMaxLength(100);
                
            entity.Property(e => e.UserId)
                .HasMaxLength(450);
                
            entity.Property(e => e.UserName)
                .HasMaxLength(256);
                
            entity.Property(e => e.IpAddress)
                .HasMaxLength(50);
                
            entity.Property(e => e.UserAgent)
                .HasMaxLength(500);
                
            entity.Property(e => e.RequestPath)
                .HasMaxLength(500);
                
            entity.Property(e => e.ChangedProperties)
                .HasMaxLength(2000);
            
            // Indexes for common queries
            entity.HasIndex(e => e.Timestamp);
            entity.HasIndex(e => e.EntityType);
            entity.HasIndex(e => e.UserId);
            entity.HasIndex(e => new { e.EntityType, e.EntityId });
        });
        
        // LoginAudit configuration
        modelBuilder.Entity<LoginAudit>(entity =>
        {
            entity.ToTable("LoginAudits");
            
            entity.HasKey(e => e.Id);
            
            entity.Property(e => e.UserId)
                .HasMaxLength(450);
                
            entity.Property(e => e.UserName)
                .HasMaxLength(256);
                
            entity.Property(e => e.IpAddress)
                .HasMaxLength(50);
                
            entity.Property(e => e.UserAgent)
                .HasMaxLength(500);
                
            entity.Property(e => e.FailReason)
                .HasMaxLength(500);
            
            // Indexes for common queries
            entity.HasIndex(e => e.Timestamp);
            entity.HasIndex(e => e.UserId);
            entity.HasIndex(e => e.Action);
            entity.HasIndex(e => e.Success);
        });
    }
}
