/* ===== CLIENTS MODULE JAVASCRIPT ===== */
/* Extracted from inline scripts in Client module views */
/* Quick create submission now handled via HTMX in _QuickCreateModal.cshtml */

/**
 * Clear client search input and trigger search
 */
function clearClientSearch() {
    var searchInput = document.getElementById('client-search');
    if (searchInput) {
        searchInput.value = '';
        htmx.trigger(searchInput, 'search');
    }
}

/**
 * Setup modal escape handler for any modal
 * Used by modals that need escape key to close
 */
function setupModalEscapeHandler(closeFunction) {
    var handler = function(e) {
        if (e.key === 'Escape') {
            closeFunction();
            document.removeEventListener('keydown', handler);
        }
    };
    document.addEventListener('keydown', handler);
}

/**
 * Auto-focus first input in a modal
 * @param {string} inputId - The ID of the input to focus
 */
function autoFocusModalInput(inputId) {
    setTimeout(function() {
        var input = document.getElementById(inputId);
        if (input) {
            input.focus();
            input.select();
        }
    }, 100);
}

// Setup escape key handlers when modals are shown
document.addEventListener('htmx:afterSwap', function(e) {
    // If a modal was just loaded, set up escape handler
    var modal = e.detail.target.querySelector('.modal-backdrop');
    if (modal) {
        // Use global closeModal for all client modals
        setupModalEscapeHandler(closeModal);
        
        // Auto-focus appropriate input
        if (modal.querySelector('#client-modal-form')) {
            autoFocusModalInput('client-name');
        } else if (modal.querySelector('#quick-create-form')) {
            autoFocusModalInput('quick-client-name');
        }
    }
});
