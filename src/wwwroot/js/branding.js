/**
 * Branding Module JavaScript
 * Minimal JS - only for reloading theme CSS which can't be done server-side
 */

// Reload theme CSS when agency settings are saved
// The sidebar brand text will update on next navigation
document.body.addEventListener('agency.updated', function() {
    var themeLink = document.querySelector('link[href*="/branding/theme.css"]');
    if (themeLink) {
        var href = themeLink.href.split('?')[0];
        themeLink.href = href + '?v=' + Date.now();
    }
});
