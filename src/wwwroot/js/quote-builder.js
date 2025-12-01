/**
 * Quote Builder JavaScript
 * Extracted from Quotes views inline scripts
 */

// ===== QUOTE BUILDER INITIALIZATION WITH DYNAMIC IDS =====

var _ids = {
    rateCardList: 'rate-card-list',
    quoteBuilderState: 'quote-builder-state',
    quotePreview: 'quote-preview',
    selectedCount: 'selected-count',
    pdfReferenceNumber: 'pdf-reference-number',
    validityHint: 'validity-hint',
    inputValidUntil: 'input-valid-until',
    travelDateInputs: 'travel-date-inputs',
    inputTravelStart: 'input-travel-start',
    inputTravelEnd: 'input-travel-end',
    travelDateSummary: 'travel-date-summary',
    zoomDisplay: 'zoom-display',
    previewScrollArea: 'preview-scroll-area',
    autosaveIndicator: 'autosave-indicator',
    markupDisplay: 'markup-display'
};

function initQuoteBuilderWithIds(ids) {
    if (ids) {
        Object.assign(_ids, ids);
    }
    initQuoteBuilder(window.quoteId);
}

// Sync checkbox state using provided IDs
function syncCheckboxStateWithIds(ids) {
    var rateCardList = document.getElementById(ids.rateCardList);
    var swapState = document.getElementById(ids.quoteBuilderState);
    var stateRateCards = swapState ? swapState.querySelector('[name="RateCardIds"]') : null;
    if (!rateCardList || !stateRateCards) return;
    
    var selectedIds = stateRateCards.value.split(',').filter(function(id) { return id; });
    var checkboxes = rateCardList.querySelectorAll('input[name="rateCard"]');
    
    checkboxes.forEach(function(checkbox) {
        var isSelected = selectedIds.indexOf(checkbox.value) !== -1;
        checkbox.checked = isSelected && !checkbox.disabled;
        
        var item = checkbox.closest('.rate-card-selector-item');
        if (item) {
            if (isSelected) {
                item.classList.add('selected');
            } else {
                item.classList.remove('selected');
            }
        }
    });
    
    var countSpan = document.getElementById(ids.selectedCount);
    if (countSpan) countSpan.textContent = selectedIds.length;
}

// Handle PDF preview button click with dynamic IDs and URL
function handlePdfPreviewClick(e, previewUrl, ids) {
    e.preventDefault();
    
    var swapState = document.getElementById(ids.quoteBuilderState);
    if (!swapState) return;
    
    var stateInputs = swapState.querySelectorAll('input[type="hidden"]');
    
    var formData = new FormData();
    var refInput = document.getElementById(ids.pdfReferenceNumber);
    if (refInput) formData.append('referenceNumber', refInput.value);
    stateInputs.forEach(function(input) {
        formData.append(input.name, input.value);
    });
    
    var tempForm = document.createElement('form');
    tempForm.method = 'POST';
    tempForm.action = previewUrl;
    tempForm.target = '_blank';
    tempForm.style.display = 'none';
    
    formData.forEach(function(value, key) {
        var input = document.createElement('input');
        input.type = 'hidden';
        input.name = key;
        input.value = value;
        tempForm.appendChild(input);
    });
    
    document.body.appendChild(tempForm);
    tempForm.submit();
    document.body.removeChild(tempForm);
}

// ===== RATE CARD SELECTOR =====

function initRateCardSelector() {
    var list = document.querySelector('.rate-card-selector-list');
    if (!list) return;
    
    list.addEventListener('change', function(e) {
        if (e.target.type !== 'checkbox') return;
        
        // Update count display
        var count = list.querySelectorAll('input[type="checkbox"]:checked').length;
        var countSpan = document.getElementById('selected-count');
        if (countSpan) countSpan.textContent = count;
        
        // Update visual selection state on the item
        var item = e.target.closest('.rate-card-selector-item');
        if (item) {
            if (e.target.checked) {
                item.classList.add('selected');
            } else {
                item.classList.remove('selected');
            }
        }
    });
}

