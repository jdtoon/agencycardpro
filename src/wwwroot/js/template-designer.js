/**
 * Template Designer JavaScript
 * Handles drag-and-drop, block selection, and template saving
 */

(function() {
    'use strict';
    
    // Template state
    let templateDefinition = {};
    let selectedBlock = null;
    
    // Initialize when DOM is ready
    document.addEventListener('DOMContentLoaded', function() {
        // Load initial definition from hidden input
        const defInput = document.getElementById('template-definition');
        if (defInput && defInput.value) {
            try {
                templateDefinition = JSON.parse(defInput.value);
            } catch (e) {
                console.error('Failed to parse template definition:', e);
                templateDefinition = getDefaultDefinition();
            }
        }
        
        initDragAndDrop();
        initBlockSelection();
        initTabSwitching();
    });
    
    // Default template definition
    function getDefaultDefinition() {
        return {
            pageSettings: {
                size: 'A4',
                orientation: 'portrait',
                margins: { top: 15, bottom: 20, left: 15, right: 15 }
            },
            header: { blocks: [] },
            body: { blocks: [] },
            footer: { blocks: [] },
            styles: {
                primaryColor: '#2563EB',
                secondaryColor: '#10B981',
                fontFamily: 'Segoe UI, Tahoma, Geneva, Verdana, sans-serif',
                fontSize: 11,
                headerStyle: 'modern',
                tableStyle: 'grid',
                cardStyle: 'shadow'
            }
        };
    }
    
    // Initialize drag and drop
    function initDragAndDrop() {
        // Block palette items
        document.querySelectorAll('.block-item[draggable="true"]').forEach(item => {
            item.addEventListener('dragstart', handleDragStart);
            item.addEventListener('dragend', handleDragEnd);
        });
        
        // Drop zones
        document.querySelectorAll('.drop-zone').forEach(zone => {
            zone.addEventListener('dragover', handleDragOver);
            zone.addEventListener('dragleave', handleDragLeave);
            zone.addEventListener('drop', handleDrop);
        });
        
        // Canvas blocks (for reordering)
        document.querySelectorAll('.canvas-block').forEach(block => {
            block.setAttribute('draggable', 'true');
            block.addEventListener('dragstart', handleBlockDragStart);
            block.addEventListener('dragend', handleDragEnd);
        });
    }
    
    function handleDragStart(e) {
        e.dataTransfer.setData('text/plain', e.target.dataset.blockType);
        e.dataTransfer.effectAllowed = 'copy';
        e.target.classList.add('dragging');
    }
    
    function handleBlockDragStart(e) {
        e.dataTransfer.setData('text/plain', e.target.dataset.blockType);
        e.dataTransfer.setData('application/json', JSON.stringify({
            isExisting: true,
            section: e.target.closest('.drop-zone').dataset.section,
            index: Array.from(e.target.parentNode.children).indexOf(e.target)
        }));
        e.dataTransfer.effectAllowed = 'move';
        e.target.classList.add('dragging');
    }
    
    function handleDragEnd(e) {
        e.target.classList.remove('dragging');
        document.querySelectorAll('.drop-zone').forEach(zone => {
            zone.classList.remove('drag-over');
        });
    }
    
    function handleDragOver(e) {
        e.preventDefault();
        e.dataTransfer.dropEffect = 'copy';
        e.currentTarget.classList.add('drag-over');
    }
    
    function handleDragLeave(e) {
        e.currentTarget.classList.remove('drag-over');
    }
    
    function handleDrop(e) {
        e.preventDefault();
        e.currentTarget.classList.remove('drag-over');
        
        const blockType = e.dataTransfer.getData('text/plain');
        const section = e.currentTarget.dataset.section;
        
        // Check if this is moving an existing block
        let existingData = null;
        try {
            existingData = JSON.parse(e.dataTransfer.getData('application/json'));
        } catch (ex) { /* New block from palette */ }
        
        if (existingData && existingData.isExisting) {
            // Moving existing block - remove from old position
            removeBlockFromDefinition(existingData.section, existingData.index);
        }
        
        // Add new block to section
        addBlockToSection(section, blockType);
        
        // Update the canvas
        renderSection(section);
        
        // Reinitialize drag and drop for new elements
        initDragAndDrop();
    }
    
    function addBlockToSection(section, blockType) {
        const block = createBlockDefinition(blockType);
        
        if (!templateDefinition[section]) {
            templateDefinition[section] = { blocks: [] };
        }
        if (!templateDefinition[section].blocks) {
            templateDefinition[section].blocks = [];
        }
        
        templateDefinition[section].blocks.push(block);
    }
    
    function removeBlockFromDefinition(section, index) {
        if (templateDefinition[section] && templateDefinition[section].blocks) {
            templateDefinition[section].blocks.splice(index, 1);
        }
    }
    
    function createBlockDefinition(type) {
        const defaults = {
            logo: { type: 'logo', position: 'left', settings: { maxHeight: 50 } },
            text: { type: 'text', position: 'left', content: '{{AgencyName}}' },
            quoteInfo: { type: 'quoteInfo', position: 'right' },
            clientInfo: { type: 'clientInfo', position: 'full' },
            inventoryTable: { type: 'inventoryTable', position: 'full' },
            inventoryCards: { type: 'inventoryCards', position: 'full' },
            inventoryList: { type: 'inventoryList', position: 'full' },
            notes: { type: 'notes', position: 'full', showWhen: 'hasNotes' },
            divider: { type: 'divider', position: 'full' },
            spacer: { type: 'spacer', position: 'full', settings: { height: 20 } },
            pageNumber: { type: 'pageNumber', position: 'center' }
        };
        
        return { ...defaults[type] } || { type, position: 'full' };
    }
    
    function renderSection(section) {
        const container = document.querySelector(`.drop-zone[data-section="${section}"]`);
        if (!container) return;
        
        const blocks = templateDefinition[section]?.blocks || [];
        
        container.innerHTML = blocks.map((block, index) => `
            <div class="canvas-block ${block.position}" data-block-type="${block.type}" data-index="${index}" draggable="true">
                <span class="block-handle">⋮⋮</span>
                <span class="block-type-label">${getBlockLabel(block.type)}</span>
                ${block.content ? `<span class="block-preview">${block.content}</span>` : ''}
                <button class="block-remove" onclick="removeBlock(this)">✕</button>
            </div>
        `).join('');
    }
    
    function getBlockLabel(type) {
        const labels = {
            logo: '🖼️ Logo',
            text: '📝 Text',
            quoteInfo: '📋 Quote Info',
            clientInfo: '👤 Client Info',
            inventoryTable: '📊 Rate Table',
            inventoryCards: '🃏 Rate Cards',
            inventoryList: '📃 Rate List',
            notes: '📝 Notes',
            divider: '➖ Divider',
            spacer: '↕️ Spacer',
            pageNumber: '#️⃣ Page #'
        };
        return labels[type] || type;
    }
    
    // Block selection
    function initBlockSelection() {
        document.querySelectorAll('.canvas-block').forEach(block => {
            block.addEventListener('click', function(e) {
                if (e.target.classList.contains('block-remove')) return;
                selectBlock(this);
            });
        });
    }
    
    function selectBlock(blockElement) {
        // Deselect previous
        document.querySelectorAll('.canvas-block.selected').forEach(b => {
            b.classList.remove('selected');
        });
        
        // Select new
        blockElement.classList.add('selected');
        selectedBlock = blockElement;
        
        // Show properties panel
        showBlockProperties(blockElement);
    }
    
    function showBlockProperties(blockElement) {
        const section = blockElement.closest('.drop-zone').dataset.section;
        const index = parseInt(blockElement.dataset.index);
        const block = templateDefinition[section]?.blocks?.[index];
        
        if (!block) {
            document.getElementById('block-properties').innerHTML = '<div class="no-selection"><p>Block not found</p></div>';
            return;
        }
        
        const propsHtml = `
            <div class="block-properties-form">
                <div class="form-group">
                    <label>Block Type</label>
                    <input type="text" class="form-input" value="${getBlockLabel(block.type)}" readonly>
                </div>
                <div class="form-group">
                    <label>Position</label>
                    <select class="form-input" onchange="updateBlockProperty('${section}', ${index}, 'position', this.value)">
                        <option value="left" ${block.position === 'left' ? 'selected' : ''}>Left</option>
                        <option value="center" ${block.position === 'center' ? 'selected' : ''}>Center</option>
                        <option value="right" ${block.position === 'right' ? 'selected' : ''}>Right</option>
                        <option value="full" ${block.position === 'full' ? 'selected' : ''}>Full Width</option>
                    </select>
                </div>
                ${block.type === 'text' ? `
                <div class="form-group">
                    <label>Content</label>
                    <textarea class="form-input" rows="3" onchange="updateBlockProperty('${section}', ${index}, 'content', this.value)">${block.content || ''}</textarea>
                    <span class="form-hint">Variables: {{AgencyName}}, {{ClientName}}, {{ReferenceNumber}}, {{Date}}</span>
                </div>
                ` : ''}
                ${block.type === 'spacer' ? `
                <div class="form-group">
                    <label>Height (px)</label>
                    <input type="number" class="form-input" value="${block.settings?.height || 20}" min="5" max="100"
                           onchange="updateBlockSetting('${section}', ${index}, 'height', parseInt(this.value))">
                </div>
                ` : ''}
                ${block.showWhen !== undefined ? `
                <div class="form-group">
                    <label>Show When</label>
                    <select class="form-input" onchange="updateBlockProperty('${section}', ${index}, 'showWhen', this.value)">
                        <option value="" ${!block.showWhen ? 'selected' : ''}>Always</option>
                        <option value="hasNotes" ${block.showWhen === 'hasNotes' ? 'selected' : ''}>Has Notes</option>
                        <option value="hasImages" ${block.showWhen === 'hasImages' ? 'selected' : ''}>Has Images</option>
                        <option value="hasFooter" ${block.showWhen === 'hasFooter' ? 'selected' : ''}>Has Footer</option>
                        <option value="hasLogo" ${block.showWhen === 'hasLogo' ? 'selected' : ''}>Has Logo</option>
                    </select>
                </div>
                ` : ''}
                <div class="form-group">
                    <label>CSS Class</label>
                    <input type="text" class="form-input" value="${block.cssClass || ''}" 
                           onchange="updateBlockProperty('${section}', ${index}, 'cssClass', this.value)"
                           placeholder="Optional custom class">
                </div>
            </div>
        `;
        
        document.getElementById('block-properties').innerHTML = propsHtml;
        
        // Switch to properties tab
        document.querySelectorAll('.tab-btn').forEach(btn => btn.classList.remove('active'));
        document.querySelector('.tab-btn[data-tab="properties"]').classList.add('active');
        document.querySelectorAll('.tab-content').forEach(tab => tab.classList.remove('active'));
        document.getElementById('block-properties').classList.add('active');
    }
    
    // Tab switching
    function initTabSwitching() {
        document.querySelectorAll('.tab-btn').forEach(btn => {
            btn.addEventListener('click', function() {
                const tab = this.dataset.tab;
                
                document.querySelectorAll('.tab-btn').forEach(b => b.classList.remove('active'));
                this.classList.add('active');
                
                document.querySelectorAll('.tab-content').forEach(t => t.classList.remove('active'));
                document.querySelector(`.tab-content[data-tab="${tab}"]`).classList.add('active');
            });
        });
    }
    
    // Global functions (called from HTML)
    window.removeBlock = function(buttonElement) {
        const blockElement = buttonElement.closest('.canvas-block');
        const section = blockElement.closest('.drop-zone').dataset.section;
        const index = parseInt(blockElement.dataset.index);
        
        removeBlockFromDefinition(section, index);
        renderSection(section);
        initDragAndDrop();
        
        // Clear properties panel
        document.getElementById('block-properties').innerHTML = '<div class="no-selection"><p>Select a block to edit its properties</p></div>';
    };
    
    window.updateBlockProperty = function(section, index, property, value) {
        if (templateDefinition[section]?.blocks?.[index]) {
            templateDefinition[section].blocks[index][property] = value;
            renderSection(section);
            initDragAndDrop();
        }
    };
    
    window.updateBlockSetting = function(section, index, setting, value) {
        if (templateDefinition[section]?.blocks?.[index]) {
            if (!templateDefinition[section].blocks[index].settings) {
                templateDefinition[section].blocks[index].settings = {};
            }
            templateDefinition[section].blocks[index].settings[setting] = value;
        }
    };
    
    window.updateStyle = function(property, value) {
        if (!templateDefinition.styles) {
            templateDefinition.styles = {};
        }
        templateDefinition.styles[property] = value;
    };
    
    window.updatePageSetting = function(property, value) {
        if (!templateDefinition.pageSettings) {
            templateDefinition.pageSettings = {};
        }
        templateDefinition.pageSettings[property] = value;
    };
    
    window.saveTemplate = function() {
        const templateId = document.getElementById('template-id').value;
        
        fetch(`/QuoteTemplate/SaveDefinition/${templateId}`, {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json'
            },
            body: JSON.stringify(templateDefinition)
        })
        .then(response => {
            if (response.ok) {
                // Trigger HTMX event for toast
                htmx.trigger(document.body, 'showToast', { message: 'Template saved', type: 'success' });
            } else {
                htmx.trigger(document.body, 'showToast', { message: 'Failed to save template', type: 'error' });
            }
        })
        .catch(err => {
            console.error('Save failed:', err);
            htmx.trigger(document.body, 'showToast', { message: 'Failed to save template', type: 'error' });
        });
    };
    
    window.previewTemplate = function() {
        const templateId = document.getElementById('template-id').value;
        const modal = document.getElementById('preview-modal');
        const frame = document.getElementById('preview-frame');
        
        // First save, then preview
        fetch(`/QuoteTemplate/SaveDefinition/${templateId}`, {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify(templateDefinition)
        })
        .then(() => {
            // Load preview into iframe
            fetch(`/QuoteTemplate/Preview/${templateId}`, { method: 'POST' })
                .then(response => response.text())
                .then(html => {
                    frame.srcdoc = html;
                    modal.style.display = 'block';
                });
        });
    };
    
    window.closePreview = function() {
        document.getElementById('preview-modal').style.display = 'none';
    };
    
})();
