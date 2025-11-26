function openModal() {
    document.getElementById('pdfModal').style.display = 'flex';
}

function closeModal() {
    document.getElementById('pdfModal').style.display = 'none';
}

function generatePDF() {
    const btn = document.querySelector('.modal-footer .btn-primary');
    const originalText = btn.innerText;
    
    btn.innerText = 'Generating...';
    btn.style.opacity = '0.7';
    btn.disabled = true;

    setTimeout(() => {
        btn.innerText = originalText;
        btn.style.opacity = '1';
        btn.disabled = false;
        closeModal();
        alert('PDF Generated Successfully! (This is a demo)');
    }, 1500);
}

// Close modal when clicking outside
window.onclick = function(event) {
    const modal = document.getElementById('pdfModal');
    if (event.target == modal) {
        closeModal();
    }
}
