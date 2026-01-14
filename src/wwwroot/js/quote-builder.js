/**
 * Quote Builder JavaScript
 * Complex client-side interactions for the quote builder
 */

// ===== GLOBAL STATE =====
var currentZoom = 1;
var quoteId = null;

// ===== PDF PREVIEW (requires form POST to new tab) =====
function handlePdfPreviewClick(e, previewUrl) {
    e.preventDefault();
    var swapState = document.getElementById('quote-builder-state');
    if (!swapState) return;
    
    var tempForm = document.createElement('form');
    tempForm.method = 'POST';
    tempForm.action = previewUrl;
    tempForm.target = '_blank';
    tempForm.style.display = 'none';
    
    // Add antiforgery token
    var antiForgeryToken = document.querySelector('input[name="__RequestVerificationToken"]');
    if (antiForgeryToken) {
        var tokenInput = document.createElement('input');
        tokenInput.type = 'hidden';
        tokenInput.name = '__RequestVerificationToken';
        tokenInput.value = antiForgeryToken.value;
        tempForm.appendChild(tokenInput);
    }
    
    var refInput = document.getElementById('pdf-reference-number');
    if (refInput) {
        var input = document.createElement('input');
        input.type = 'hidden';
        input.name = 'referenceNumber';
        input.value = refInput.value;
        tempForm.appendChild(input);
    }
    
    swapState.querySelectorAll('input[type="hidden"]').forEach(function(el) {
        var input = document.createElement('input');
        input.type = 'hidden';
        input.name = el.name;
        input.value = el.value;
        tempForm.appendChild(input);
    });
    
    document.body.appendChild(tempForm);
    tempForm.submit();
    document.body.removeChild(tempForm);
}

// ===== RATE CARD BULK SELECTION =====
function bulkSelectType(type) {
    var list = document.querySelector('.rate-card-selector-list');
    if (!list) return;
    
    var items = list.querySelectorAll('.rate-card-selector-item[data-type="' + type + '"]:not(.inactive)');
    var checkboxes = [];
    var anyUnchecked = false;
    
    items.forEach(function(item) {
        var cb = item.querySelector('input[type="checkbox"]:not(:disabled)');
        if (cb) {
            checkboxes.push(cb);
            if (!cb.checked) anyUnchecked = true;
        }
    });
    
    // If any are unchecked, check all; otherwise uncheck all (toggle behavior)
    var shouldCheck = anyUnchecked;
    
    checkboxes.forEach(function(cb) {
        if (cb.checked !== shouldCheck) {
            cb.checked = shouldCheck;
            // Manually update the selection state
            var item = cb.closest('.rate-card-selector-item');
            if (item) item.classList.toggle('selected', shouldCheck);
            
            // Trigger change event to update state
            cb.dispatchEvent(new Event('change', { bubbles: true }));
        }
    });
}

// ===== DRAG & DROP SORTING =====
function initSortableItems() {
    var sortable = document.getElementById('selected-items-sortable');
    if (!sortable) return;
    
    var draggedItem = null;
    var placeholder = null;
    
    function createPlaceholder() {
        var el = document.createElement('div');
        el.className = 'selected-item-placeholder';
        return el;
    }
    
    function updateOrder() {
        var ids = [];
        sortable.querySelectorAll('.selected-item').forEach(function(item) {
            ids.push(item.dataset.id);
        });
        var stateInput = document.querySelector('#quote-builder-state [name="RateCardIds"]');
        if (stateInput) stateInput.value = ids.join(',');
        htmx.trigger('#quote-preview', 'configChanged');
    }
    
    sortable.addEventListener('dragstart', function(e) {
        if (!e.target.classList.contains('selected-item')) return;
        draggedItem = e.target;
        placeholder = createPlaceholder();
        placeholder.style.height = draggedItem.offsetHeight + 'px';
        requestAnimationFrame(function() { draggedItem.classList.add('dragging'); });
        e.dataTransfer.effectAllowed = 'move';
        e.dataTransfer.setData('text/plain', '');
    });
    
    sortable.addEventListener('dragover', function(e) {
        e.preventDefault();
        e.dataTransfer.dropEffect = 'move';
        var target = e.target.closest('.selected-item');
        if (!target || target === draggedItem) return;
        var rect = target.getBoundingClientRect();
        if (e.clientY < rect.top + rect.height / 2) {
            target.parentNode.insertBefore(placeholder, target);
        } else {
            target.parentNode.insertBefore(placeholder, target.nextSibling);
        }
    });
    
    sortable.addEventListener('dragend', function(e) {
        if (!draggedItem) return;
        draggedItem.classList.remove('dragging');
        if (placeholder && placeholder.parentNode) {
            placeholder.parentNode.insertBefore(draggedItem, placeholder);
            placeholder.remove();
        }
        updateOrder();
        draggedItem.classList.add('just-dropped');
        setTimeout(function() { draggedItem.classList.remove('just-dropped'); }, 300);
        draggedItem = null;
        placeholder = null;
    });
}

