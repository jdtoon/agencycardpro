using AgencyCardPro.Modules.Auth.Entities;
using AgencyCardPro.Modules.Audit.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using System.Security.Claims;

namespace AgencyCardPro.Modules.Auth.Services;

/// <summary>
/// Service for authentication operations.
/// </summary>
public interface IAuthService
{
    /// <summary>
    /// Attempts to sign in a user with email and password.
    /// </summary>
    Task<AuthResult> SignInAsync(string email, string password, bool rememberMe);
    
    /// <summary>
    /// Signs out the current user.
    /// </summary>
    Task SignOutAsync();
    
    /// <summary>
    /// Changes the password for the current user.
    /// </summary>
    Task<AuthResult> ChangePasswordAsync(string currentPassword, string newPassword);
    
    /// <summary>
    /// Creates a new user with the specified details.
    /// </summary>
    Task<AuthResult> CreateUserAsync(string email, string fullName, string password, bool isAdmin, UserPermissions permissions);
    
    /// <summary>
    /// Resets a user's password to a new value (admin operation).
    /// </summary>
    Task<AuthResult> ResetPasswordAsync(string userId, string newPassword);
    
    /// <summary>
    /// Gets custom claims for a user (used during sign-in).
    /// </summary>
    IEnumerable<Claim> GetUserClaims(ApplicationUser user);
}

/// <summary>
/// Result of an authentication operation.
/// </summary>
public class AuthResult
{
    public bool Succeeded { get; set; }
    public string? ErrorMessage { get; set; }
    public ApplicationUser? User { get; set; }
    
    public static AuthResult Success(ApplicationUser? user = null) => new() { Succeeded = true, User = user };
    public static AuthResult Failure(string message) => new() { Succeeded = false, ErrorMessage = message };
}

/// <summary>
/// User permission flags for creating/updating users.
/// </summary>
public class UserPermissions
{
    public bool CanManageInventory { get; set; }
    public bool CanManageAllRateCards { get; set; }
    public bool CanDeleteRateCards { get; set; }
    public bool CanManageAllQuotes { get; set; }
    public bool CanDeleteQuotes { get; set; }
    public bool CanAccessSettings { get; set; }
    public bool CanManageMasterData { get; set; }
    public bool CanManageUsers { get; set; }
    public bool CanSendEmail { get; set; } = true;
    public bool CanViewEmailHistory { get; set; } = true;
    public bool CanViewClients { get; set; } = true;
    public bool CanManageClients { get; set; } = true;
    public bool CanManageTemplates { get; set; } = true;
}

