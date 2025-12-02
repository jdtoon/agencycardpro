namespace AgencyCardPro.Modules.Audit.Entities;

/// <summary>
/// Represents a single audit log entry tracking data changes.
/// </summary>
public class AuditLog
{
    public long Id { get; set; }
    
    /// <summary>
    /// The type/name of the entity being audited (e.g., "RateCard", "Quote").
    /// </summary>
    public string EntityType { get; set; } = string.Empty;
    
    /// <summary>
    /// The primary key of the entity being audited.
    /// </summary>
    public string EntityId { get; set; } = string.Empty;
    
    /// <summary>
    /// The action performed: Create, Update, Delete.
    /// </summary>
    public AuditAction Action { get; set; }
    
    /// <summary>
    /// JSON serialization of the old values (for Update/Delete).
    /// </summary>
    public string? OldValues { get; set; }
    
    /// <summary>
    /// JSON serialization of the new values (for Create/Update).
    /// </summary>
    public string? NewValues { get; set; }
    
    /// <summary>
    /// Comma-separated list of property names that changed (for Update).
    /// </summary>
    public string? ChangedProperties { get; set; }
    
    /// <summary>
    /// The user ID who performed the action.
    /// </summary>
    public string? UserId { get; set; }
    
    /// <summary>
    /// The display name of the user who performed the action.
    /// </summary>
    public string? UserName { get; set; }
    
    /// <summary>
    /// The IP address of the request.
    /// </summary>
    public string? IpAddress { get; set; }
    
    /// <summary>
    /// The user agent string from the request.
    /// </summary>
    public string? UserAgent { get; set; }
    
    /// <summary>
    /// The request path that triggered the change.
    /// </summary>
    public string? RequestPath { get; set; }
    
    /// <summary>
    /// When the action occurred.
    /// </summary>
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
}

/// <summary>
/// The type of audit action performed.
/// </summary>
public enum AuditAction
{
    Create = 1,
    Update = 2,
    Delete = 3
}
