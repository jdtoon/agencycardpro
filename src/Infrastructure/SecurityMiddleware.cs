namespace AgencyCardPro.Infrastructure;

/// <summary>
/// Security middleware configuration including headers and cookie handling.
/// </summary>
public static class SecurityMiddleware
{
    /// <summary>
    /// Add security headers middleware (X-Frame-Options, CSP, etc.)
    /// </summary>
    public static WebApplication UseSecurityHeaders(this WebApplication app)
    {
        app.Use(async (context, next) =>
        {
            var headers = context.Response.Headers;

            // Prevent clickjacking
            headers["X-Frame-Options"] = "SAMEORIGIN";

            // Prevent MIME type sniffing
            headers["X-Content-Type-Options"] = "nosniff";

            // Enable XSS filter
            headers["X-XSS-Protection"] = "1; mode=block";

            // Referrer policy
            headers["Referrer-Policy"] = "strict-origin-when-cross-origin";

            // Permissions policy (disable unnecessary features)
            headers["Permissions-Policy"] = "accelerometer=(), camera=(), geolocation=(), gyroscope=(), magnetometer=(), microphone=(), payment=(), usb=()";

            // Content Security Policy - allow same-origin + inline styles/scripts for HTMX
            // Note: 'unsafe-inline' needed for HTMX attributes and inline styles
            if (!context.Request.Path.StartsWithSegments("/api"))
            {
                headers["Content-Security-Policy"] =
                    "default-src 'self'; " +
                    "script-src 'self' 'unsafe-inline' 'unsafe-eval' https://static.cloudflareinsights.com; " +
                    "style-src 'self' 'unsafe-inline'; " +
                    "img-src 'self' data: https:; " +
                    "font-src 'self'; " +
                    "connect-src 'self' https://cloudflareinsights.com; " +
                    "frame-ancestors 'self';";
            }

            await next();
        });

        return app;
    }

    /// <summary>
    /// Handle corrupted auth cookies gracefully (e.g., after Data Protection key rotation)
    /// </summary>
    public static WebApplication UseCookieErrorHandling(this WebApplication app)
    {
        app.Use(async (context, next) =>
        {
            try
            {
                await next();
            }
            catch (System.Security.Cryptography.CryptographicException)
            {
                // Cookie was encrypted with an old/missing key - clear it and redirect to login
                context.Response.Cookies.Delete(".AgencyCardPro.Auth");
                context.Response.Cookies.Delete(".AspNetCore.Session");
                context.Response.Redirect("/Account/Login");
            }
        });

        return app;
    }
}
