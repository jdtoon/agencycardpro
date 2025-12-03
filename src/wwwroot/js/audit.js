/* ===== AUDIT MODULE JAVASCRIPT ===== */
/* Extracted from inline scripts in Audit module views */
/* Tab switching now handled inline via hx-on:click */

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
 * Initialize audit page event handlers
 * Call this after the audit page loads
 */
function initAuditPage() {
    // Close modal on escape key
    document.addEventListener('keydown', function(e) {
        if (e.key === 'Escape') {
            var modal = document.getElementById('audit-detail-modal');
            if (modal && modal.style.display !== 'none') {
                modal.style.display = 'none';
            }
        }
    });
    
    // Close modal on overlay click
    const modal = document.getElementById('audit-detail-modal');
    if (modal) {
        modal.addEventListener('click', function(e) {
            if (e.target === this) {
                this.style.display = 'none';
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