// ===== QUOTE BUILDER INIT =====
function initQuoteBuilder(initialQuoteId) {
    quoteId = initialQuoteId;
    
    // Rate card checkbox changes
    document.addEventListener('change', function(e) {
        var list = document.getElementById('rate-card-list');
        if (!list || !list.contains(e.target)) return;
        if (e.target.type !== 'checkbox' || e.target.name !== 'rateCard') return;
        
        var stateInput = document.querySelector('#quote-builder-state [name="RateCardIds"]');
        var currentIds = stateInput ? stateInput.value.split(',').filter(Boolean) : [];
        var id = e.target.value;
        
        if (e.target.checked) {
            if (currentIds.indexOf(id) === -1) currentIds.push(id);
        } else {
            currentIds = currentIds.filter(function(x) { return x !== id; });
        }
        
        if (stateInput) stateInput.value = currentIds.join(',');
        
        var countSpan = document.getElementById('selected-count');
        if (countSpan) countSpan.textContent = currentIds.length;
        
        var preview = document.getElementById('quote-preview');
        if (preview) htmx.trigger(preview, 'rateCardsChanged');
        htmx.trigger(document.body, 'quote.selection.changed');
    });
    
    // NOTE: Autosave is server-driven via HTMX (no fetch()).
}

// Sync checkbox state with hidden field (called after HTMX swaps)
function syncCheckboxState() {
    var list = document.getElementById('rate-card-list');
    var stateInput = document.querySelector('#quote-builder-state [name="RateCardIds"]');
    if (!list || !stateInput) return;
    
    var selectedIds = stateInput.value.split(',').filter(Boolean);
    list.querySelectorAll('input[name="rateCard"]').forEach(function(cb) {
        var isSelected = selectedIds.indexOf(cb.value) !== -1;
        cb.checked = isSelected && !cb.disabled;
        var item = cb.closest('.rate-card-selector-item');
        if (item) item.classList.toggle('selected', isSelected);
    });
    
    var countSpan = document.getElementById('selected-count');
    if (countSpan) countSpan.textContent = selectedIds.length;
}

// ===== VALIDITY DATE =====
function setValidityDays(days) {
    var date = new Date();
    date.setDate(date.getDate() + days);
    var dateStr = date.toISOString().split('T')[0];
    var input = document.getElementById('input-valid-until');
    if (input) input.value = dateStr;
    var hidden = document.querySelector('#quote-builder-state [name="ValidUntil"]');
    if (hidden) hidden.value = dateStr;
    updateValidityHint(days);
    htmx.trigger('#quote-preview', 'configChanged');
}

function clearValidity() {
    var input = document.getElementById('input-valid-until');
    if (input) input.value = '';
    var hidden = document.querySelector('#quote-builder-state [name="ValidUntil"]');
    if (hidden) hidden.value = '';
    var hint = document.getElementById('validity-hint');
    if (hint) hint.innerHTML = '<span class="hint-none">No expiration set</span>';
    htmx.trigger('#quote-preview', 'configChanged');
}

function updateValidityHint(days) {
    var hint = document.getElementById('validity-hint');
    if (!hint) return;
    if (days > 0) hint.innerHTML = '<span class="hint-valid">✓ Valid for ' + days + ' day' + (days !== 1 ? 's' : '') + '</span>';
    else if (days === 0) hint.innerHTML = '<span class="hint-expiring">⚠ Expires today!</span>';
    else hint.innerHTML = '<span class="hint-expired">✗ Expired ' + Math.abs(days) + ' day' + (Math.abs(days) !== 1 ? 's' : '') + ' ago</span>';
}

// ===== TRAVEL DATES =====
function toggleTravelDateInputs(enabled) {
    var container = document.getElementById('travel-date-inputs');
    if (container) container.classList.toggle('collapsed', !enabled);
}

function updateTravelDateHint() {
    var start = document.getElementById('input-travel-start');
    var end = document.getElementById('input-travel-end');
    var summary = document.getElementById('travel-date-summary');
    if (!start || !end || !summary) return;
    
    var s = start.value ? new Date(start.value) : null;
    var e = end.value ? new Date(end.value) : null;
    
    if (s && e && s < e) {
        var nights = Math.round((e - s) / 86400000);
        summary.innerHTML = '<span class="travel-nights">🌙 ' + nights + ' night' + (nights !== 1 ? 's' : '') + '</span>';
    } else if (s && e) {
        summary.innerHTML = '<span class="travel-error">⚠ End date must be after start</span>';
    } else {
        summary.innerHTML = '';
    }
}

