namespace AgencyCardPro.Modules.Audit.Entities;

/// <summary>
/// Represents a login/logout audit entry.
/// </summary>
public class LoginAudit
{
    public long Id { get; set; }
    
    /// <summary>
    /// The user ID (if available).
    /// </summary>
    public string? UserId { get; set; }
    
    /// <summary>
    /// The username/email used for the attempt.
    /// </summary>
    public string? UserName { get; set; }
    
    /// <summary>
    /// The type of authentication event.
    /// </summary>
    public LoginAction Action { get; set; }
    
    /// <summary>
    /// Whether the action was successful.
    /// </summary>
    public bool Success { get; set; }
    
    /// <summary>
    /// Reason for failure (if applicable).
    /// </summary>
    public string? FailReason { get; set; }
    
    /// <summary>
    /// The IP address of the request.
    /// </summary>
    public string? IpAddress { get; set; }
    
    /// <summary>
    /// The user agent string from the request.
    /// </summary>
    public string? UserAgent { get; set; }
    
    /// <summary>
    /// Whether two-factor authentication was used.
    /// </summary>
    public bool TwoFactorUsed { get; set; }
    
    /// <summary>
    /// When the event occurred.
    /// </summary>
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
}

/// <summary>
/// The type of login action.
/// </summary>
public enum LoginAction
{
    Login = 1,
    Logout = 2,
    FailedLogin = 3,
    PasswordChanged = 4,
    PasswordReset = 5,
    AccountLocked = 6,
    TwoFactorSuccess = 7,
    TwoFactorFailed = 8
}
