/* ===== RATE CARDS IMPORT JAVASCRIPT ===== */
/* File upload UI - legitimate client-side interactions */

/** Show selected file info */
function handleFileSelect(input) {
    var info = document.getElementById('selected-file-info');
    var hint = input.closest('.file-upload-zone').querySelector('.file-upload-hint');
    if (input.files && input.files[0]) {
        info.querySelector('.file-name').textContent = input.files[0].name;
        info.style.display = 'flex';
        if (hint) hint.style.display = 'none';
    }
}

/** Clear file selection */
function clearFileSelection() {
    var input = document.getElementById('import-file');
    var info = document.getElementById('selected-file-info');
    var hint = document.querySelector('#file-drop-zone .file-upload-hint');
    input.value = '';
    info.style.display = 'none';
    if (hint) hint.style.display = 'block';
}

/** Show selected CSV file info */
function handleCsvFileSelect(input) {
    var info = document.getElementById('csv-selected-file-info');
    var hint = input.closest('.file-upload-zone').querySelector('.file-upload-hint');
    if (input.files && input.files[0]) {
        info.querySelector('.file-name').textContent = input.files[0].name;
        info.style.display = 'flex';
        if (hint) hint.style.display = 'none';
    }
}

/** Clear CSV file selection */
function clearCsvFileSelection() {
    var input = document.getElementById('csv-import-file');
    var info = document.getElementById('csv-selected-file-info');
    var hint = document.querySelector('#csv-file-drop-zone .file-upload-hint');
    input.value = '';
    info.style.display = 'none';
    if (hint) hint.style.display = 'block';
}

/** Clear radio selection for custom input */
function clearRadioSelection() {
    document.querySelectorAll('.date-shift-options input[type="radio"]').forEach(function(r) { r.checked = false; });
}

/** Setup drag & drop for file upload zones */
document.addEventListener('htmx:afterSwap', function(e) {
    e.detail.target.querySelectorAll('.file-upload-zone').forEach(function(zone) {
        var input = zone.querySelector('input[type="file"]');
        zone.addEventListener('dragover', function(ev) { ev.preventDefault(); zone.classList.add('dragover'); });
        zone.addEventListener('dragleave', function(ev) { ev.preventDefault(); zone.classList.remove('dragover'); });
        zone.addEventListener('drop', function(ev) {
            ev.preventDefault();
            zone.classList.remove('dragover');
            if (ev.dataTransfer.files.length && input) {
                input.files = ev.dataTransfer.files;
                input.dispatchEvent(new Event('change'));
            }
        });
    });
});