// Bulk select by inventory type
function bulkSelectType(type) {
    var list = document.querySelector('.rate-card-selector-list');
    if (!list) return;
    
    var items = list.querySelectorAll('.rate-card-selector-item[data-type="' + type + '"]:not(.inactive)');
    var checkboxes = [];
    var anyUnchecked = false;
    
    items.forEach(function(item) {
        var checkbox = item.querySelector('input[type="checkbox"]');
        if (checkbox && !checkbox.disabled) {
            checkboxes.push(checkbox);
            if (!checkbox.checked) anyUnchecked = true;
        }
    });
    
    // If any unchecked, check all. Otherwise uncheck all (toggle behavior)
    var newState = anyUnchecked;
    
    checkboxes.forEach(function(checkbox) {
        if (checkbox.checked !== newState) {
            checkbox.checked = newState;
            // Trigger change event
            checkbox.dispatchEvent(new Event('change', { bubbles: true }));
        }
    });
}

// ===== SELECTED RATE CARDS - DRAG & DROP SORTING =====

function initSortableItems() {
    var sortable = document.getElementById('selected-items-sortable');
    if (!sortable) return;
    
    var draggedItem = null;
    var placeholder = null;
    
    // Create placeholder element
    function createPlaceholder() {
        var el = document.createElement('div');
        el.className = 'selected-item-placeholder';
        return el;
    }
    
    // Get all sortable items
    function getItems() {
        return sortable.querySelectorAll('.selected-item');
    }
    
    // Update hidden state with new order
    function updateOrder() {
        var items = getItems();
        var ids = [];
        items.forEach(function(item) {
            ids.push(item.dataset.id);
        });
        
        var stateInput = document.querySelector('#quote-builder-state [name="RateCardIds"]');
        if (stateInput) {
            stateInput.value = ids.join(',');
        }
        
        // Trigger preview refresh
        htmx.trigger('#quote-preview', 'configChanged');
    }
    
    // Drag start
    sortable.addEventListener('dragstart', function(e) {
        if (!e.target.classList.contains('selected-item')) return;
        
        draggedItem = e.target;
        placeholder = createPlaceholder();
        placeholder.style.height = draggedItem.offsetHeight + 'px';
        
        // Delay adding dragging class for smooth animation
        requestAnimationFrame(function() {
            draggedItem.classList.add('dragging');
        });
        
        e.dataTransfer.effectAllowed = 'move';
        e.dataTransfer.setData('text/plain', ''); // Required for Firefox
    });
    
    // Drag over
    sortable.addEventListener('dragover', function(e) {
        e.preventDefault();
        e.dataTransfer.dropEffect = 'move';
        
        var target = e.target.closest('.selected-item');
        if (!target || target === draggedItem) return;
        
        var rect = target.getBoundingClientRect();
        var midY = rect.top + rect.height / 2;
        
        if (e.clientY < midY) {
            target.parentNode.insertBefore(placeholder, target);
        } else {
            target.parentNode.insertBefore(placeholder, target.nextSibling);
        }
    });
    
    // Drag end
    sortable.addEventListener('dragend', function(e) {
        if (!draggedItem) return;
        
        draggedItem.classList.remove('dragging');
        
        // Replace placeholder with dragged item
        if (placeholder && placeholder.parentNode) {
            placeholder.parentNode.insertBefore(draggedItem, placeholder);
            placeholder.remove();
        }
        
        // Update order in state
        updateOrder();
        
        // Add a nice animation
        draggedItem.classList.add('just-dropped');
        setTimeout(function() {
            draggedItem.classList.remove('just-dropped');
        }, 300);
        
        draggedItem = null;
        placeholder = null;
    });
}

// ===== QUOTE BUILDER MAIN =====

// Global state variables
var currentZoom = 1;
var autoSaveInterval = null;
var lastStateHash = '';
var autoSaveDelay = 60000; // 60 seconds
var quoteId = null;

// Use getter functions to always get fresh DOM references
function getRateCardList() { return document.getElementById('rate-card-list'); }
function getSwapState() { return document.getElementById('quote-builder-state'); }
function getStateRateCards() { 
    var state = getSwapState();
    return state ? state.querySelector('[name="RateCardIds"]') : null;
}
function getPreviewContainer() { return document.getElementById('quote-preview'); }

