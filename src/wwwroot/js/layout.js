/**
 * Layout.js - Main layout JavaScript functionality
 * Extracted from _Layout.cshtml inline scripts
 */

// ===== BROWSER TITLE UPDATE ON HTMX NAVIGATION =====

document.body.addEventListener('htmx:afterSettle', function(e) {
    var titleEl = e.detail.elt.querySelector('[data-page-title]');
    if (titleEl) {
        document.title = titleEl.dataset.pageTitle + ' - AgencyCardPro';
    }
});

// ===== SIDEBAR FUNCTIONALITY =====

// Sidebar toggle - works on all screen sizes
function toggleSidebar() {
    const sidebar = document.getElementById('sidebar');
    const overlay = document.getElementById('sidebar-overlay');
    
    if (!sidebar || !overlay) {
        console.error('Sidebar elements not found');
        return;
    }
    
    const isMobile = window.innerWidth <= 768;
    
    if (isMobile) {
        // Mobile: slide in/out drawer
        sidebar.classList.toggle('open');
        overlay.classList.toggle('open');
        document.body.style.overflow = sidebar.classList.contains('open') ? 'hidden' : '';
    } else {
        // Desktop: collapse/expand
        document.body.classList.toggle('sidebar-collapsed');
    }
}

function closeMobileSidebar() {
    const sidebar = document.getElementById('sidebar');
    const overlay = document.getElementById('sidebar-overlay');
    if (sidebar) sidebar.classList.remove('open');
    if (overlay) overlay.classList.remove('open');
    document.body.style.overflow = '';
}

// Reset mobile state on resize to desktop
window.addEventListener('resize', function() {
    if (window.innerWidth > 768) {
        const sidebar = document.getElementById('sidebar');
        const overlay = document.getElementById('sidebar-overlay');
        if (sidebar) sidebar.classList.remove('open');
        if (overlay) overlay.classList.remove('open');
        document.body.style.overflow = '';
    }
});

// ===== MODAL CLOSE (Universal) =====

/**
 * Close any modal with animation
 * Works with both .modal-backdrop and .modal-overlay patterns
 * @param {HTMLElement|string} modalOrId - Modal element, ID string, or null to find automatically
 */
function closeModal(modalOrId) {
    let modal;
    
    if (typeof modalOrId === 'string') {
        modal = document.getElementById(modalOrId);
    } else if (modalOrId instanceof HTMLElement) {
        modal = modalOrId;
    } else {
        // Auto-find: check for modal-backdrop first (animated), then modal-overlay
        modal = document.querySelector('.modal-backdrop') || document.querySelector('.modal-overlay[style*="display: flex"]');
    }
    
    if (!modal) return;
    
    // If it has closing animation support, use it
    if (modal.classList.contains('modal-backdrop')) {
        modal.classList.add('closing');
        setTimeout(() => modal.remove(), 200);
    } else {
        // Direct remove for modal-overlay or other patterns
        modal.remove();
    }
}

// ===== PASSWORD VISIBILITY TOGGLE =====

function togglePassword(inputId, button) {
    const input = document.getElementById(inputId);
    if (input.type === 'password') {
        input.type = 'text';
        button.textContent = '🙈';
        button.setAttribute('aria-label', 'Hide password');
    } else {
        input.type = 'password';
        button.textContent = '👁';
        button.setAttribute('aria-label', 'Show password');
    }
}

// ===== COPY TO CLIPBOARD =====

function copyToClipboard(text, element) {
    navigator.clipboard.writeText(text).then(function() {
        element.classList.add('copied');
        setTimeout(function() {
            element.classList.remove('copied');
        }, 1500);
    }).catch(function(err) {
        console.error('Failed to copy:', err);
    });
}

// ===== AUTO-SELECT NUMBER INPUTS =====

document.addEventListener('focus', function(e) {
    if (e.target.type === 'number') {
        setTimeout(() => e.target.select(), 0);
    }
}, true);

// ===== CLOSE DETAILS DROPDOWNS ON OUTSIDE CLICK =====

