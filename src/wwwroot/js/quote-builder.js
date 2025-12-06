/**
 * Quote Builder JavaScript
 * Complex client-side interactions for the quote builder
 */

// ===== GLOBAL STATE =====
var currentZoom = 1;
var autoSaveInterval = null;
var lastStateHash = '';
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
    
    checkboxes.forEach(function(cb) {
        if (cb.checked !== anyUnchecked) {
            cb.checked = anyUnchecked;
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
    
    // Handle quote.created event for new quotes
    document.body.addEventListener('quote.created', function(e) {
        if (e.detail && e.detail.quoteId) {
            quoteId = e.detail.quoteId;
            var form = document.getElementById('quote-config-form');
            if (form) {
                form.setAttribute('hx-vals', JSON.stringify({ quoteId: e.detail.quoteId, referenceNumber: e.detail.referenceNumber || '' }));
                htmx.process(form);
            }
            if (e.detail.referenceNumber) {
                var refDisplay = document.querySelector('.clickable-copy');
                if (refDisplay) refDisplay.innerHTML = e.detail.referenceNumber + ' <span class="copy-icon">📋</span>';
                var refInput = document.getElementById('pdf-reference-number');
                if (refInput) refInput.value = e.detail.referenceNumber;
            }
        }
    });
    
    startAutoSave();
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

// ===== AUTO-SAVE (uses fetch for JSON response) =====
function getStateHash() {
    var swapState = document.getElementById('quote-builder-state');
    if (!swapState) return '';
    var values = [];
    swapState.querySelectorAll('input[type="hidden"]').forEach(function(input) {
        values.push(input.name + '=' + input.value);
    });
    return values.sort().join('&');
}

function showAutoSaveIndicator(saving) {
    var indicator = document.getElementById('autosave-indicator');
    if (!indicator) return;
    indicator.style.display = 'inline-flex';
    indicator.querySelector('.autosave-saving').style.display = saving ? 'inline' : 'none';
    indicator.querySelector('.autosave-saved').style.display = saving ? 'none' : 'inline';
    if (!saving) setTimeout(function() { indicator.style.display = 'none'; }, 3000);
}

function performAutoSave(url) {
    var hash = getStateHash();
    if (hash === lastStateHash) return;
    
    var clientName = document.getElementById('input-client-name');
    if (!clientName || !clientName.value.trim()) return;
    
    lastStateHash = hash;
    showAutoSaveIndicator(true);
    
    var swapState = document.getElementById('quote-builder-state');
    var formData = new URLSearchParams();
    formData.append('quoteId', quoteId || '');
    var refInput = document.getElementById('pdf-reference-number');
    if (refInput) formData.append('referenceNumber', refInput.value);
    swapState.querySelectorAll('input[type="hidden"]').forEach(function(input) {
        formData.append(input.name, input.value);
    });
    
    fetch(url, { method: 'POST', headers: { 'Content-Type': 'application/x-www-form-urlencoded', 'HX-Request': 'true' }, body: formData.toString() })
        .then(function(r) { return r.ok ? r.json() : Promise.reject(); })
        .then(function(data) { showAutoSaveIndicator(false); if (data.quoteId && !quoteId) quoteId = data.quoteId; })
        .catch(function() { document.getElementById('autosave-indicator').style.display = 'none'; });
}

function startAutoSave() {
    if (autoSaveInterval) clearInterval(autoSaveInterval);
    lastStateHash = getStateHash();
    var url = (document.querySelector('[data-autosave-url]') || {}).dataset?.autosaveUrl || '/Quote/AutoSave';
    autoSaveInterval = setInterval(function() { performAutoSave(url); }, 60000);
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
document.body.addEventListener('htmx:afterSwap', function(e) {
    var id = e.detail.target.id;
    if (id === 'rate-card-list') syncCheckboxState();
    if (id === 'selected-rate-cards-container' || id === 'selected-rate-cards') {
        syncCheckboxState();
        initSortableItems();
        htmx.trigger('#quote-preview', 'configChanged');
    }
    if (id === 'quote-preview') setTimeout(updatePageBreakIndicators, 150);
});

// ===== PER-ITEM OVERRIDES =====
function toggleItemOverride(id, btn) {
    var panel = document.getElementById('item-override-panel-' + id);
    if (!panel) return;
    var show = panel.style.display === 'none';
    panel.style.display = show ? 'block' : 'none';
    btn.classList.toggle('active', show);
    if (show) loadItemOverrideValues(id);
}

function toggleOverrideMarkup(id, enabled) {
    var input = document.getElementById('override-markup-' + id);
    if (input) { input.disabled = !enabled; if (!enabled) { input.value = ''; updateItemOverride(id, 'markup', null); } }
}

function loadItemOverrideValues(id) {
    var o = getItemOverrides()[id] || {};
    var mc = document.getElementById('override-markup-check-' + id);
    var mi = document.getElementById('override-markup-' + id);
    if (mc && mi) { mc.checked = o.Markup != null; mi.disabled = o.Markup == null; mi.value = o.Markup || ''; }
    var ni = document.getElementById('override-notes-' + id);
    if (ni) ni.value = o.Notes || '';
    var di = document.getElementById('override-name-' + id);
    if (di) di.value = o.DisplayName || '';
}

function getItemOverrides() {
    var input = document.querySelector('#quote-builder-state [name="ItemOverrides"]');
    if (!input || !input.value || input.value === '{}') return {};
    try { return JSON.parse(input.value); } catch (e) { return {}; }
}

function setItemOverrides(overrides) {
    var input = document.querySelector('#quote-builder-state [name="ItemOverrides"]');
    if (input) input.value = JSON.stringify(overrides);
    htmx.trigger('#quote-preview', 'configChanged');
}

function updateItemOverride(id, field, value) {
    var map = { markup: 'Markup', notes: 'Notes', displayName: 'DisplayName', showImage: 'ShowImage', showMealPlan: 'ShowMealPlan' };
    var overrides = getItemOverrides();
    if (!overrides[id]) overrides[id] = {};
    var key = map[field] || field;
    if (value == null || value === '') delete overrides[id][key];
    else overrides[id][key] = key === 'Markup' ? parseFloat(value) : value;
    if (!Object.keys(overrides[id]).length) delete overrides[id];
    setItemOverrides(overrides);
    updateOverrideIndicator(id, overrides[id]);
}

function updateOverrideIndicator(id, o) {
    var item = document.querySelector('.selected-item[data-id="' + id + '"]');
    if (!item) return;
    var has = o && Object.keys(o).length > 0;
    item.classList.toggle('has-override', has);
    var details = item.querySelector('.item-details');
    var badge = details.querySelector('.override-badge');
    if (has && !badge) { badge = document.createElement('span'); badge.className = 'override-badge'; badge.textContent = '✨ Custom'; details.appendChild(badge); }
    else if (!has && badge) badge.remove();
}

// ===== INIT =====
document.addEventListener('DOMContentLoaded', function() {
    restoreCollapseState();
    var vi = document.getElementById('input-valid-until');
    if (vi) vi.addEventListener('change', function() {
        if (!this.value) { var h = document.getElementById('validity-hint'); if (h) h.innerHTML = '<span class="hint-none">No expiration set</span>'; return; }
        var sel = new Date(this.value), today = new Date();
        sel.setHours(0,0,0,0); today.setHours(0,0,0,0);
        updateValidityHint(Math.round((sel - today) / 86400000));
    });
});
