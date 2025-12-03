namespace AgencyCardPro.Modules.Auth.Services;

/// <summary>
/// DTO for login form submission.
/// </summary>
public class LoginDto
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public bool RememberMe { get; set; }
}

/// <summary>
/// DTO for change password form submission.
/// </summary>
public class ChangePasswordDto
{
    public string CurrentPassword { get; set; } = string.Empty;
    public string NewPassword { get; set; } = string.Empty;
    public string ConfirmPassword { get; set; } = string.Empty;
}

/// <summary>
/// DTO for creating/editing users.
/// </summary>
public class UserDto
{
    public string? Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string? Password { get; set; } // Only required for create
    public bool IsAdmin { get; set; }
    public bool IsActive { get; set; } = true;
    
    // Permissions
    public bool CanManageInventory { get; set; }
    public bool CanManageAllRateCards { get; set; }
    public bool CanDeleteRateCards { get; set; }
    public bool CanManageAllQuotes { get; set; }
    public bool CanDeleteQuotes { get; set; }
    public bool CanAccessSettings { get; set; }
    public bool CanManageMasterData { get; set; }
    public bool CanManageUsers { get; set; }
    
    // Email Permissions
    public bool CanSendEmail { get; set; } = true;
    public bool CanViewEmailHistory { get; set; } = true;
    
    // Client Permissions
    public bool CanViewClients { get; set; } = true;
    public bool CanManageClients { get; set; } = true;
    
    // Template Permissions
    public bool CanManageTemplates { get; set; } = true;
}

/// <summary>
/// DTO for user list display.
/// </summary>
public class UserListItemDto
{
    public string Id { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public bool IsAdmin { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? LastLoginAt { get; set; }
}

/// <summary>
/// DTO for password reset form.
/// </summary>
public class ResetPasswordDto
{
    public string UserId { get; set; } = string.Empty;
    public string NewPassword { get; set; } = string.Empty;
    public string ConfirmPassword { get; set; } = string.Empty;
}
