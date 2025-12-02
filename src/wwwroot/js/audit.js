/* ===== AUDIT MODULE JAVASCRIPT ===== */
/* Extracted from inline scripts in Audit module views */

/**
 * Switch between audit tabs (Data Changes / Login History)
 * @param {string} tabId - The tab identifier
 * @param {HTMLElement} button - The clicked tab button
 */
function switchAuditTab(tabId, button) {
    // Hide all tab contents
    document.querySelectorAll('.audit-tab-content').forEach(el => {
        el.style.display = 'none';
        el.classList.remove('active');
    });
    
    // Deactivate all tabs
    document.querySelectorAll('.audit-tab').forEach(el => {
        el.classList.remove('active');
    });
    
    // Show selected tab content
    const tabContent = document.getElementById('tab-' + tabId);
    if (tabContent) {
        tabContent.style.display = 'block';
        tabContent.classList.add('active');
    }
    
    // Activate clicked tab
    button.classList.add('active');
}

/**
 * Show audit detail modal
 * @param {number} id - The audit record ID
 */
function showAuditDetail(id) {
    const detailUrl = window.auditDetailUrl || '/Audit/Detail';
    htmx.ajax('GET', detailUrl + '/' + id, {
        target: '#audit-detail-content',
        swap: 'innerHTML'
    }).then(function() {
        document.getElementById('audit-detail-modal').style.display = 'flex';
    });
}

/**
 * Close the audit detail modal
 */
function closeAuditModal() {
    const modal = document.getElementById('audit-detail-modal');
    if (modal) {
        modal.style.display = 'none';
    }
}

/**
 * Initialize audit page event handlers
 * Call this after the audit page loads
 */
function initAuditPage() {
    // Close modal on escape key
    document.addEventListener('keydown', function(e) {
        if (e.key === 'Escape') {
            closeAuditModal();
        }
    });
    
    // Close modal on overlay click
    const modal = document.getElementById('audit-detail-modal');
    if (modal) {
        modal.addEventListener('click', function(e) {
            if (e.target === this) {
                closeAuditModal();
            }
        });
    }
}

// Auto-initialize when audit page is loaded via HTMX
document.addEventListener('htmx:afterSettle', function(e) {
    if (e.detail.target.querySelector('.audit-page') || e.detail.target.classList.contains('audit-page')) {
        initAuditPage();
    }
});
