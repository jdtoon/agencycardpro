/* ===== EMAIL MODULE JAVASCRIPT ===== */
/* Minimal JS - only for CSS animation triggers that can't be done server-side */

/**
 * Show the email sending overlay (CSS animation trigger)
 */
function showEmailSendingOverlay() {
    var overlay = document.getElementById('email-sending-overlay');
    if (overlay) {
        overlay.style.display = 'flex';
    }
}

/**
 * Hide the email sending overlay
 */
function hideEmailSendingOverlay() {
    var overlay = document.getElementById('email-sending-overlay');
    if (overlay) {
        overlay.style.display = 'none';
    }
}
