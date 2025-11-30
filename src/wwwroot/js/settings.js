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