// ===== ZOOM =====
function setPreviewZoom(value) {
    var container = document.getElementById('quote-preview');
    var scrollArea = document.getElementById('preview-scroll-area');
    if (!container || !scrollArea) return;
    
    if (value === 'fit') {
        var fitZoom = (scrollArea.clientWidth - 48) / (210 * 3.78);
        value = Math.max(0.25, Math.min(Math.round(fitZoom * 100) / 100, 2));
    }
    value = Math.max(0.25, Math.min(2, parseFloat(value)));
    currentZoom = value;
    container.style.transform = 'scale(' + value + ')';
    container.dataset.zoom = value;
    var display = document.getElementById('zoom-display');
    if (display) display.textContent = Math.round(value * 100) + '%';
    setTimeout(updatePageBreakIndicators, 150);
}

function adjustZoom(delta) { setPreviewZoom(currentZoom + delta); }

document.addEventListener('keydown', function(e) {
    if (['INPUT', 'TEXTAREA', 'SELECT'].includes(e.target.tagName)) return;
    if ((e.ctrlKey || e.metaKey) && !e.shiftKey && !e.altKey) {
        if (e.key === '=' || e.key === '+') { e.preventDefault(); adjustZoom(0.25); }
        else if (e.key === '-') { e.preventDefault(); adjustZoom(-0.25); }
        else if (e.key === '0') { e.preventDefault(); setPreviewZoom(1); }
    }
});

// ===== COLLAPSIBLE SECTIONS =====
function toggleSection(el) {
    var section = el.closest('.config-section');
    if (section) { section.classList.toggle('collapsed'); saveCollapseState(); }
}

function saveCollapseState() {
    var state = {};
    document.querySelectorAll('.config-section.collapsible').forEach(function(s, i) {
        var title = s.querySelector('.config-section-title');
        state[title ? title.textContent.trim() : 'section-' + i] = s.classList.contains('collapsed');
    });
    localStorage.setItem('quoteBuilderCollapseState', JSON.stringify(state));
}

function restoreCollapseState() {
    try {
        var state = JSON.parse(localStorage.getItem('quoteBuilderCollapseState') || '{}');
        document.querySelectorAll('.config-section.collapsible').forEach(function(s, i) {
            var title = s.querySelector('.config-section-title');
            var key = title ? title.textContent.trim() : 'section-' + i;
            if (state[key] !== undefined) s.classList.toggle('collapsed', state[key]);
        });
    } catch (e) {}
}

// ===== PAGE BREAK INDICATORS =====
var A4_HEIGHT = 990;

function updatePageBreakIndicators() {
    var preview = document.getElementById('quote-preview');
    var paper = preview ? preview.querySelector('.paper') : null;
    if (!paper) return;
    
    paper.querySelectorAll('.page-break-indicator').forEach(function(el) { el.remove(); });
    
    var sections = paper.querySelectorAll('.inventory-section, .quote-notes, .pdf-footer, .rate-info');
    if (!sections.length) return;
    
    var breaks = [], pageEnd = A4_HEIGHT, page = 1;
    var paperRect = paper.getBoundingClientRect();
    
    sections.forEach(function(section) {
        var rect = section.getBoundingClientRect();
        var top = rect.top - paperRect.top, bottom = top + rect.height;
        
        if (top >= pageEnd) { breaks.push({ pos: pageEnd, page: ++page }); pageEnd += A4_HEIGHT; }
        if (bottom > pageEnd && rect.height < A4_HEIGHT * 0.8) { breaks.push({ pos: top, page: ++page }); pageEnd = top + A4_HEIGHT; }
        while (bottom > pageEnd) { breaks.push({ pos: pageEnd, page: ++page }); pageEnd += A4_HEIGHT; }
    });
    
    while (pageEnd < paper.scrollHeight) { breaks.push({ pos: pageEnd, page: ++page }); pageEnd += A4_HEIGHT; }
    
    // Dedupe
    var filtered = [];
    breaks.forEach(function(b) {
        if (!filtered.some(function(f) { return Math.abs(f.pos - b.pos) < 50; })) filtered.push(b);
    });
    
    filtered.forEach(function(b) {
        var el = document.createElement('div');
        el.className = 'page-break-indicator';
        el.dataset.page = b.page;
        el.style.top = b.pos + 'px';
        paper.appendChild(el);
    });
}

// ===== HTMX EVENTS =====
function getItemOverrides() {
    var input = document.querySelector('[name="ItemOverrides"]');
    if (!input) return {};
    try {
        var value = input.value;
        if (!value || value === '{}' || value === 'null') return {};
        return JSON.parse(value) || {};
    } catch (e) {
        return {};
    }
}

function setItemOverrides(overrides) {
    var input = document.querySelector('[name="ItemOverrides"]');
    if (!input) return;
    input.value = JSON.stringify(overrides || {});
}