// Sync checkbox state with hidden field
function syncCheckboxState() {
    var rateCardList = getRateCardList();
    var stateRateCards = getStateRateCards();
    if (!rateCardList || !stateRateCards) return;
    
    var selectedIds = stateRateCards.value.split(',').filter(function(id) { return id; });
    var checkboxes = rateCardList.querySelectorAll('input[name="rateCard"]');
    
    checkboxes.forEach(function(checkbox) {
        var isSelected = selectedIds.indexOf(checkbox.value) !== -1;
        checkbox.checked = isSelected && !checkbox.disabled;
        
        var item = checkbox.closest('.rate-card-selector-item');
        if (item) {
            if (isSelected) {
                item.classList.add('selected');
            } else {
                item.classList.remove('selected');
            }
        }
    });
    
    // Update count
    var countSpan = document.getElementById('selected-count');
    if (countSpan) countSpan.textContent = selectedIds.length;
}

// Initialize quote builder checkbox handling
function initQuoteBuilder(initialQuoteId) {
    quoteId = initialQuoteId;
    
    // Update hidden state when rate card checkboxes change
    document.addEventListener('change', function(e) {
        var rateCardList = getRateCardList();
        if (!rateCardList || !rateCardList.contains(e.target)) return;
        if (e.target.type !== 'checkbox' || e.target.name !== 'rateCard') return;
        
        // Get current IDs from state to maintain order
        var stateRateCards = getStateRateCards();
        var currentIds = stateRateCards ? stateRateCards.value.split(',').filter(Boolean) : [];
        var changedId = e.target.value;
        
        if (e.target.checked) {
            // Add to the end (append)
            if (currentIds.indexOf(changedId) === -1) {
                currentIds.push(changedId);
            }
        } else {
            // Remove from list
            currentIds = currentIds.filter(function(id) { return id !== changedId; });
        }
        
        if (stateRateCards) stateRateCards.value = currentIds.join(',');
        
        // Update the footer count display
        var countSpan = document.getElementById('selected-count');
        if (countSpan) countSpan.textContent = currentIds.length;
        
        // Trigger preview refresh
        var previewContainer = getPreviewContainer();
        if (previewContainer) htmx.trigger(previewContainer, 'rateCardsChanged');
        
        // Trigger selected items panel refresh
        htmx.trigger(document.body, 'quote-selection-changed');
    });
    
    // Listen for quote.created event to update quoteId after first save
    document.body.addEventListener('quote.created', function(e) {
        var detail = e.detail;
        if (detail && detail.quoteId) {
            // Update the global quoteId for auto-save
            quoteId = detail.quoteId;
            
            // Update the form's hx-vals attribute
            var form = document.getElementById('quote-config-form');
            if (form) {
                form.setAttribute('hx-vals', JSON.stringify({
                    quoteId: detail.quoteId,
                    referenceNumber: detail.referenceNumber || ''
                }));
                // Re-process the form so HTMX picks up the new hx-vals
                htmx.process(form);
            }
            
            // Update the reference number display
            if (detail.referenceNumber) {
                var refDisplay = document.querySelector('.clickable-copy');
                if (refDisplay) {
                    refDisplay.textContent = detail.referenceNumber + ' ';
                    var copyIcon = document.createElement('span');
                    copyIcon.className = 'copy-icon';
                    copyIcon.textContent = '📋';
                    refDisplay.appendChild(copyIcon);
                }
                var refInput = document.getElementById('pdf-reference-number');
                if (refInput) refInput.value = detail.referenceNumber;
            }
            
            console.log('Quote created, quoteId updated to:', quoteId);
        }
    });
    
    // Start auto-save
    startAutoSave();
}

// Handle PDF preview button
function handlePdfPreviewClick(e, previewUrl) {
    e.preventDefault();
    
    var swapState = getSwapState();
    if (!swapState) return;
    
    var stateInputs = swapState.querySelectorAll('input[type="hidden"]');
    
    // Build form data
    var formData = new FormData();
    var refInput = document.getElementById('pdf-reference-number');
    if (refInput) formData.append('referenceNumber', refInput.value);
    stateInputs.forEach(function(input) {
        formData.append(input.name, input.value);
    });
    
    // Create a hidden form submission to avoid page state issues
    var tempForm = document.createElement('form');
    tempForm.method = 'POST';
    tempForm.action = previewUrl;
    tempForm.target = '_blank';
    tempForm.style.display = 'none';
    
    formData.forEach(function(value, key) {
        var input = document.createElement('input');
        input.type = 'hidden';
        input.name = key;
        input.value = value;
        tempForm.appendChild(input);
    });
    
    document.body.appendChild(tempForm);
    tempForm.submit();
    document.body.removeChild(tempForm);
}

// ===== VALIDITY DATE FUNCTIONS =====

