/**
 * Branding Module JavaScript
 * Extracted from Branding views inline scripts
 */

// ===== AGENCY SETTINGS =====

// Reload theme CSS and sidebar branding when agency settings are saved (no page reload!)
// Event name uses dot notation: "agency.updated" from BrandingEvents
document.body.addEventListener('agency.updated', function() {
    console.log('agency.updated event received - reloading theme CSS and sidebar branding');
    
    // Reload theme CSS
    var themeLink = document.querySelector('link[href*="/branding/theme.css"]');
    if (themeLink) {
        var href = themeLink.href.split('?')[0];
        themeLink.href = href + '?v=' + Date.now();
        console.log('Theme CSS reloaded:', themeLink.href);
    }
    
    // Fetch updated branding settings and update sidebar
    fetch('/branding/settings.json')
        .then(response => response.json())
        .then(data => {
            console.log('Branding settings fetched:', data);
            
            // Update sidebar brand name
            var brandElements = document.querySelectorAll('.brand, .brand-mobile, .collapsed-brand');
            brandElements.forEach(function(el) {
                if (data.AgencyName) {
                    el.textContent = data.AgencyName;
                }
            });
            
            // Update sidebar logo (if logo URL changed)
            var logoElements = document.querySelectorAll('.brand-logo, .brand-mobile-logo, .collapsed-brand-logo');
            logoElements.forEach(function(el) {
                if (data.LogoUrl) {
                    el.src = data.LogoUrl;
                    el.style.display = '';
                    // Hide the text brand if logo exists
                    var parent = el.parentElement;
                    var textBrand = parent.querySelector('.brand, .brand-mobile, .collapsed-brand');
                    if (textBrand) textBrand.style.display = 'none';
                }
            });
        })
        .catch(err => console.error('Failed to fetch branding settings:', err));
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
