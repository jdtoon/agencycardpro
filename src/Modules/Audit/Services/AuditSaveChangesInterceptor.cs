using System.Text.Json;
using AgencyCardPro.Data;
using AgencyCardPro.Modules.Audit.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace AgencyCardPro.Modules.Audit.Services;

/// <summary>
/// EF Core interceptor that captures changes to auditable entities
/// and queues them for audit logging.
/// 
/// Uses a whitelist approach - only specific entity types are audited
/// to avoid noise from internal/system entities.
/// </summary>
public class AuditSaveChangesInterceptor : SaveChangesInterceptor
{
    private readonly IServiceProvider _serviceProvider;
    
    // Entity types to AUDIT (whitelist approach for important business entities)
    private static readonly HashSet<string> AuditedEntityTypes = new(StringComparer.OrdinalIgnoreCase)
    {
        "RateCard",
        "Quote",
        "InventoryItem",
        "Destination",
        "Currency",
        "RoomType",
        "AgencySettings",
        "ApplicationUser"
    };
    
    // Properties to exclude from audit logging (noisy/internal)
    private static readonly HashSet<string> ExcludedProperties = new(StringComparer.OrdinalIgnoreCase)
    {
        "CreatedAt",
        "UpdatedAt",
        "CreatedByUserId",
        "ModifiedByUserId",
        "RowVersion",
        "ConcurrencyStamp",
        "SecurityStamp",
        "PasswordHash",
        "NormalizedEmail",
        "NormalizedUserName"
    };

    public AuditSaveChangesInterceptor(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        if (eventData.Context is null)
            return base.SavingChangesAsync(eventData, result, cancellationToken);
            
        var auditService = _serviceProvider.GetService<IAuditService>();
        if (auditService is null)
            return base.SavingChangesAsync(eventData, result, cancellationToken);
            
        var httpContextAccessor = _serviceProvider.GetService<IHttpContextAccessor>();
        var httpContext = httpContextAccessor?.HttpContext;
        
        // Get user info from HTTP context
        var userId = httpContext?.User?.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        var userName = httpContext?.User?.FindFirst("FullName")?.Value 
                    ?? httpContext?.User?.Identity?.Name;
        var ipAddress = GetClientIpAddress(httpContext);
        var userAgent = httpContext?.Request?.Headers["User-Agent"].ToString();
        var requestPath = httpContext?.Request?.Path.ToString();
        
        var entries = eventData.Context.ChangeTracker
            .Entries()
            .Where(e => e.State == EntityState.Added 
                     || e.State == EntityState.Modified 
                     || e.State == EntityState.Deleted)
            .Where(e => AuditedEntityTypes.Contains(e.Entity.GetType().Name))
            .ToList();
            
        foreach (var entry in entries)
        {
            var entityType = entry.Entity.GetType().Name;
                
            var auditLog = new AuditLog
            {
                EntityType = entityType,
                EntityId = GetPrimaryKeyValue(entry),
                Action = entry.State switch
                {
                    EntityState.Added => AuditAction.Create,
                    EntityState.Modified => AuditAction.Update,
                    EntityState.Deleted => AuditAction.Delete,
                    _ => AuditAction.Update
                },
                UserId = userId,
                UserName = userName,
                IpAddress = ipAddress,
                UserAgent = TruncateString(userAgent, 500),
                RequestPath = TruncateString(requestPath, 500),
                Timestamp = DateTime.UtcNow
            };
            
            // Capture values based on action type
            switch (entry.State)
            {
                case EntityState.Added:
                    auditLog.NewValues = SerializeProperties(entry.CurrentValues);
                    break;
                    
                case EntityState.Deleted:
                    auditLog.OldValues = SerializeProperties(entry.OriginalValues);
                    break;
                    
                case EntityState.Modified:
                    var changedProperties = entry.Properties
                        .Where(p => p.IsModified && !IsExcludedProperty(p.Metadata.Name))
                        .ToList();
                        
                    if (changedProperties.Count == 0)
                        continue; // Skip if only excluded fields changed
                        
                    auditLog.ChangedProperties = string.Join(",", changedProperties.Select(p => p.Metadata.Name));
                    auditLog.OldValues = SerializeChangedProperties(entry.OriginalValues, changedProperties);
                    auditLog.NewValues = SerializeChangedProperties(entry.CurrentValues, changedProperties);
                    break;
            }
            
            auditService.LogChange(auditLog);
        }
        
        return base.SavingChangesAsync(eventData, result, cancellationToken);
    }

    private static string GetPrimaryKeyValue(Microsoft.EntityFrameworkCore.ChangeTracking.EntityEntry entry)
    {
        var keyProperties = entry.Metadata.FindPrimaryKey()?.Properties;
        if (keyProperties == null || keyProperties.Count == 0)
            return "unknown";
            
        var values = keyProperties.Select(p => entry.Property(p.Name).CurrentValue?.ToString() ?? "null");
        return string.Join(",", values);
    }

    private static string? SerializeProperties(Microsoft.EntityFrameworkCore.ChangeTracking.PropertyValues values)
    {
        try
        {
            var dict = new Dictionary<string, object?>();
            foreach (var property in values.Properties)
            {
                // Skip shadow properties, excluded properties
                if (property.IsShadowProperty())
                    continue;
                    
                if (ExcludedProperties.Contains(property.Name))
                    continue;
                    
                var value = values[property];
                
                // Skip null values for cleaner output
                if (value == null)
                    continue;
                    
                // Truncate large strings
                if (value is string strValue && strValue.Length > 1000)
                    value = strValue[..1000] + "...";
                    
                dict[property.Name] = value;
            }
            
            return dict.Count > 0 
                ? JsonSerializer.Serialize(dict, new JsonSerializerOptions { WriteIndented = false })
                : null;
        }
        catch
        {
            return null;
        }
    }

    private static string? SerializeChangedProperties(
        Microsoft.EntityFrameworkCore.ChangeTracking.PropertyValues values,
        IEnumerable<Microsoft.EntityFrameworkCore.ChangeTracking.PropertyEntry> changedProperties)
    {
        try
        {
            var dict = new Dictionary<string, object?>();
            foreach (var prop in changedProperties)
            {
                // Skip excluded properties
                if (ExcludedProperties.Contains(prop.Metadata.Name))
                    continue;
                    
                var value = values[prop.Metadata];
                
                // Truncate large strings
                if (value is string strValue && strValue.Length > 1000)
                    value = strValue[..1000] + "...";
                    
                dict[prop.Metadata.Name] = value;
            }
            
            return dict.Count > 0 
                ? JsonSerializer.Serialize(dict, new JsonSerializerOptions { WriteIndented = false })
                : null;
        }
        catch
        {
            return null;
        }
    }

    private static bool IsExcludedProperty(string propertyName)
    {
        return ExcludedProperties.Contains(propertyName);
    }

    private static string? GetClientIpAddress(HttpContext? httpContext)
    {
        if (httpContext == null)
            return null;
            
        // Check forwarded headers first (for proxies/load balancers)
        var forwardedFor = httpContext.Request.Headers["X-Forwarded-For"].FirstOrDefault();
        if (!string.IsNullOrEmpty(forwardedFor))
        {
            // Take the first IP in the chain
            return forwardedFor.Split(',')[0].Trim();
        }
        
        return httpContext.Connection.RemoteIpAddress?.ToString();
    }

    private static string? TruncateString(string? value, int maxLength)
    {
        if (string.IsNullOrEmpty(value))
            return value;
            
        return value.Length <= maxLength ? value : value[..maxLength];
    }
}