function setValidityDays(days) {
    var date = new Date();
    date.setDate(date.getDate() + days);
    var dateStr = date.toISOString().split('T')[0];
    
    var inputEl = document.getElementById('input-valid-until');
    if (inputEl) inputEl.value = dateStr;
    
    var hiddenInput = document.querySelector('#quote-builder-state [name="ValidUntil"]');
    if (hiddenInput) hiddenInput.value = dateStr;
    
    updateValidityHint(days);
    htmx.trigger('#quote-preview', 'configChanged');
}

function clearValidity() {
    var inputEl = document.getElementById('input-valid-until');
    if (inputEl) inputEl.value = '';
    
    var hiddenInput = document.querySelector('#quote-builder-state [name="ValidUntil"]');
    if (hiddenInput) hiddenInput.value = '';
    
    var hintEl = document.getElementById('validity-hint');
    if (hintEl) hintEl.innerHTML = '<span class="hint-none">No expiration set</span>';
    
    htmx.trigger('#quote-preview', 'configChanged');
}

function updateValidityHint(daysLeft) {
    var hintEl = document.getElementById('validity-hint');
    if (!hintEl) return;
    
    if (daysLeft > 0) {
        hintEl.innerHTML = '<span class="hint-valid">✓ Valid for ' + daysLeft + ' day' + (daysLeft !== 1 ? 's' : '') + '</span>';
    } else if (daysLeft === 0) {
        hintEl.innerHTML = '<span class="hint-expiring">⚠ Expires today!</span>';
    } else {
        hintEl.innerHTML = '<span class="hint-expired">✗ Expired ' + Math.abs(daysLeft) + ' day' + (Math.abs(daysLeft) !== 1 ? 's' : '') + ' ago</span>';
    }
}

// ===== TRAVEL DATE FUNCTIONS =====

function toggleTravelDateInputs(enabled) {
    var container = document.getElementById('travel-date-inputs');
    if (container) {
        if (enabled) {
            container.classList.remove('collapsed');
        } else {
            container.classList.add('collapsed');
        }
    }
}

function updateTravelDateHint() {
    var startInput = document.getElementById('input-travel-start');
    var endInput = document.getElementById('input-travel-end');
    var summaryEl = document.getElementById('travel-date-summary');
    
    if (!startInput || !endInput || !summaryEl) return;
    
    var startDate = startInput.value ? new Date(startInput.value) : null;
    var endDate = endInput.value ? new Date(endInput.value) : null;
    
    if (startDate && endDate && startDate < endDate) {
        var nights = Math.round((endDate - startDate) / (1000 * 60 * 60 * 24));
        summaryEl.innerHTML = '<span class="travel-nights">🌙 ' + nights + ' night' + (nights !== 1 ? 's' : '') + '</span>';
    } else if (startDate && endDate && startDate >= endDate) {
        summaryEl.innerHTML = '<span class="travel-error">⚠ End date must be after start date</span>';
    } else {
        summaryEl.innerHTML = '';
    }
}

// ===== PREVIEW ZOOM FUNCTIONS =====

function setPreviewZoom(value) {
    var container = document.getElementById('quote-preview');
    var scrollArea = document.getElementById('preview-scroll-area');
    var display = document.getElementById('zoom-display');
    
    if (!container || !scrollArea) return;
    
    if (value === 'fit') {
        var paperWidth = 210; // A4 width in mm
        var paperWidthPx = paperWidth * 3.7795275591;
        var availableWidth = scrollArea.clientWidth - 48;
        var fitZoom = availableWidth / paperWidthPx;
        fitZoom = Math.round(fitZoom * 100) / 100;
        value = Math.max(0.25, Math.min(fitZoom, 2));
    } else {
        value = parseFloat(value);
    }
    
    value = Math.max(0.25, Math.min(2, value));
    currentZoom = value;
    
    container.style.transform = 'scale(' + value + ')';
    container.dataset.zoom = value;
    
    if (display) {
        display.textContent = Math.round(value * 100) + '%';
    }
    
    setTimeout(updatePageBreakIndicators, 150);
}

function adjustZoom(delta) {
    var newZoom = currentZoom + delta;
    setPreviewZoom(newZoom);
}

