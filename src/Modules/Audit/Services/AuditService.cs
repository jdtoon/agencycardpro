using System.Collections.Concurrent;
using AgencyCardPro.Modules.Audit.Entities;

namespace AgencyCardPro.Modules.Audit.Services;

/// <summary>
/// Audit service implementation using fire-and-forget pattern.
/// Queues audit entries for background processing to avoid blocking request threads.
/// </summary>
public class AuditService : IAuditService
{
    private readonly ConcurrentQueue<AuditLog> _auditLogQueue = new();
    private readonly ConcurrentQueue<LoginAudit> _loginAuditQueue = new();
    
    /// <summary>
    /// Gets the queue of pending audit log entries.
    /// </summary>
    public ConcurrentQueue<AuditLog> AuditLogQueue => _auditLogQueue;
    
    /// <summary>
    /// Gets the queue of pending login audit entries.
    /// </summary>
    public ConcurrentQueue<LoginAudit> LoginAuditQueue => _loginAuditQueue;
    
    public void LogChange(AuditLog entry)
    {
        _auditLogQueue.Enqueue(entry);
    }
    
    public void LogLogin(LoginAudit entry)
    {
        _loginAuditQueue.Enqueue(entry);
    }
    
    public void LogLoginSuccess(string userId, string userName, string? ipAddress, string? userAgent, bool twoFactorUsed = false)
    {
        LogLogin(new LoginAudit
        {
            UserId = userId,
            UserName = userName,
            Action = LoginAction.Login,
            Success = true,
            IpAddress = ipAddress,
            UserAgent = userAgent,
            TwoFactorUsed = twoFactorUsed,
            Timestamp = DateTime.UtcNow
        });
    }
    
    public void LogLoginFailed(string userName, string? ipAddress, string? userAgent, string? failReason)
    {
        LogLogin(new LoginAudit
        {
            UserName = userName,
            Action = LoginAction.FailedLogin,
            Success = false,
            FailReason = failReason,
            IpAddress = ipAddress,
            UserAgent = userAgent,
            Timestamp = DateTime.UtcNow
        });
    }
    
    public void LogLogout(string userId, string userName, string? ipAddress, string? userAgent)
    {
        LogLogin(new LoginAudit
        {
            UserId = userId,
            UserName = userName,
            Action = LoginAction.Logout,
            Success = true,
            IpAddress = ipAddress,
            UserAgent = userAgent,
            Timestamp = DateTime.UtcNow
        });
    }
    
    public void LogPasswordChanged(string userId, string userName, string? ipAddress, string? userAgent)
    {
        LogLogin(new LoginAudit
        {
            UserId = userId,
            UserName = userName,
            Action = LoginAction.PasswordChanged,
            Success = true,
            IpAddress = ipAddress,
            UserAgent = userAgent,
            Timestamp = DateTime.UtcNow
        });
    }
}
