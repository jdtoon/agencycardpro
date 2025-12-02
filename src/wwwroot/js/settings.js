/**
 * Settings Module JavaScript
 * Extracted from Settings views inline scripts
 */

// ===== USER MODAL - PERMISSION TOGGLE =====

function togglePermissions(checkbox) {
    const section = document.getElementById('permissions-section');
    if (section) {
        if (checkbox.checked) {
            section.classList.add('hidden');
        } else {
            section.classList.remove('hidden');
        }
    }
}

// ===== DESTINATION MODAL - COUNTRY SEARCH =====

function initCountrySearch() {
    const searchInput = document.getElementById('country-search');
    const resultsDiv = document.getElementById('country-results');
    const codeInput = document.getElementById('country-code');
    const nameInput = document.getElementById('country-name');
    const regionInput = document.getElementById('country-region');
    
    if (!searchInput || !resultsDiv) return;
    
    let debounceTimer;

    searchInput.addEventListener('input', function() {
        clearTimeout(debounceTimer);
        debounceTimer = setTimeout(() => searchCountries(this.value), 200);
    });

    searchInput.addEventListener('focus', function() {
        if (this.value.length === 0) {
            searchCountries(''); // Show popular countries
        }
    });

    document.addEventListener('click', function(e) {
        if (!e.target.closest('.country-search-container')) {
            resultsDiv.style.display = 'none';
        }
    });

    async function searchCountries(query) {
        try {
            const response = await fetch(`/Settings/SearchCountries?q=${encodeURIComponent(query)}`);
            const countries = await response.json();
            
            if (countries.length === 0) {
                resultsDiv.innerHTML = '<div class="country-item" style="color: #6b7280;">No countries found</div>';
            } else {
                resultsDiv.innerHTML = countries.map(c => `
                    <div class="country-item" onclick="selectCountry('${c.code}', '${escapeHtml(c.name)}', '${escapeHtml(c.region)}', '${c.flagEmoji}')">
                        <span class="country-flag">${c.flagEmoji}</span>
                        <div class="country-details">
                            <div class="country-name">${escapeHtml(c.name)}</div>
                            <div class="country-region">${escapeHtml(c.region)} ${c.subregion ? '• ' + escapeHtml(c.subregion) : ''}</div>
                        </div>
                        <span class="country-code">${c.code}</span>
                    </div>
                `).join('');
            }
            resultsDiv.style.display = 'block';
        } catch (err) {
            console.error('Error searching countries:', err);
        }
    }
}

function selectCountry(code, name, region, flag) {
    const searchInput = document.getElementById('country-search');
    const codeInput = document.getElementById('country-code');
    const nameInput = document.getElementById('country-name');
    const regionInput = document.getElementById('country-region');
    const resultsDiv = document.getElementById('country-results');
    
    if (searchInput) searchInput.value = name;
    if (codeInput) codeInput.value = code;
    if (nameInput) nameInput.value = name;
    if (regionInput) regionInput.value = region;
    if (resultsDiv) resultsDiv.style.display = 'none';
    
    // Update the info display
    const infoEl = document.getElementById('selected-country-info');
    if (infoEl) {
        infoEl.textContent = `${region} • ${code}`;
    } else if (searchInput) {
        const parent = searchInput.closest('.form-group');
        const existingMuted = parent.querySelector('.text-muted');
        if (existingMuted) {
            existingMuted.innerHTML = `<span id="selected-country-info">${region} • ${code}</span>`;
        } else {
            const muted = document.createElement('div');
            muted.className = 'text-muted';
            muted.style.cssText = 'font-size: 0.85em; margin-top: 4px;';
            muted.innerHTML = `<span id="selected-country-info">${flag} ${region} • ${code}</span>`;
            parent.appendChild(muted);
        }
    }
}

function escapeHtml(text) {
    const div = document.createElement('div');
    div.textContent = text || '';
    return div.innerHTML;
}

// ===== AGENCY SETTINGS - QUOTE NUMBERING PREVIEW =====

/**
 * Initialize quote numbering live preview
 */
