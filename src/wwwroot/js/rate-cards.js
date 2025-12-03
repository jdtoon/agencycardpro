/**
 * Rate Cards Module JavaScript
 * Minimal JS - only pagination helpers that are used extensively
 */

// ===== PAGINATION HELPERS =====

function resetPage() {
    const pageInput = document.getElementById('rate-card-page');
    if (pageInput) pageInput.value = '1';
}

function setPage(pageNum) {
    const pageInput = document.getElementById('rate-card-page');
    if (pageInput) pageInput.value = pageNum;
    
    const filterForm = document.getElementById('rate-card-filter-form');
    if (filterForm) htmx.trigger(filterForm, 'submit');
}
