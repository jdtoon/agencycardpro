using AgencyCardPro.Modules.Audit.Entities;

namespace AgencyCardPro.Modules.Audit.Services;

/// <summary>
/// DTOs for the Audit module.
/// </summary>
public class AuditFilterDto
{
    public string? EntityType { get; set; }
    public string? EntityId { get; set; }
    public string? UserId { get; set; }
    public AuditAction? Action { get; set; }
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
    public string? Search { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 50;
}

public class LoginAuditFilterDto
{
    public string? UserId { get; set; }
    public LoginAction? Action { get; set; }
    public bool? Success { get; set; }
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
    public string? Search { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 50;
}

public class AuditLogDto
{
    public long Id { get; set; }
    public string EntityType { get; set; } = string.Empty;
    public string EntityId { get; set; } = string.Empty;
    public AuditAction Action { get; set; }
    public string ActionDisplay => Action.ToString();
    public string? OldValues { get; set; }
    public string? NewValues { get; set; }
    public string? ChangedProperties { get; set; }
    public string? UserId { get; set; }
    public string? UserName { get; set; }
    public string? IpAddress { get; set; }
    public string? RequestPath { get; set; }
    public DateTime Timestamp { get; set; }
    public string TimestampDisplay => Timestamp.ToString("yyyy-MM-dd HH:mm:ss");
    
    public string ActionBadgeClass => Action switch
    {
        AuditAction.Create => "badge-success",
        AuditAction.Update => "badge-primary",
        AuditAction.Delete => "badge-danger",
        _ => "badge-secondary"
    };
    
    public string ActionIcon => Action switch
    {
        AuditAction.Create => "➕",
        AuditAction.Update => "✏️",
        AuditAction.Delete => "🗑️",
        _ => "📝"
    };
}

public class LoginAuditDto
{
    public long Id { get; set; }
    public string? UserId { get; set; }
    public string? UserName { get; set; }
    public LoginAction Action { get; set; }
    public string ActionDisplay => Action switch
    {
        LoginAction.Login => "Login",
        LoginAction.Logout => "Logout",
        LoginAction.FailedLogin => "Failed Login",
        LoginAction.PasswordChanged => "Password Changed",
        LoginAction.PasswordReset => "Password Reset",
        LoginAction.AccountLocked => "Account Locked",
        LoginAction.TwoFactorSuccess => "2FA Success",
        LoginAction.TwoFactorFailed => "2FA Failed",
        _ => Action.ToString()
    };
    public bool Success { get; set; }
    public string? FailReason { get; set; }
    public string? IpAddress { get; set; }
    public bool TwoFactorUsed { get; set; }
    public DateTime Timestamp { get; set; }
    public string TimestampDisplay => Timestamp.ToString("yyyy-MM-dd HH:mm:ss");
    
    public string StatusBadgeClass => Success ? "badge-success" : "badge-danger";
    public string StatusIcon => Success ? "✓" : "✗";
    
    public string ActionBadgeClass => Action switch
    {
        LoginAction.Login => "badge-success",
        LoginAction.Logout => "badge-secondary",
        LoginAction.FailedLogin => "badge-danger",
        LoginAction.PasswordChanged => "badge-warning",
        LoginAction.AccountLocked => "badge-danger",
        _ => "badge-secondary"
    };
    
    public string ActionIcon => Action switch
    {
        LoginAction.Login => "🔓",
        LoginAction.Logout => "🚪",
        LoginAction.FailedLogin => "❌",
        LoginAction.PasswordChanged => "🔑",
        LoginAction.AccountLocked => "🔒",
        _ => "📋"
    };
}

public class AuditStatsDto
{
    public int TotalAuditLogs { get; set; }
    public int TotalLoginAudits { get; set; }
    public int TodayChanges { get; set; }
    public int TodayLogins { get; set; }
    public int FailedLoginsToday { get; set; }
    public List<string> EntityTypes { get; set; } = new();
    public List<UserActivityDto> TopUsers { get; set; } = new();
}

public class UserActivityDto
{
    public string? UserId { get; set; }
    public string? UserName { get; set; }
    public int ActionCount { get; set; }
}