// Handle keyboard zoom shortcuts
document.addEventListener('keydown', function(e) {
    if (e.target.tagName === 'INPUT' || e.target.tagName === 'TEXTAREA' || e.target.tagName === 'SELECT') {
        return;
    }
    
    if ((e.ctrlKey || e.metaKey) && !e.shiftKey && !e.altKey) {
        if (e.key === '=' || e.key === '+') {
            e.preventDefault();
            adjustZoom(0.25);
        } else if (e.key === '-') {
            e.preventDefault();
            adjustZoom(-0.25);
        } else if (e.key === '0') {
            e.preventDefault();
            setPreviewZoom(1);
        }
    }
});

// ===== COLLAPSIBLE SECTIONS =====

function toggleSection(titleElement) {
    var section = titleElement.closest('.config-section');
    if (!section) return;
    
    section.classList.toggle('collapsed');
    saveCollapseState();
}

function saveCollapseState() {
    var sections = document.querySelectorAll('.config-section.collapsible');
    var state = {};
    sections.forEach(function(section, index) {
        var title = section.querySelector('.config-section-title');
        var key = title ? title.textContent.trim() : 'section-' + index;
        state[key] = section.classList.contains('collapsed');
    });
    localStorage.setItem('quoteBuilderCollapseState', JSON.stringify(state));
}

function restoreCollapseState() {
    var savedState = localStorage.getItem('quoteBuilderCollapseState');
    if (!savedState) return;
    
    try {
        var state = JSON.parse(savedState);
        var sections = document.querySelectorAll('.config-section.collapsible');
        sections.forEach(function(section, index) {
            var title = section.querySelector('.config-section-title');
            var key = title ? title.textContent.trim() : 'section-' + index;
            if (state[key] !== undefined) {
                if (state[key]) {
                    section.classList.add('collapsed');
                } else {
                    section.classList.remove('collapsed');
                }
            }
        });
    } catch (e) {
        // Ignore parse errors
    }
}

// ===== AUTO-SAVE DRAFT =====

function getStateHash() {
    var swapState = getSwapState();
    if (!swapState) return '';
    
    var inputs = swapState.querySelectorAll('input[type="hidden"]');
    var values = [];
    inputs.forEach(function(input) {
        values.push(input.name + '=' + input.value);
    });
    return values.sort().join('&');
}

function showAutoSaveIndicator(saving) {
    var indicator = document.getElementById('autosave-indicator');
    if (!indicator) return;
    
    indicator.style.display = 'inline-flex';
    var savingEl = indicator.querySelector('.autosave-saving');
    var savedEl = indicator.querySelector('.autosave-saved');
    
    if (savingEl) savingEl.style.display = saving ? 'inline' : 'none';
    if (savedEl) savedEl.style.display = saving ? 'none' : 'inline';
    
    if (!saving) {
        setTimeout(function() {
            indicator.style.display = 'none';
        }, 3000);
    }
}

function performAutoSave(autoSaveUrl) {
    var currentHash = getStateHash();
    
    if (currentHash === lastStateHash) return;
    
    var clientName = document.getElementById('input-client-name');
    if (!clientName || !clientName.value.trim()) return;
    
    lastStateHash = currentHash;
    showAutoSaveIndicator(true);
    
    var swapState = getSwapState();
    var refInput = document.getElementById('pdf-reference-number');
    
    var formData = new URLSearchParams();
    formData.append('quoteId', quoteId || '');
    if (refInput) formData.append('referenceNumber', refInput.value);
    
    var inputs = swapState.querySelectorAll('input[type="hidden"]');
    inputs.forEach(function(input) {
        formData.append(input.name, input.value);
    });
    
    fetch(autoSaveUrl, {
        method: 'POST',
        headers: {
            'Content-Type': 'application/x-www-form-urlencoded',
            'HX-Request': 'true'
        },
        body: formData.toString()
    })
    .then(function(response) {
        if (response.ok) return response.json();
        throw new Error('Auto-save failed');
    })
    .then(function(data) {
        showAutoSaveIndicator(false);
        if (data.quoteId && !quoteId) {
            quoteId = data.quoteId;
        }
    })
    .catch(function(error) {
        console.warn('Auto-save error:', error);
        var indicator = document.getElementById('autosave-indicator');
        if (indicator) indicator.style.display = 'none';
    });
}

function startAutoSave() {
    if (autoSaveInterval) clearInterval(autoSaveInterval);
    lastStateHash = getStateHash();
    
    // Get the auto-save URL from a data attribute if available
    var builderEl = document.querySelector('[data-autosave-url]');
    var autoSaveUrl = builderEl ? builderEl.dataset.autosaveUrl : '/Quote/AutoSave';
    
    autoSaveInterval = setInterval(function() {
        performAutoSave(autoSaveUrl);
    }, autoSaveDelay);
}

