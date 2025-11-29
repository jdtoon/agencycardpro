using Swap.Htmx.Attributes;

namespace AgencyCardPro.Modules.Auth.Events;

/// <summary>
/// Auth module events for authentication and user management.
/// </summary>
[SwapEventSource]
public static partial class AuthEvents
{
    // Login/Logout
    public const string User_LoggedIn = "auth.user.loggedin";
    public const string User_LoggedOut = "auth.user.loggedout";
    public const string User_PasswordChanged = "auth.user.passwordchanged";
    
    // User Management
    public const string User_Created = "auth.user.created";
    public const string User_Updated = "auth.user.updated";
    public const string User_Deactivated = "auth.user.deactivated";
    public const string User_PasswordReset = "auth.user.passwordreset";
}
