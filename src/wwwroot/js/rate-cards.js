/**
 * Rate Cards Module JavaScript
 * Extracted from RateCards views inline scripts
 */

// ===== RATE CARD INDEX - FILTER FUNCTIONALITY =====

// Items data grouped by type for cascading dropdown (set by view)
var itemsByType = window.itemsByType || {};

function updateFilterItems(type) {
    const itemSelect = document.getElementById('filter-item-select');
    if (!itemSelect) return;
    
    const items = itemsByType[type] || [];
    
    // If "All Types" selected, disable the item dropdown
    if (!type) {
        itemSelect.disabled = true;
        itemSelect.innerHTML = '<option value="">Select a type first</option>';
    } else {
        itemSelect.disabled = false;
        // Clear and rebuild options
        itemSelect.innerHTML = '<option value="">All ' + type + '</option>';
        items.forEach(item => {
            const option = document.createElement('option');
            option.value = item.Id;
            option.textContent = item.Name;
            itemSelect.appendChild(option);
        });
    }
    
    // Trigger the form to filter by new type
    htmx.trigger(itemSelect.closest('form'), 'submit');
}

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

// ===== CREATE RATE CARD MODAL =====

// Items data grouped by type for create modal (set by view)
var createItemsByType = window.createItemsByType || {};

const typeLabels = {
    'Hotel': '🏨 Hotel',
    'Flight': '✈️ Flight', 
    'Excursion': '🎯 Excursion',
    'Transfer': '🚐 Transfer',
    'Visa': '📄 Visa',
    'Other': '📦 Other'
};

function updateCreateItems(type) {
    const itemSelect = document.getElementById('create-item-select');
    if (!itemSelect) return;
    
    const itemLabel = itemSelect.previousElementSibling;
    const mealPlanSelect = document.getElementById('create-mealplan-select');
    const items = createItemsByType[type] || [];
    
    // Update the label to match selected type
    if (itemLabel) {
        itemLabel.textContent = (typeLabels[type] || type) + ' *';
    }
    
    // Clear and rebuild options
    const typeName = type.toLowerCase();
    itemSelect.innerHTML = '<option value="">Select ' + (type === 'Other' ? 'an item' : 'a ' + typeName) + '...</option>';
    items.forEach(item => {
        const option = document.createElement('option');
        option.value = item.Id;
        option.textContent = item.Name;
        itemSelect.appendChild(option);
    });
    
    // Show/hide meal plan for hotels only
    if (mealPlanSelect) {
        if (type === 'Hotel') {
            mealPlanSelect.closest('.form-group').style.display = '';
        } else {
            mealPlanSelect.closest('.form-group').style.display = 'none';
            mealPlanSelect.value = ''; // Clear selection
        }
    }
}

// ===== MODAL ESCAPE KEY HANDLING =====

function setupModalEscapeHandler(modalId) {
    document.addEventListener('keydown', function(e) {
        if (e.key === 'Escape') {
            var modal = document.getElementById(modalId);
            if (modal) modal.remove();
        }
    });
}
