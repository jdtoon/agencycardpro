/* ===== CLIENTS MODULE JAVASCRIPT ===== */
/* Escape key and modal focus handled globally in layout.js */

/** Clear client search input and trigger search */
function clearClientSearch() {
    var searchInput = document.getElementById('client-search');
    if (searchInput) {
        searchInput.value = '';
        htmx.trigger(searchInput, 'search');
    }
}
