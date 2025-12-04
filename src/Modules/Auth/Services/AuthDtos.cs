using System.ComponentModel.DataAnnotations;

namespace AgencyCardPro.Modules.Auth.Services;

/// <summary>
/// DTO for login form submission.
/// </summary>
public class LoginDto
{
    [Required(ErrorMessage = "Email is required")]
    [EmailAddress(ErrorMessage = "Invalid email address")]
    [MaxLength(256, ErrorMessage = "Email must be 256 characters or less")]
    public string Email { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "Password is required")]
    [MaxLength(128, ErrorMessage = "Password must be 128 characters or less")]
    public string Password { get; set; } = string.Empty;
    
    public bool RememberMe { get; set; }
}

/// <summary>
/// DTO for change password form submission.
/// </summary>
public class ChangePasswordDto
{
    [Required(ErrorMessage = "Current password is required")]
    [MaxLength(128, ErrorMessage = "Password must be 128 characters or less")]
    public string CurrentPassword { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "New password is required")]
    [MinLength(10, ErrorMessage = "Password must be at least 10 characters")]
    [MaxLength(128, ErrorMessage = "Password must be 128 characters or less")]
    public string NewPassword { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "Confirm password is required")]
    [Compare(nameof(NewPassword), ErrorMessage = "Passwords do not match")]
    public string ConfirmPassword { get; set; } = string.Empty;
}

/// <summary>
/// DTO for creating/editing users.
/// </summary>
public class UserDto
{
    public string? Id { get; set; }
    
    [Required(ErrorMessage = "Email is required")]
    [EmailAddress(ErrorMessage = "Invalid email address")]
    [MaxLength(256, ErrorMessage = "Email must be 256 characters or less")]
    public string Email { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "Full name is required")]
    [MaxLength(200, ErrorMessage = "Full name must be 200 characters or less")]
    public string FullName { get; set; } = string.Empty;
    
    [MaxLength(128, ErrorMessage = "Password must be 128 characters or less")]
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
    [Required]
    public string UserId { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "New password is required")]
    [MinLength(10, ErrorMessage = "Password must be at least 10 characters")]
    [MaxLength(128, ErrorMessage = "Password must be 128 characters or less")]
    public string NewPassword { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "Confirm password is required")]
    [Compare(nameof(NewPassword), ErrorMessage = "Passwords do not match")]
    public string ConfirmPassword { get; set; } = string.Empty;
}
