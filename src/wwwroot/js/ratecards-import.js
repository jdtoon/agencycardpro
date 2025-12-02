/* ===== RATE CARDS MODULE JAVASCRIPT ===== */
/* Extracted from inline scripts in RateCards module views */

/* ===== DROPDOWN TOGGLES ===== */

/**
 * Toggle duplicate dropdown and close export dropdown
 * @param {Event} e - The click event
 */
function toggleDuplicateDropdown(e) {
    e.stopPropagation();
    const dropdown = document.getElementById('duplicate-dropdown');
    const exportDropdown = document.getElementById('export-dropdown');
    if (exportDropdown) exportDropdown.style.display = 'none';
    if (dropdown) dropdown.style.display = dropdown.style.display === 'none' ? 'block' : 'none';
}

/**
 * Toggle export dropdown and close duplicate dropdown
 * @param {Event} e - The click event
 */
function toggleExportDropdown(e) {
    e.stopPropagation();
    const dropdown = document.getElementById('export-dropdown');
    const duplicateDropdown = document.getElementById('duplicate-dropdown');
    if (duplicateDropdown) duplicateDropdown.style.display = 'none';
    if (dropdown) dropdown.style.display = dropdown.style.display === 'none' ? 'block' : 'none';
}

/**
 * Close all dropdowns when clicking outside
 */
function closeAllDropdowns() {
    const duplicateDropdown = document.getElementById('duplicate-dropdown');
    const exportDropdown = document.getElementById('export-dropdown');
    if (duplicateDropdown) duplicateDropdown.style.display = 'none';
    if (exportDropdown) exportDropdown.style.display = 'none';
}

// Global click handler to close dropdowns
document.addEventListener('click', function(e) {
    if (!e.target.closest('.dropdown')) {
        closeAllDropdowns();
    }
});

/* ===== FILE UPLOAD FUNCTIONS ===== */

/**
 * Handle file selection for JSON import
 * @param {HTMLInputElement} input - The file input element
 */
function handleFileSelect(input) {
    const fileInfo = document.getElementById('selected-file-info');
    const hint = document.querySelector('.file-upload-hint');
    
    if (input.files && input.files[0]) {
        fileInfo.querySelector('.file-name').textContent = input.files[0].name;
        fileInfo.style.display = 'flex';
        hint.style.display = 'none';
    }
}

/**
 * Clear file selection for JSON import
 */
function clearFileSelection() {
    const input = document.getElementById('import-file');
    const fileInfo = document.getElementById('selected-file-info');
    const hint = document.querySelector('.file-upload-hint');
    
    input.value = '';
    fileInfo.style.display = 'none';
    hint.style.display = 'block';
}

/**
 * Handle CSV file selection
 * @param {HTMLInputElement} input - The file input element
 */
function handleCsvFileSelect(input) {
    const fileInfo = document.getElementById('csv-selected-file-info');
    const hint = document.querySelector('#csv-file-drop-zone .file-upload-hint');
    
    if (input.files && input.files[0]) {
        fileInfo.querySelector('.file-name').textContent = input.files[0].name;
        fileInfo.style.display = 'flex';
        hint.style.display = 'none';
    }
}

/**
 * Clear CSV file selection
 */
function clearCsvFileSelection() {
    const input = document.getElementById('csv-import-file');
    const fileInfo = document.getElementById('csv-selected-file-info');
    const hint = document.querySelector('#csv-file-drop-zone .file-upload-hint');
    
    input.value = '';
    fileInfo.style.display = 'none';
    hint.style.display = 'block';
}

/**
 * Clear radio selection when custom input is focused
 */
function clearRadioSelection() {
    document.querySelectorAll('.date-shift-options input[type="radio"]').forEach(r => {
        r.checked = false;
    });
}

/**
 * Initialize drag and drop for file upload zones
 */
function initializeFileDropZones() {
    // JSON import drop zone
    const dropZone = document.getElementById('file-drop-zone');
    if (dropZone) {
        setupDropZone(dropZone, document.getElementById('import-file'), handleFileSelect);
    }
    
    // CSV import drop zone
    const csvDropZone = document.getElementById('csv-file-drop-zone');
    if (csvDropZone) {
        setupDropZone(csvDropZone, document.getElementById('csv-import-file'), handleCsvFileSelect);
    }
}

/**
 * Setup drop zone event listeners
 * @param {HTMLElement} dropZone - The drop zone element
 * @param {HTMLInputElement} input - The file input element
 * @param {Function} callback - The callback function when file is selected
 */
function setupDropZone(dropZone, input, callback) {
    ['dragenter', 'dragover'].forEach(eventName => {
        dropZone.addEventListener(eventName, (e) => {
            e.preventDefault();
            e.stopPropagation();
            dropZone.classList.add('dragover');
        });
    });
    
    dropZone.addEventListener('dragleave', (e) => {
        e.preventDefault();
        e.stopPropagation();
        dropZone.classList.remove('dragover');
    });
    
    dropZone.addEventListener('drop', (e) => {
        e.preventDefault();
        e.stopPropagation();
        dropZone.classList.remove('dragover');
        
        const files = e.dataTransfer.files;
        if (files.length > 0 && input) {
            input.files = files;
            callback(input);
        }
    });
}

// Initialize drop zones when modals are loaded
document.addEventListener('htmx:afterSwap', function(e) {
    // Check if we loaded a modal with file upload
    if (e.detail.target.querySelector('.file-upload-zone')) {
        initializeFileDropZones();
    }
    
    // Initialize radio button behavior for date shift modal
    const dateShiftOptions = e.detail.target.querySelector('.date-shift-options');
    if (dateShiftOptions) {
        dateShiftOptions.querySelectorAll('input[type="radio"]').forEach(r => {
            r.addEventListener('change', () => {
                const customInput = document.querySelector('input[type="number"][name="monthsToShift"]');
                if (customInput) {
                    customInput.value = '';
                }
            });
        });
    }
});
