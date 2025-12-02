/* ===== EMAIL MODULE JAVASCRIPT ===== */
/* Extracted from inline scripts in Email module views */

/**
 * Close the email modal with animation
 */
function closeEmailModal() {
    var modal = document.querySelector('.modal-backdrop');
    if (modal) {
        modal.classList.add('closing');
        setTimeout(function() {
            modal.remove();
        }, 200);
    }
}

/**
 * Close the email history modal with animation
 */
function closeHistoryModal() {
    var modal = document.querySelector('.modal-backdrop');
    if (modal) {
        modal.classList.add('closing');
        setTimeout(function() {
            modal.remove();
        }, 200);
    }
}

/**
 * Show the email sending overlay
 */
function showEmailSendingOverlay() {
    var overlay = document.querySelector('.email-sending-overlay');
    if (overlay) {
        overlay.classList.add('active');
    }
}

/**
 * Hide the email sending overlay
 */
function hideEmailSendingOverlay() {
    var overlay = document.querySelector('.email-sending-overlay');
    if (overlay) {
        overlay.classList.remove('active');
    }
}

/**
 * Toggle email recipient selection
 * @param {HTMLElement} element - The checkbox element
 */
function toggleRecipient(element) {
    var label = element.closest('.recipient-label');
    if (label) {
        if (element.checked) {
            label.classList.add('selected');
        } else {
            label.classList.remove('selected');
        }
    }
    updateSendButtonState();
}

/**
 * Update the send button state based on recipient selection
 */
function updateSendButtonState() {
    var sendBtn = document.querySelector('.send-email-btn');
    if (!sendBtn) return;
    
    var checkedRecipients = document.querySelectorAll('input[name="Recipients"]:checked');
    sendBtn.disabled = checkedRecipients.length === 0;
}

/**
 * Select all email recipients
 */
function selectAllRecipients() {
    var checkboxes = document.querySelectorAll('input[name="Recipients"]');
    checkboxes.forEach(function(cb) {
        cb.checked = true;
        var label = cb.closest('.recipient-label');
        if (label) {
            label.classList.add('selected');
        }
    });
    updateSendButtonState();
}

/**
 * Deselect all email recipients
 */
function deselectAllRecipients() {
    var checkboxes = document.querySelectorAll('input[name="Recipients"]');
    checkboxes.forEach(function(cb) {
        cb.checked = false;
        var label = cb.closest('.recipient-label');
        if (label) {
            label.classList.remove('selected');
        }
    });
    updateSendButtonState();
}

/**
 * Submit email form with overlay
 * @param {Event} event - The form submit event
 */
async function submitEmailForm(event) {
    event.preventDefault();
    var form = event.target;
    
    // Validate at least one recipient
    var checkedRecipients = form.querySelectorAll('input[name="Recipients"]:checked');
    if (checkedRecipients.length === 0) {
        if (typeof showToast === 'function') {
            showToast('Please select at least one recipient', 'warning');
        }
        return;
    }
    
    // Show sending overlay
    showEmailSendingOverlay();
    
    var formData = new FormData(form);
    
    try {
        var response = await fetch(form.action, {
            method: 'POST',
            body: formData
        });
        
        var result = await response.json();
        
        if (result.success) {
            hideEmailSendingOverlay();
            closeEmailModal();
            
            if (typeof showToast === 'function') {
                showToast('Email sent successfully', 'success');
            }
        } else {
            hideEmailSendingOverlay();
            if (typeof showToast === 'function') {
                showToast(result.message || 'Error sending email', 'error');
            }
        }
    } catch (error) {
        console.error('Error sending email:', error);
        hideEmailSendingOverlay();
        if (typeof showToast === 'function') {
            showToast('Error sending email', 'error');
        }
    }
}

/**
 * View email details in history
 * @param {number} emailId - The email ID to view
 */
function viewEmailDetails(emailId) {
    // Toggle details visibility
    var detailsRow = document.getElementById('email-details-' + emailId);
    if (detailsRow) {
        detailsRow.classList.toggle('expanded');
    }
}

/**
 * Resend a previously sent email
 * @param {number} emailId - The email ID to resend
 */
async function resendEmail(emailId) {
    if (!confirm('Are you sure you want to resend this email?')) {
        return;
    }
    
    try {
        var response = await fetch('/Email/Resend/' + emailId, {
            method: 'POST',
            headers: {
                'X-Requested-With': 'XMLHttpRequest'
            }
        });
        
        var result = await response.json();
        
        if (result.success) {
            if (typeof showToast === 'function') {
                showToast('Email resent successfully', 'success');
            }
            // Refresh history if on history view
            htmx.trigger(document.body, 'refreshEmailHistory');
        } else {
            if (typeof showToast === 'function') {
                showToast(result.message || 'Error resending email', 'error');
            }
        }
    } catch (error) {
        console.error('Error resending email:', error);
        if (typeof showToast === 'function') {
            showToast('Error resending email', 'error');
        }
    }
}

// Setup escape key handlers when email modals are shown
document.addEventListener('htmx:afterSwap', function(e) {
    var modal = e.detail.target.querySelector('.modal-backdrop');
    if (modal) {
        if (modal.querySelector('.email-form') || modal.querySelector('#email-modal-form')) {
            document.addEventListener('keydown', function handler(evt) {
                if (evt.key === 'Escape') {
                    closeEmailModal();
                    document.removeEventListener('keydown', handler);
                }
            });
        } else if (modal.querySelector('.history-list')) {
            document.addEventListener('keydown', function handler(evt) {
                if (evt.key === 'Escape') {
                    closeHistoryModal();
                    document.removeEventListener('keydown', handler);
                }
            });
        }
    }
});

// Initialize send button state when email modal loads
document.addEventListener('htmx:afterSettle', function(e) {
    if (e.detail.target.querySelector('.email-form')) {
        updateSendButtonState();
    }
});
