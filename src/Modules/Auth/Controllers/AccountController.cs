using AgencyCardPro.Modules.Auth.Events;
using AgencyCardPro.Modules.Auth.Services;
using AgencyCardPro.Modules.Auth.Views;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Swap.Htmx;

namespace AgencyCardPro.Modules.Auth.Controllers;

/// <summary>
/// Controller for authentication operations.
/// Uses _AuthLayout for all views (no sidebar/navigation).
/// </summary>
public class AccountController : SwapController
{
    private readonly IAuthService _authService;
    private readonly ILogger<AccountController> _logger;

    public AccountController(IAuthService authService, ILogger<AccountController> logger)
    {
        _authService = authService;
        _logger = logger;
    }

    // ===== LOGIN =====

    [HttpGet]
    [AllowAnonymous]
    public IActionResult Login(string? returnUrl = null)
    {
        // If already logged in, redirect
        if (User.Identity?.IsAuthenticated == true)
        {
            // Check if must change password
            if (User.HasClaim("MustChangePassword", "true"))
            {
                return RedirectToAction(nameof(ChangePassword));
            }
            return Redirect(returnUrl ?? "/");
        }

        ViewData["ReturnUrl"] = returnUrl;
        return View(AuthViews.Login);
    }

    [HttpPost]
    [AllowAnonymous]
    [EnableRateLimiting("auth")]
    public async Task<IActionResult> Login(LoginDto model, string? returnUrl = null)
    {
        // Validate
        if (string.IsNullOrWhiteSpace(model.Email))
        {
            ViewData["Error"] = "Email is required";
            return PartialView(AuthViews.Partials.LoginForm, model);
        }

        if (string.IsNullOrWhiteSpace(model.Password))
        {
            ViewData["Error"] = "Password is required";
            return PartialView(AuthViews.Partials.LoginForm, model);
        }

        var result = await _authService.SignInAsync(model.Email, model.Password, model.RememberMe);

        if (!result.Succeeded)
        {
            ViewData["Error"] = result.ErrorMessage;
            return PartialView(AuthViews.Partials.LoginForm, model);
        }

        // Check if must change password
        if (result.User?.MustChangePassword == true)
        {
            Response.Headers["HX-Redirect"] = Url.Action(nameof(ChangePassword))!;
            return Ok();
        }

        // Redirect to return URL or home
        var redirectUrl = returnUrl ?? "/";
        Response.Headers["HX-Redirect"] = redirectUrl;
        return Ok();
    }

    // ===== LOGOUT =====

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> Logout()
    {
        await _authService.SignOutAsync();
        Response.Headers["HX-Redirect"] = Url.Action(nameof(Login))!;
        return Ok();
    }

    // ===== CHANGE PASSWORD =====

    [HttpGet]
    [Authorize]
    public IActionResult ChangePassword()
    {
        var mustChange = User.HasClaim("MustChangePassword", "true");
        ViewData["MustChange"] = mustChange;
        ViewData["Title"] = mustChange ? "Change Your Password" : "Change Password";
        return View(AuthViews.ChangePassword);
    }

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> ChangePassword(ChangePasswordDto model)
    {
        // Validate
        if (string.IsNullOrWhiteSpace(model.CurrentPassword))
        {
            ViewData["Error"] = "Current password is required";
            return PartialView(AuthViews.Partials.ChangePasswordForm, model);
        }

        if (string.IsNullOrWhiteSpace(model.NewPassword))
        {
            ViewData["Error"] = "New password is required";
            return PartialView(AuthViews.Partials.ChangePasswordForm, model);
        }

        if (model.NewPassword.Length < AuthModule.PasswordPolicy.MinLength)
        {
            ViewData["Error"] = $"New password must be at least {AuthModule.PasswordPolicy.MinLength} characters";
            return PartialView(AuthViews.Partials.ChangePasswordForm, model);
        }

        if (model.NewPassword != model.ConfirmPassword)
        {
            ViewData["Error"] = "Passwords do not match";
            return PartialView(AuthViews.Partials.ChangePasswordForm, model);
        }

        var result = await _authService.ChangePasswordAsync(model.CurrentPassword, model.NewPassword);

        if (!result.Succeeded)
        {
            ViewData["Error"] = result.ErrorMessage;
            return PartialView(AuthViews.Partials.ChangePasswordForm, model);
        }

        // Redirect to home
        Response.Headers["HX-Redirect"] = "/";
        return Ok();
    }

    // ===== ACCESS DENIED =====

    [HttpGet]
    [AllowAnonymous]
    public IActionResult AccessDenied(string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        return View(AuthViews.AccessDenied);
    }
}