public class AuthService : IAuthService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly ILogger<AuthService> _logger;
    private readonly IAuditService? _auditService;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public AuthService(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        ILogger<AuthService> logger,
        IHttpContextAccessor httpContextAccessor,
        IAuditService? auditService = null)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _logger = logger;
        _httpContextAccessor = httpContextAccessor;
        _auditService = auditService;
    }
    
    private string? GetClientIpAddress()
    {
        var httpContext = _httpContextAccessor.HttpContext;
        if (httpContext == null) return null;
        
        var forwardedFor = httpContext.Request.Headers["X-Forwarded-For"].FirstOrDefault();
        if (!string.IsNullOrEmpty(forwardedFor))
            return forwardedFor.Split(',')[0].Trim();
            
        return httpContext.Connection.RemoteIpAddress?.ToString();
    }
    
    private string? GetUserAgent()
    {
        return _httpContextAccessor.HttpContext?.Request.Headers["User-Agent"].ToString();
    }

    public async Task<AuthResult> SignInAsync(string email, string password, bool rememberMe)
    {
        var user = await _userManager.FindByEmailAsync(email);
        var ipAddress = GetClientIpAddress();
        var userAgent = GetUserAgent();
        
        if (user == null)
        {
            _logger.LogWarning("Login attempt for non-existent user: {Email}", email);
            _auditService?.LogLoginFailed(email, ipAddress, userAgent, "User not found");
            return AuthResult.Failure("Invalid email or password");
        }

        if (!user.IsActive)
        {
            _logger.LogWarning("Login attempt for inactive user: {Email}", email);
            _auditService?.LogLoginFailed(email, ipAddress, userAgent, "Account inactive");
            return AuthResult.Failure("Invalid email or password"); // Generic message for security
        }

        var result = await _signInManager.CheckPasswordSignInAsync(user, password, lockoutOnFailure: true);
        
        if (result.IsLockedOut)
        {
            _logger.LogWarning("User locked out: {Email}", email);
            _auditService?.LogLoginFailed(email, ipAddress, userAgent, "Account locked out");
            return AuthResult.Failure("Account is temporarily locked. Please try again later.");
        }

        if (!result.Succeeded)
        {
            _logger.LogWarning("Failed login attempt for user: {Email}", email);
            _auditService?.LogLoginFailed(email, ipAddress, userAgent, "Invalid password");
            return AuthResult.Failure("Invalid email or password");
        }

        // Update last login time
        user.LastLoginAt = DateTime.UtcNow;
        await _userManager.UpdateAsync(user);

        // Sign in with custom claims
        await _signInManager.SignOutAsync();
        var claims = GetUserClaims(user);
        await _signInManager.SignInWithClaimsAsync(user, rememberMe, claims);

        _logger.LogInformation("User logged in: {Email}", email);
        _auditService?.LogLoginSuccess(user.Id, user.Email ?? email, ipAddress, userAgent);
        return AuthResult.Success(user);
    }

    public async Task SignOutAsync()
    {
        var user = await _userManager.GetUserAsync(_signInManager.Context.User);
        await _signInManager.SignOutAsync();
        
        if (user != null)
        {
            _auditService?.LogLogout(user.Id, user.Email ?? "Unknown", GetClientIpAddress(), GetUserAgent());
        }
        
        _logger.LogInformation("User logged out");
    }

    public async Task<AuthResult> ChangePasswordAsync(string currentPassword, string newPassword)
    {
        var user = await _userManager.GetUserAsync(_signInManager.Context.User);
        if (user == null)
        {
            return AuthResult.Failure("User not found");
        }

        var result = await _userManager.ChangePasswordAsync(user, currentPassword, newPassword);
        
        if (!result.Succeeded)
        {
            var error = result.Errors.FirstOrDefault()?.Description ?? "Failed to change password";
            return AuthResult.Failure(error);
        }

        // Clear must change password flag
        user.MustChangePassword = false;
        await _userManager.UpdateAsync(user);

        // Re-sign in to refresh claims
        await _signInManager.SignOutAsync();
        var claims = GetUserClaims(user);
        await _signInManager.SignInWithClaimsAsync(user, isPersistent: false, claims);

        _logger.LogInformation("Password changed for user: {Email}", user.Email);
        return AuthResult.Success(user);
    }

    public async Task<AuthResult> CreateUserAsync(string email, string fullName, string password, bool isAdmin, UserPermissions permissions)
    {
        var existingUser = await _userManager.FindByEmailAsync(email);
        if (existingUser != null)
        {
            return AuthResult.Failure("A user with this email already exists");
        }

        var user = new ApplicationUser
        {
            UserName = email,
            Email = email,
            FullName = fullName,
            IsAdmin = isAdmin,
            IsActive = true,
            MustChangePassword = true, // Force password change on first login
            
            // Permissions (ignored if IsAdmin)
            CanManageInventory = permissions.CanManageInventory,
            CanManageAllRateCards = permissions.CanManageAllRateCards,
            CanDeleteRateCards = permissions.CanDeleteRateCards,
            CanManageAllQuotes = permissions.CanManageAllQuotes,
            CanDeleteQuotes = permissions.CanDeleteQuotes,
            CanAccessSettings = permissions.CanAccessSettings,
            CanManageMasterData = permissions.CanManageMasterData,
            CanManageUsers = permissions.CanManageUsers,
            CanSendEmail = permissions.CanSendEmail,
            CanViewEmailHistory = permissions.CanViewEmailHistory,
            CanViewClients = permissions.CanViewClients,
            CanManageClients = permissions.CanManageClients
        };

        var result = await _userManager.CreateAsync(user, password);
        
        if (!result.Succeeded)
        {
            var error = result.Errors.FirstOrDefault()?.Description ?? "Failed to create user";
            return AuthResult.Failure(error);
        }

        _logger.LogInformation("User created: {Email}", email);
        return AuthResult.Success(user);
    }

    public async Task<AuthResult> ResetPasswordAsync(string userId, string newPassword)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null)
        {
            return AuthResult.Failure("User not found");
        }

        // Remove existing password and set new one
        var token = await _userManager.GeneratePasswordResetTokenAsync(user);
        var result = await _userManager.ResetPasswordAsync(user, token, newPassword);

        if (!result.Succeeded)
        {
            var error = result.Errors.FirstOrDefault()?.Description ?? "Failed to reset password";
            return AuthResult.Failure(error);
        }

        // Force password change on next login
        user.MustChangePassword = true;
        await _userManager.UpdateAsync(user);

        _logger.LogInformation("Password reset for user: {Email}", user.Email);
        _auditService?.LogPasswordChanged(user.Id, user.Email ?? "Unknown", GetClientIpAddress(), GetUserAgent());
        return AuthResult.Success(user);
    }

    public IEnumerable<Claim> GetUserClaims(ApplicationUser user)
    {
        var claims = new List<Claim>
        {
            new("FullName", user.FullName),
            new("IsAdmin", user.IsAdmin.ToString().ToLower()),
            new("MustChangePassword", user.MustChangePassword.ToString().ToLower())
        };

        // Add permission claims (these are checked even if not admin, but admin bypasses in PermissionService)
        if (user.IsAdmin || user.CanManageInventory)
            claims.Add(new Claim("CanManageInventory", "true"));
            
        if (user.IsAdmin || user.CanManageAllRateCards)
            claims.Add(new Claim("CanManageAllRateCards", "true"));
            
        if (user.IsAdmin || user.CanDeleteRateCards)
            claims.Add(new Claim("CanDeleteRateCards", "true"));
            
        if (user.IsAdmin || user.CanManageAllQuotes)
            claims.Add(new Claim("CanManageAllQuotes", "true"));
            
        if (user.IsAdmin || user.CanDeleteQuotes)
            claims.Add(new Claim("CanDeleteQuotes", "true"));
            
        if (user.IsAdmin || user.CanAccessSettings)
            claims.Add(new Claim("CanAccessSettings", "true"));
            
        if (user.IsAdmin || user.CanManageMasterData)
            claims.Add(new Claim("CanManageMasterData", "true"));
            
        if (user.IsAdmin || user.CanManageUsers)
            claims.Add(new Claim("CanManageUsers", "true"));
            
        // Email permissions - default to true (opt-out model)
        if (user.IsAdmin || user.CanSendEmail)
            claims.Add(new Claim("CanSendEmail", "true"));
            
        if (user.IsAdmin || user.CanViewEmailHistory)
            claims.Add(new Claim("CanViewEmailHistory", "true"));
        
        // Client permissions - default to true (opt-out model)
        if (user.IsAdmin || user.CanViewClients)
            claims.Add(new Claim("CanViewClients", "true"));
            
        if (user.IsAdmin || user.CanManageClients)
            claims.Add(new Claim("CanManageClients", "true"));
            
        // Template permissions - default to true (opt-out model)
        if (user.IsAdmin || user.CanManageTemplates)
            claims.Add(new Claim("CanManageTemplates", "true"));

        return claims;
    }
}
