using AgencyCardPro.Modules.Auth.Events;
using AgencyCardPro.Modules.Auth.Services;
using AgencyCardPro.Modules.Auth.Views;
using AgencyCardPro.Data;
using Microsoft.EntityFrameworkCore;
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
    private readonly AppDbContext _db;
    private readonly ILogger<AccountController> _logger;

    public AccountController(IAuthService authService, AppDbContext db, ILogger<AccountController> logger)
    {
        _authService = authService;
        _db = db;
        _logger = logger;
    }

    private const string OnboardingCompletedKey = "OnboardingWizardCompleted";
    private static bool IsDefaultLanding(string? returnUrl) => string.IsNullOrWhiteSpace(returnUrl) || returnUrl == "/";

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

        // Auto-start onboarding on default landing when onboarding is incomplete.
        // Keep deep links (returnUrl) working as-is.
        if (IsDefaultLanding(returnUrl))
        {
            var onboardingComplete = await _db.SystemSettings.AnyAsync(s => s.Key == OnboardingCompletedKey);
            if (!onboardingComplete)
            {
                var step = await GetOnboardingResumeStepAsync();
                redirectUrl = $"/Onboarding?step={step}";
            }
        }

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

        // Redirect to onboarding if not completed; otherwise home
        var redirectUrl = "/";

        var onboardingComplete = await _db.SystemSettings.AnyAsync(s => s.Key == OnboardingCompletedKey);
        if (!onboardingComplete)
        {
            var step = await GetOnboardingResumeStepAsync();
            redirectUrl = $"/Onboarding?step={step}";
        }

        Response.Headers["HX-Redirect"] = redirectUrl;
        return Ok();
    }

    private async Task<int> GetOnboardingResumeStepAsync()
    {
        // Step 1: agency settings
        var agency = await _db.AgencySettings.FirstOrDefaultAsync();
        if (agency == null || string.IsNullOrWhiteSpace(agency.AgencyName))
        {
            return 1;
        }

        // Steps 2-5: stored as SystemSettings IDs
        var keys = new[]
        {
            "OnboardingSupplierId",
            "OnboardingInventoryItemId",
            "OnboardingRateCardId",
            "OnboardingQuoteId"
        };

        var values = await _db.SystemSettings
            .Where(s => keys.Contains(s.Key))
            .Select(s => new { s.Key, s.Value })
            .ToListAsync();

        bool HasId(string k) => values.Any(v => v.Key == k && int.TryParse(v.Value, out var id) && id > 0);

        if (!HasId("OnboardingSupplierId")) return 2;
        if (!HasId("OnboardingInventoryItemId")) return 3;
        if (!HasId("OnboardingRateCardId")) return 4;
        if (!HasId("OnboardingQuoteId")) return 5;

        return 5;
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