function initQuoteNumberingPreview() {
    const prefixInput = document.getElementById('quote-prefix-input');
    const formatInput = document.getElementById('quote-format-input');
    const seqInput = document.getElementById('quote-seq-input');
    const preview = document.getElementById('quote-number-preview');
    
    if (!prefixInput || !formatInput || !seqInput || !preview) return;
    
    function updatePreview() {
        const prefix = prefixInput.value || 'QT';
        const format = formatInput.value || '{PREFIX}-{YEAR}-{SEQ:4}';
        const seq = parseInt(seqInput.value) || 1;
        const year = new Date().getFullYear();
        const year2 = year.toString().slice(-2);
        const month = String(new Date().getMonth() + 1).padStart(2, '0');
        
        let result = format
            .replace('{PREFIX}', prefix)
            .replace('{YEAR}', year)
            .replace('{YEAR2}', year2)
            .replace('{MONTH}', month);
        
        // Handle {SEQ:N}
        const seqMatch = result.match(/\{SEQ:(\d+)\}/);
        if (seqMatch) {
            const padding = parseInt(seqMatch[1]);
            result = result.replace(/\{SEQ:\d+\}/, String(seq).padStart(padding, '0'));
        }
        
        preview.textContent = result;
    }
    
    prefixInput.addEventListener('input', updatePreview);
    formatInput.addEventListener('input', updatePreview);
    seqInput.addEventListener('input', updatePreview);
}

// ===== AGENCY SETTINGS - COLOR PREVIEW =====

/**
 * Initialize branding colors live preview
 */
function initColorPreview() {
    const primaryPicker = document.getElementById('primary-color-picker');
    const primaryText = document.getElementById('primary-color-text');
    const secondaryPicker = document.getElementById('secondary-color-picker');
    const secondaryText = document.getElementById('secondary-color-text');
    const primarySwatch = document.getElementById('preview-primary');
    const secondarySwatch = document.getElementById('preview-secondary');
    
    if (!primaryPicker || !secondaryPicker) return;
    
    function updatePrimaryPreview() {
        const color = primaryPicker.value || primaryText?.value;
        if (primarySwatch && color) primarySwatch.style.background = color;
    }
    
    function updateSecondaryPreview() {
        const color = secondaryPicker.value || secondaryText?.value;
        if (secondarySwatch && color) secondarySwatch.style.background = color;
    }
    
    primaryPicker.addEventListener('input', updatePrimaryPreview);
    if (primaryText) primaryText.addEventListener('input', updatePrimaryPreview);
    secondaryPicker.addEventListener('input', updateSecondaryPreview);
    if (secondaryText) secondaryText.addEventListener('input', updateSecondaryPreview);
}

// ===== AUDIT MODULE =====

/**
 * Switch between audit tabs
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
 */
function showAuditDetail(id, detailUrl) {
    htmx.ajax('GET', detailUrl + '/' + id, {
        target: '#audit-detail-content',
        swap: 'innerHTML'
    }).then(function() {
        document.getElementById('audit-detail-modal').style.display = 'flex';
    });
}

/**
 * Close audit modal
 */
function closeAuditModal() {
    const modal = document.getElementById('audit-detail-modal');
    if (modal) modal.style.display = 'none';
}

// Initialize settings components when they're loaded via HTMX
document.addEventListener('htmx:afterSwap', function(e) {
    // Check if agency settings were loaded
    if (e.detail.target.querySelector('#quote-prefix-input')) {
        initQuoteNumberingPreview();
    }
    if (e.detail.target.querySelector('#primary-color-picker')) {
        initColorPreview();
    }
    // Check if audit modal was loaded
    if (e.detail.target.querySelector('#audit-detail-modal')) {
        // Setup escape key handler
        document.addEventListener('keydown', function handler(evt) {
            if (evt.key === 'Escape') {
                closeAuditModal();
            }
        });
        // Setup overlay click handler
        document.getElementById('audit-detail-modal')?.addEventListener('click', function(evt) {
            if (evt.target === this) {
                closeAuditModal();
            }
        });
    }
});