// ===== PAGE BREAK INDICATORS =====

var A4_CONTENT_HEIGHT_PX = 990;

function updatePageBreakIndicators() {
    var previewContainer = document.getElementById('quote-preview');
    var paper = previewContainer ? previewContainer.querySelector('.paper') : null;
    
    if (!paper) return;
    
    var existingIndicators = paper.querySelectorAll('.page-break-indicator');
    existingIndicators.forEach(function(el) { el.remove(); });
    
    var sections = paper.querySelectorAll('.inventory-section, .quote-notes, .pdf-footer, .rate-info');
    if (sections.length === 0) return;
    
    var pageBreaks = [];
    var currentPageEnd = A4_CONTENT_HEIGHT_PX;
    var pageNumber = 1;
    
    sections.forEach(function(section) {
        var rect = section.getBoundingClientRect();
        var paperRect = paper.getBoundingClientRect();
        
        var sectionTop = rect.top - paperRect.top;
        var sectionBottom = sectionTop + rect.height;
        
        if (sectionTop >= currentPageEnd) {
            pageBreaks.push({
                position: currentPageEnd,
                pageNumber: pageNumber + 1
            });
            pageNumber++;
            currentPageEnd += A4_CONTENT_HEIGHT_PX;
        }
        
        if (sectionBottom > currentPageEnd && rect.height < A4_CONTENT_HEIGHT_PX * 0.8) {
            pageBreaks.push({
                position: sectionTop,
                pageNumber: pageNumber + 1
            });
            pageNumber++;
            currentPageEnd = sectionTop + A4_CONTENT_HEIGHT_PX;
        }
        
        while (sectionBottom > currentPageEnd) {
            pageBreaks.push({
                position: currentPageEnd,
                pageNumber: pageNumber + 1
            });
            pageNumber++;
            currentPageEnd += A4_CONTENT_HEIGHT_PX;
        }
    });
    
    var paperHeight = paper.scrollHeight;
    while (currentPageEnd < paperHeight) {
        pageBreaks.push({
            position: currentPageEnd,
            pageNumber: pageNumber + 1
        });
        pageNumber++;
        currentPageEnd += A4_CONTENT_HEIGHT_PX;
    }
    
    var filteredBreaks = [];
    pageBreaks.forEach(function(brk) {
        var isDuplicate = filteredBreaks.some(function(existing) {
            return Math.abs(existing.position - brk.position) < 50;
        });
        if (!isDuplicate) {
            filteredBreaks.push(brk);
        }
    });
    
    filteredBreaks.forEach(function(brk, index) {
        var indicator = document.createElement('div');
        indicator.className = 'page-break-indicator';
        indicator.setAttribute('data-page', brk.pageNumber.toString());
        indicator.style.top = brk.position + 'px';
        paper.appendChild(indicator);
    });
}

// ===== HTMX EVENT HANDLERS =====

document.body.addEventListener('htmx:afterSwap', function(e) {
    if (e.detail.target.id === 'rate-card-list') {
        syncCheckboxState();
    }
    
    if (e.detail.target.id === 'selected-rate-cards-container' || e.detail.target.id === 'selected-rate-cards') {
        syncCheckboxState();
        initSortableItems();
        var previewContainer = getPreviewContainer();
        if (previewContainer) htmx.trigger(previewContainer, 'configChanged');
    }
    
    if (e.detail.target.id === 'quote-preview') {
        setTimeout(updatePageBreakIndicators, 150);
    }
});

// ===== PER-ITEM OVERRIDE FUNCTIONS =====

// Toggle the override panel visibility
function toggleItemOverride(rateCardId, button) {
    var panel = document.getElementById('item-override-panel-' + rateCardId);
    if (!panel) return;
    
    var isVisible = panel.style.display !== 'none';
    panel.style.display = isVisible ? 'none' : 'block';
    button.classList.toggle('active', !isVisible);
    
    // Load existing values when opening
    if (!isVisible) {
        loadItemOverrideValues(rateCardId);
    }
}

// Toggle markup input enabled state
function toggleOverrideMarkup(rateCardId, enabled) {
    var input = document.getElementById('override-markup-' + rateCardId);
    if (input) {
        input.disabled = !enabled;
        if (!enabled) {
            input.value = '';
            updateItemOverride(rateCardId, 'markup', null);
        }
    }
}

