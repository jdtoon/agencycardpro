/**
 * Branding Module JavaScript
 * Extracted from Branding views inline scripts
 */

// ===== AGENCY SETTINGS =====

// Reload theme CSS when agency settings are saved (no page reload!)
// Event name uses dot notation: "agency.updated" from BrandingEvents
document.body.addEventListener('agency.updated', function() {
    console.log('agency.updated event received - reloading theme CSS');
    var themeLink = document.querySelector('link[href*="/branding/theme.css"]');
    if (themeLink) {
        var href = themeLink.href.split('?')[0];
        themeLink.href = href + '?v=' + Date.now();
        console.log('Theme CSS reloaded:', themeLink.href);
    }
});

// Toggle overlap section visibility based on activation mode
function initRateCardActivationMode() {
    document.querySelectorAll('input[name="RateCardActivationMode"]').forEach(function(radio) {
        radio.addEventListener('change', function() {
            var overlapSection = document.getElementById('overlap-section');
            if (overlapSection) {
                overlapSection.style.display = this.value === 'MultipleActive' ? 'block' : 'none';
            }
        });
    });
}

// Initialize on page load
document.addEventListener('DOMContentLoaded', function() {
    initRateCardActivationMode();
});
