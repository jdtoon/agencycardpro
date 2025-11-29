namespace AgencyCardPro.Modules.Auth.Views;

/// <summary>
/// View path constants for Auth module.
/// </summary>
public static class AuthViews
{
    public const string Login = "Login";
    public const string ChangePassword = "ChangePassword";
    public const string AccessDenied = "AccessDenied";
    
    public static class Partials
    {
        public const string LoginForm = "_LoginForm";
        public const string ChangePasswordForm = "_ChangePasswordForm";
        public const string UserMenu = "_UserMenu";
    }
}

/// <summary>
/// Element ID constants for Auth module.
/// </summary>
public static class AuthElements
{
    public const string LoginForm = "login-form";
    public const string ChangePasswordForm = "change-password-form";
    public const string LoginError = "login-error";
    public const string PasswordError = "password-error";
}
