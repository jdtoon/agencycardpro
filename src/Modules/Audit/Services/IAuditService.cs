using AgencyCardPro.Modules.Audit.Entities;

namespace AgencyCardPro.Modules.Audit.Services;

/// <summary>
/// Service interface for audit logging operations.
/// </summary>
public interface IAuditService
{
    /// <summary>
    /// Queues an audit log entry for writing (fire-and-forget).
    /// </summary>
    void LogChange(AuditLog entry);
    
    /// <summary>
    /// Queues a login audit entry for writing (fire-and-forget).
    /// </summary>
    void LogLogin(LoginAudit entry);
    
    /// <summary>
    /// Logs a successful login event.
    /// </summary>
    void LogLoginSuccess(string userId, string userName, string? ipAddress, string? userAgent, bool twoFactorUsed = false);
    
    /// <summary>
    /// Logs a failed login attempt.
    /// </summary>
    void LogLoginFailed(string userName, string? ipAddress, string? userAgent, string? failReason);
    
    /// <summary>
    /// Logs a logout event.
    /// </summary>
    void LogLogout(string userId, string userName, string? ipAddress, string? userAgent);
    
    /// <summary>
    /// Logs a password change event.
    /// </summary>
    void LogPasswordChanged(string userId, string userName, string? ipAddress, string? userAgent);
}
