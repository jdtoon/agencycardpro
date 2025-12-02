/* ===== CLIENTS MODULE JAVASCRIPT ===== */
/* Extracted from inline scripts in Client module views */

/**
 * Close the client modal with animation
 */
function closeClientModal() {
    var modal = document.querySelector('.modal-backdrop');
    if (modal) {
        modal.classList.add('closing');
        setTimeout(function() {
            modal.remove();
        }, 200);
    }
}

/**
 * Close the client details modal with animation
 */
function closeDetailsModal() {
    var modal = document.querySelector('.modal-backdrop');
    if (modal) {
        modal.classList.add('closing');
        setTimeout(function() {
            modal.remove();
        }, 200);
    }
}

/**
 * Close the quick create modal with animation
 */
function closeQuickCreateModal() {
    var modal = document.querySelector('.modal-backdrop');
    if (modal) {
        modal.classList.add('closing');
        setTimeout(function() {
            modal.remove();
        }, 200);
    }
}

/**
 * Submit quick create client form via AJAX
 * @param {Event} event - The form submit event
 */
async function submitQuickCreateClient(event) {
    event.preventDefault();
    var form = event.target;
    var formData = new FormData(form);
    
    try {
        var response = await fetch(form.action, {
            method: 'POST',
            body: formData
        });
        
        var result = await response.json();
        
        if (result.success) {
            // Auto-select the new client
            selectClient(result.id, result.name, result.email, result.phone);
            closeQuickCreateModal();
            
            // Show success toast if available
            if (typeof showToast === 'function') {
                showToast('Client created successfully', 'success');
            }
        } else {
            // Show error toast if available
            if (typeof showToast === 'function') {
                showToast(result.message || 'Error creating client', 'error');
            }
        }
    } catch (error) {
        console.error('Error submitting quick create form:', error);
        if (typeof showToast === 'function') {
            showToast('Error creating client', 'error');
        }
    }
}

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
        // Determine which close function to use based on modal content
        if (modal.querySelector('#client-modal-form')) {
            setupModalEscapeHandler(closeClientModal);
            autoFocusModalInput('client-name');
        } else if (modal.querySelector('#quick-create-form')) {
            setupModalEscapeHandler(closeQuickCreateModal);
            autoFocusModalInput('quick-client-name');
        } else if (modal.querySelector('.details-header')) {
            setupModalEscapeHandler(closeDetailsModal);
        }
    }
});
