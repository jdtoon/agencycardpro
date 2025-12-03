/* ===== SETTINGS MODULE JAVASCRIPT ===== */
/* Country search now server-driven via HTMX */

/** Select a country from the dropdown and populate hidden fields */
function selectCountry(code, name, region, flag) {
    var search = document.getElementById('country-search');
    var results = document.getElementById('country-results');
    if (search) search.value = name;
    if (results) results.innerHTML = '';
    document.getElementById('country-code').value = code;
    document.getElementById('country-name').value = name;
    document.getElementById('country-region').value = region;
    var info = document.getElementById('selected-country-info');
    if (info) info.textContent = region + ' • ' + code;
}

/** Quote numbering live preview */
function initQuoteNumberingPreview() {
    var prefix = document.getElementById('quote-prefix-input');
    var format = document.getElementById('quote-format-input');
    var seq = document.getElementById('quote-seq-input');
    var preview = document.getElementById('quote-number-preview');
    if (!prefix || !format || !seq || !preview) return;
    
    function update() {
        var p = prefix.value || 'QT';
        var f = format.value || '{PREFIX}-{YEAR}-{SEQ:4}';
        var s = parseInt(seq.value) || 1;
        var y = new Date().getFullYear();
        var result = f.replace('{PREFIX}', p).replace('{YEAR}', y).replace('{YEAR2}', String(y).slice(-2)).replace('{MONTH}', String(new Date().getMonth() + 1).padStart(2, '0'));
        var m = result.match(/\{SEQ:(\d+)\}/);
        if (m) result = result.replace(/\{SEQ:\d+\}/, String(s).padStart(parseInt(m[1]), '0'));
        preview.textContent = result;
    }
    prefix.addEventListener('input', update);
    format.addEventListener('input', update);
    seq.addEventListener('input', update);
}

/** Branding colors live preview */
function initColorPreview() {
    var pp = document.getElementById('primary-color-picker');
    var sp = document.getElementById('secondary-color-picker');
    var ps = document.getElementById('preview-primary');
    var ss = document.getElementById('preview-secondary');
    if (!pp || !sp) return;
    pp.addEventListener('input', function() { if (ps) ps.style.background = pp.value; });
    sp.addEventListener('input', function() { if (ss) ss.style.background = sp.value; });
}