function hasAnyOverride(o) {
    if (!o) return false;
    if (o.Markup != null) return true;
    if (o.ShowImage != null) return true;
    if (o.ShowMealPlan != null) return true;
    if (o.Notes && String(o.Notes).trim().length) return true;
    if (o.DisplayName && String(o.DisplayName).trim().length) return true;
    if (Array.isArray(o.IncludedSeasonIds) && o.IncludedSeasonIds.length) return true;
    if (Array.isArray(o.IncludedRoomTypeIds) && o.IncludedRoomTypeIds.length) return true;
    if (Array.isArray(o.IncludedCategoryIds) && o.IncludedCategoryIds.length) return true;
    return false;
}

function hydrateOverridePanelsFromState() {
    var overrides = getItemOverrides();
    document.querySelectorAll('[id^="item-override-panel-"]').forEach(function(panel) {
        var id = panel.id.replace('item-override-panel-', '');
        var o = overrides[id] || null;

        var markupCheck = document.getElementById('override-markup-check-' + id);
        var markupInput = document.getElementById('override-markup-' + id);
        if (markupCheck && markupInput) {
            var hasMarkup = !!(o && o.Markup != null);
            markupCheck.checked = hasMarkup;
            markupInput.disabled = !hasMarkup;
            markupInput.value = hasMarkup ? o.Markup : '';
        }

        var notesInput = document.getElementById('override-notes-' + id);
        if (notesInput) notesInput.value = o && o.Notes ? o.Notes : '';

        var nameInput = document.getElementById('override-name-' + id);
        if (nameInput) nameInput.value = o && o.DisplayName ? o.DisplayName : '';

        updateOverrideIndicator(id, o);
    });
}

function toggleItemOverride(itemId, buttonEl) {
    var panel = document.getElementById('item-override-panel-' + itemId);
    if (!panel) return;
    var isOpen = panel.style.display !== 'none';
    panel.style.display = isOpen ? 'none' : 'block';
    if (!isOpen) hydrateOverridePanelsFromState();
    if (buttonEl) buttonEl.classList.toggle('active', !isOpen);
}

function toggleOverrideMarkup(itemId, enabled) {
    var input = document.getElementById('override-markup-' + itemId);
    if (input) {
        input.disabled = !enabled;
        if (!enabled) input.value = '';
    }
    if (!enabled) {
        updateItemOverride(itemId, 'markup', '');
    }
}

function updateItemOverride(itemId, key, value) {
    var overrides = getItemOverrides();
    var id = String(itemId);
    var o = overrides[id] || {};

    if (key === 'markup') {
        var n = parseFloat(value);
        if (value == null || value === '' || Number.isNaN(n)) delete o.Markup;
        else o.Markup = n;
    } else if (key === 'notes') {
        if (value == null || String(value).trim() === '') delete o.Notes;
        else o.Notes = String(value);
    } else if (key === 'displayName') {
        if (value == null || String(value).trim() === '') delete o.DisplayName;
        else o.DisplayName = String(value);
    }

    if (hasAnyOverride(o)) overrides[id] = o;
    else delete overrides[id];

    setItemOverrides(overrides);
    updateOverrideIndicator(id, overrides[id]);
    htmx.trigger('#quote-preview', 'configChanged');
}

document.body.addEventListener('htmx:afterSwap', function(e) {
    var id = e.detail.target && e.detail.target.id;
    if (!id) return;

    if (id === 'rate-card-list') {
        syncCheckboxState();
    }

    if (id === 'selected-rate-cards-container' || id === 'selected-rate-cards') {
        syncCheckboxState();
        hydrateOverridePanelsFromState();
        initSortableItems();
    }
});

function updateOverrideIndicator(id, o) {
    var item = document.querySelector('.selected-item[data-id="' + id + '"]');
    if (!item) return;
    var has = o && Object.keys(o).length > 0;
    item.classList.toggle('has-override', has);
    var details = item.querySelector('.item-details');
    if (!details) return;
    var badge = details.querySelector('.override-badge');
    if (has && !badge) { badge = document.createElement('span'); badge.className = 'override-badge'; badge.textContent = '✨ Custom'; details.appendChild(badge); }
    else if (!has && badge) badge.remove();
}

// ===== INIT =====
document.addEventListener('DOMContentLoaded', function() {
    restoreCollapseState();
    hydrateOverridePanelsFromState();
    var vi = document.getElementById('input-valid-until');
    if (vi) vi.addEventListener('change', function() {
        if (!this.value) { var h = document.getElementById('validity-hint'); if (h) h.innerHTML = '<span class="hint-none">No expiration set</span>'; return; }
        var sel = new Date(this.value), today = new Date();
        sel.setHours(0,0,0,0); today.setHours(0,0,0,0);
        updateValidityHint(Math.round((sel - today) / 86400000));
    });
});
