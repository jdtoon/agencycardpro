using Swap.Htmx;
using Swap.Htmx.Events;

namespace AgencyCardPro.Modules.Auth.Events;

/// <summary>
/// Event configuration for the Auth module.
/// Configures toast notifications for authentication operations.
/// </summary>
public class AuthEventConfig : ISwapEventConfiguration
{
    public void Configure(SwapEventBusOptions events)
    {
        // Login/Logout
        events.When(AuthEvents.Auth.User.Loggedin)
              .SuccessToast("Welcome back!");

        events.When(AuthEvents.Auth.User.Loggedout)
              .SuccessToast("You have been logged out");

        events.When(AuthEvents.Auth.User.Passwordchanged)
              .SuccessToast("Password changed successfully");

        // User Management
        events.When(AuthEvents.Auth.User.Created)
              .SuccessToast("User created successfully");

        events.When(AuthEvents.Auth.User.Updated)
              .SuccessToast("User updated successfully");

        events.When(AuthEvents.Auth.User.Deactivated)
              .SuccessToast("User deactivated");

        events.When(AuthEvents.Auth.User.Passwordreset)
              .SuccessToast("Password has been reset");
    }
}