// Load existing override values into the panel inputs
function loadItemOverrideValues(rateCardId) {
    var overrides = getItemOverrides();
    var override = overrides[rateCardId] || {};
    
    // Markup
    var markupCheck = document.getElementById('override-markup-check-' + rateCardId);
    var markupInput = document.getElementById('override-markup-' + rateCardId);
    if (markupCheck && markupInput) {
        if (override.Markup !== undefined && override.Markup !== null) {
            markupCheck.checked = true;
            markupInput.disabled = false;
            markupInput.value = override.Markup;
        } else {
            markupCheck.checked = false;
            markupInput.disabled = true;
            markupInput.value = '';
        }
    }
    
    // Notes
    var notesInput = document.getElementById('override-notes-' + rateCardId);
    if (notesInput) {
        notesInput.value = override.Notes || '';
    }
    
    // Display Name
    var nameInput = document.getElementById('override-name-' + rateCardId);
    if (nameInput) {
        nameInput.value = override.DisplayName || '';
    }
}

// Get current item overrides from state
function getItemOverrides() {
    var stateInput = document.querySelector('#quote-builder-state [name="ItemOverrides"]');
    if (!stateInput || !stateInput.value || stateInput.value === '{}') {
        return {};
    }
    try {
        return JSON.parse(stateInput.value);
    } catch (e) {
        return {};
    }
}

// Save item overrides to state
function setItemOverrides(overrides) {
    var stateInput = document.querySelector('#quote-builder-state [name="ItemOverrides"]');
    if (stateInput) {
        stateInput.value = JSON.stringify(overrides);
    }
    htmx.trigger('#quote-preview', 'configChanged');
}

// Update a specific field in an item's override
function updateItemOverride(rateCardId, field, value) {
    var overrides = getItemOverrides();
    
    if (!overrides[rateCardId]) {
        overrides[rateCardId] = {};
    }
    
    // Map field names to proper case for C# deserialization
    var fieldMap = {
        'markup': 'Markup',
        'notes': 'Notes',
        'displayName': 'DisplayName',
        'showImage': 'ShowImage',
        'showMealPlan': 'ShowMealPlan'
    };
    
    var properField = fieldMap[field] || field;
    
    if (value === null || value === '' || value === undefined) {
        delete overrides[rateCardId][properField];
    } else {
        if (properField === 'Markup') {
            overrides[rateCardId][properField] = parseFloat(value);
        } else {
            overrides[rateCardId][properField] = value;
        }
    }
    
    // Clean up empty overrides
    if (Object.keys(overrides[rateCardId]).length === 0) {
        delete overrides[rateCardId];
    }
    
    setItemOverrides(overrides);
    
    // Update visual indicator
    updateOverrideIndicator(rateCardId, overrides[rateCardId]);
}

// Update the visual indicator on the item row
function updateOverrideIndicator(rateCardId, override) {
    var item = document.querySelector('.selected-item[data-id="' + rateCardId + '"]');
    if (!item) return;
    
    var hasOverride = override && Object.keys(override).length > 0;
    item.classList.toggle('has-override', hasOverride);
    
    // Update or create badge
    var details = item.querySelector('.item-details');
    var badge = details.querySelector('.override-badge');
    
    if (hasOverride && !badge) {
        badge = document.createElement('span');
        badge.className = 'override-badge';
        badge.textContent = '✨ Custom';
        details.appendChild(badge);
    } else if (!hasOverride && badge) {
        badge.remove();
    }
}

// Initialize on page load
document.addEventListener('DOMContentLoaded', function() {
    restoreCollapseState();
    
    // Listen for validity date changes
    var validityInput = document.getElementById('input-valid-until');
    if (validityInput) {
        validityInput.addEventListener('change', function() {
            var dateStr = this.value;
            if (!dateStr) {
                var hintEl = document.getElementById('validity-hint');
                if (hintEl) hintEl.innerHTML = '<span class="hint-none">No expiration set</span>';
                return;
            }
            
            var selectedDate = new Date(dateStr);
            var today = new Date();
            today.setHours(0, 0, 0, 0);
            selectedDate.setHours(0, 0, 0, 0);
            
            var daysLeft = Math.round((selectedDate - today) / (1000 * 60 * 60 * 24));
            updateValidityHint(daysLeft);
        });
    }
});