document.addEventListener('click', function(e) {
    // Close all open <details class="dropdown"> when clicking outside
    if (!e.target.closest('details.dropdown')) {
        document.querySelectorAll('details.dropdown[open]').forEach(d => d.removeAttribute('open'));
    }
});

// ===== NAV MENU ACTIVE STATE =====

document.addEventListener('DOMContentLoaded', function() {
    const navMenu = document.getElementById('nav-menu');
    if (navMenu) {
        navMenu.addEventListener('click', function(e) {
            const link = e.target.closest('a');
            if (link && link.classList.contains('nav-item')) {
                document.querySelectorAll('.nav-item').forEach(el => el.classList.remove('active'));
                link.classList.add('active');
                // Close sidebar on mobile after navigation
                if (window.innerWidth <= 768) {
                    closeMobileSidebar();
                }
            }
        });
    }
});

// ===== KEYBOARD SHORTCUTS =====

(function() {
    let gPressed = false;
    let gTimeout;
    
    document.addEventListener('keydown', function(e) {
        // Don't trigger shortcuts when typing in inputs
        if (e.target.tagName === 'INPUT' || e.target.tagName === 'TEXTAREA' || e.target.tagName === 'SELECT') {
            // Allow Escape in inputs
            if (e.key === 'Escape') {
                e.target.blur();
            }
            return;
        }
        
        // Show help with ?
        if (e.key === '?' && !e.ctrlKey && !e.metaKey) {
            e.preventDefault();
            document.getElementById('shortcuts-modal').style.display = 'flex';
            return;
        }
        
        // Close modal on Escape - prioritize modals over sidebar
        if (e.key === 'Escape') {
            // Check for modal-backdrop first (HTMX-loaded modals)
            const backdrop = document.querySelector('.modal-backdrop');
            if (backdrop) {
                closeModal(backdrop);
                e.preventDefault();
                return;
            }
            // Then check for modal-overlay (older pattern)
            const visibleModal = document.querySelector('.modal-overlay[style*="display: flex"], .modal-overlay[style*="display:flex"], #shortcuts-modal[style*="display: flex"]');
            if (visibleModal) {
                const closeBtn = visibleModal.querySelector('.modal-header button');
                if (closeBtn) {
                    closeBtn.click();
                } else {
                    visibleModal.style.display = 'none';
                }
                e.preventDefault();
                return;
            }
            // No modal open - don't collapse sidebar (it's annoying)
            return;
        }
        
        // Focus search with /
        if (e.key === '/' && !e.ctrlKey && !e.metaKey) {
            const searchInput = document.querySelector('input[name="search"], #rate-card-search, #inventory-search');
            if (searchInput) {
                e.preventDefault();
                searchInput.focus();
                searchInput.select();
            }
            return;
        }
        
        // Two-key navigation: G then another key
        if (e.key.toLowerCase() === 'g' && !gPressed && !e.ctrlKey && !e.metaKey) {
            gPressed = true;
            clearTimeout(gTimeout);
            gTimeout = setTimeout(() => { gPressed = false; }, 1000);
            return;
        }
        
        if (gPressed) {
            gPressed = false;
            clearTimeout(gTimeout);
            let navTo = null;
            
            switch(e.key.toLowerCase()) {
                case 'd': navTo = '/Home'; break;
                case 'r': navTo = '/RateCard'; break;
                case 'i': navTo = '/Inventory'; break;
                case 'q': navTo = '/Quote'; break;
                case 's': navTo = '/Settings'; break;
            }
            
            if (navTo) {
                e.preventDefault();
                htmx.ajax('GET', navTo, {target: '.main-content', swap: 'innerHTML'});
                history.pushState({}, '', navTo);
            }
            return;
        }
        
        // N for new item
        if (e.key.toLowerCase() === 'n' && !e.ctrlKey && !e.metaKey) {
            const newBtn = document.querySelector('.header-actions .btn-primary');
            if (newBtn) {
                e.preventDefault();
                newBtn.click();
            }
            return;
        }
    });
})();
