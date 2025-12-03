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
        initDesigner();
    });
    
    // Also reinitialize on HTMX content swap (for SPA navigation)
    document.body.addEventListener('htmx:afterSettle', function() {
        if (document.getElementById('template-definition')) {
            initDesigner();
        }
    });
    
    function initDesigner() {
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
        
        initTabSwitching();
        
        // Render all sections from the loaded definition FIRST
        ['header', 'body', 'footer'].forEach(section => renderSection(section));
        
        // THEN initialize drag/drop and selection on the rendered blocks
        initDragAndDrop();
        initBlockSelection();
    }
    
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
        // Block palette items - drag to add new blocks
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
        
        // Canvas blocks - for reordering
        document.querySelectorAll('.canvas-block').forEach(block => {
            block.setAttribute('draggable', 'true');
            block.addEventListener('dragstart', handleBlockDragStart);
            block.addEventListener('dragend', handleDragEnd);
            block.addEventListener('dragover', handleBlockDragOver);
            block.addEventListener('dragleave', handleBlockDragLeave);
        });
    }
    
    function handleDragStart(e) {
        e.dataTransfer.setData('text/plain', e.target.dataset.blockType);
        e.dataTransfer.setData('source', 'palette');
        e.dataTransfer.effectAllowed = 'copy';
        e.target.classList.add('dragging');
    }
    
    function handleBlockDragStart(e) {
        const block = e.target.closest('.canvas-block');
        e.dataTransfer.setData('text/plain', block.dataset.blockType);
        e.dataTransfer.setData('source', 'canvas');
        e.dataTransfer.setData('application/json', JSON.stringify({
            isExisting: true,
            section: block.closest('.drop-zone').dataset.section,
            index: parseInt(block.dataset.index)
        }));
        e.dataTransfer.effectAllowed = 'move';
        block.classList.add('dragging');
    }
    
    function handleDragEnd(e) {
        e.target.classList.remove('dragging');
        document.querySelectorAll('.drop-zone').forEach(zone => {
            zone.classList.remove('drag-over');
        });
        document.querySelectorAll('.canvas-block').forEach(block => {
            block.classList.remove('drag-over-before', 'drag-over-after');
        });
    }
    
    function handleDragOver(e) {
        e.preventDefault();
        e.dataTransfer.dropEffect = e.dataTransfer.getData('source') === 'canvas' ? 'move' : 'copy';
        e.currentTarget.classList.add('drag-over');
    }
    
    function handleBlockDragOver(e) {
        e.preventDefault();
        e.stopPropagation();
        
        const block = e.target.closest('.canvas-block');
        if (!block || block.classList.contains('dragging')) return;
        
        // Clear all indicators
        document.querySelectorAll('.canvas-block').forEach(b => {
            b.classList.remove('drag-over-before', 'drag-over-after');
        });
        
        // Show drop position indicator
        const rect = block.getBoundingClientRect();
        const midpoint = rect.top + rect.height / 2;
        
        if (e.clientY < midpoint) {
            block.classList.add('drag-over-before');
        } else {
            block.classList.add('drag-over-after');
        }
    }
    
    function handleBlockDragLeave(e) {
        const block = e.target.closest('.canvas-block');
        if (block && !block.contains(e.relatedTarget)) {
            block.classList.remove('drag-over-before', 'drag-over-after');
        }
    }
    
    function handleDragLeave(e) {
        if (!e.currentTarget.contains(e.relatedTarget)) {
            e.currentTarget.classList.remove('drag-over');
        }
    }
    
    function handleDrop(e) {
        e.preventDefault();
        e.currentTarget.classList.remove('drag-over');
        
        const blockType = e.dataTransfer.getData('text/plain');
        const targetSection = e.currentTarget.dataset.section;
        const source = e.dataTransfer.getData('source');
        
        // Determine drop position based on which block has the indicator
        let targetIndex = -1; // -1 means append to end
        const blocks = e.currentTarget.querySelectorAll('.canvas-block');
        
        blocks.forEach((block, idx) => {
            if (block.classList.contains('drag-over-before')) {
                targetIndex = idx;
            } else if (block.classList.contains('drag-over-after')) {
                targetIndex = idx + 1;
            }
            block.classList.remove('drag-over-before', 'drag-over-after');
        });
        
        // Check if this is moving an existing block
        let existingData = null;
        try {
            existingData = JSON.parse(e.dataTransfer.getData('application/json'));
        } catch (ex) { /* New block from palette */ }
        
        if (existingData && existingData.isExisting) {
            // Moving existing block
            const fromSection = existingData.section;
            const fromIndex = existingData.index;
            
            // Get the block data before removing
            const blockData = templateDefinition[fromSection]?.blocks?.[fromIndex];
            if (!blockData) return;
            
            // Remove from old position
            templateDefinition[fromSection].blocks.splice(fromIndex, 1);
            
            // Adjust target index if moving within same section and from earlier position
            if (fromSection === targetSection && targetIndex > fromIndex) {
                targetIndex--;
            }
            
            // Insert at new position
            if (!templateDefinition[targetSection]) {
                templateDefinition[targetSection] = { blocks: [] };
            }
            
            if (targetIndex < 0 || targetIndex >= templateDefinition[targetSection].blocks.length) {
                templateDefinition[targetSection].blocks.push(blockData);
            } else {
                templateDefinition[targetSection].blocks.splice(targetIndex, 0, blockData);
            }
            
            // Re-render affected sections
            renderSection(targetSection);
            if (fromSection !== targetSection) {
                renderSection(fromSection);
            }
        } else {
            // New block from palette
            const newBlock = createBlockDefinition(blockType);
            
            if (!templateDefinition[targetSection]) {
                templateDefinition[targetSection] = { blocks: [] };
            }
            
            if (targetIndex < 0 || targetIndex >= templateDefinition[targetSection].blocks.length) {
                templateDefinition[targetSection].blocks.push(newBlock);
            } else {
                templateDefinition[targetSection].blocks.splice(targetIndex, 0, newBlock);
            }
            
            renderSection(targetSection);
        }
        
        // Reinitialize drag and drop and selection for new elements
        initDragAndDrop();
        initBlockSelection();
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
        
        return { ...(defaults[type] || { type, position: 'full' }) };
    }
    
    function renderSection(section) {
        const container = document.querySelector(`.drop-zone[data-section="${section}"]`);
        if (!container) return;
        
        const blocks = templateDefinition[section]?.blocks || [];
        
        container.innerHTML = blocks.map((block, index) => `
            <div class="canvas-block ${block.position || ''}" 
                 data-block-type="${block.type}" 
                 data-index="${index}" 
                 data-section="${section}"
                 draggable="true">
                <span class="block-handle">⋮⋮</span>
                <span class="block-type-label">${getBlockLabel(block.type)}</span>
                ${block.content ? `<span class="block-preview">${escapeHtml(block.content)}</span>` : ''}
                <button type="button" class="block-remove" onclick="window.removeBlock(this, event)">✕</button>
            </div>
        `).join('');
    }
    
    function escapeHtml(text) {
        const div = document.createElement('div');
        div.textContent = text;
        return div.innerHTML;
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
        const section = blockElement.dataset.section || blockElement.closest('.drop-zone')?.dataset.section;
        const index = parseInt(blockElement.dataset.index);
        const block = templateDefinition[section]?.blocks?.[index];
        
        const propsPanel = document.getElementById('block-properties');
        if (!propsPanel) return;
        
        if (!block) {
            propsPanel.innerHTML = '<div class="no-selection"><p>Block not found</p></div>';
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
                    <select class="form-input" onchange="window.updateBlockProperty('${section}', ${index}, 'position', this.value)">
                        <option value="left" ${block.position === 'left' ? 'selected' : ''}>Left</option>
                        <option value="center" ${block.position === 'center' ? 'selected' : ''}>Center</option>
                        <option value="right" ${block.position === 'right' ? 'selected' : ''}>Right</option>
                        <option value="full" ${block.position === 'full' ? 'selected' : ''}>Full Width</option>
                    </select>
                </div>
                ${block.type === 'text' ? `
                <div class="form-group">
                    <label>Content</label>
                    <textarea class="form-input" rows="3" onchange="window.updateBlockProperty('${section}', ${index}, 'content', this.value)">${escapeHtml(block.content || '')}</textarea>
                    <span class="form-hint">Variables: {{AgencyName}}, {{ClientName}}, {{ReferenceNumber}}, {{Date}}</span>
                </div>
                ` : ''}
                ${block.type === 'spacer' ? `
                <div class="form-group">
                    <label>Height (px)</label>
                    <input type="number" class="form-input" value="${block.settings?.height || 20}" min="5" max="100"
                           onchange="window.updateBlockSetting('${section}', ${index}, 'height', parseInt(this.value))">
                </div>
                ` : ''}
                ${block.type === 'logo' ? `
                <div class="form-group">
                    <label>Max Height (px)</label>
                    <input type="number" class="form-input" value="${block.settings?.maxHeight || 50}" min="20" max="100"
                           onchange="window.updateBlockSetting('${section}', ${index}, 'maxHeight', parseInt(this.value))">
                </div>
                ` : ''}
                ${block.showWhen !== undefined || block.type === 'notes' ? `
                <div class="form-group">
                    <label>Show When</label>
                    <select class="form-input" onchange="window.updateBlockProperty('${section}', ${index}, 'showWhen', this.value)">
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
                           onchange="window.updateBlockProperty('${section}', ${index}, 'cssClass', this.value)"
                           placeholder="Optional custom class">
                </div>
                <hr style="margin: 1rem 0; border: none; border-top: 1px solid var(--border);">
                <button type="button" class="btn btn-outline btn-sm" style="color: var(--danger); width: 100%;"
                        onclick="window.removeBlockByIndex('${section}', ${index})">
                    🗑️ Delete Block
                </button>
            </div>
        `;
        
        propsPanel.innerHTML = propsHtml;
        
        // Switch to properties tab
        document.querySelectorAll('.tab-btn').forEach(btn => btn.classList.remove('active'));
        document.querySelector('.tab-btn[data-tab="properties"]')?.classList.add('active');
        document.querySelectorAll('.tab-content').forEach(tab => tab.classList.remove('active'));
        propsPanel.classList.add('active');
    }
    
    // Tab switching
    function initTabSwitching() {
        document.querySelectorAll('.tab-btn').forEach(btn => {
            btn.addEventListener('click', function() {
                const tab = this.dataset.tab;
                
                document.querySelectorAll('.tab-btn').forEach(b => b.classList.remove('active'));
                this.classList.add('active');
                
                document.querySelectorAll('.tab-content').forEach(t => t.classList.remove('active'));
                document.querySelector(`.tab-content[data-tab="${tab}"]`)?.classList.add('active');
            });
        });
    }
    
    // Global functions (called from HTML)
    window.removeBlock = function(buttonElement, event) {
        event?.stopPropagation();
        const blockElement = buttonElement.closest('.canvas-block');
        const section = blockElement.dataset.section || blockElement.closest('.drop-zone')?.dataset.section;
        const index = parseInt(blockElement.dataset.index);
        
        removeBlockFromDefinition(section, index);
        renderSection(section);
        initDragAndDrop();
        initBlockSelection();
        
        // Clear properties panel
        const propsPanel = document.getElementById('block-properties');
        if (propsPanel) {
            propsPanel.innerHTML = '<div class="no-selection"><p>Select a block to edit its properties</p></div>';
        }
    };
    
    window.removeBlockByIndex = function(section, index) {
        removeBlockFromDefinition(section, index);
        renderSection(section);
        initDragAndDrop();
        initBlockSelection();
        
        // Clear properties panel
        const propsPanel = document.getElementById('block-properties');
        if (propsPanel) {
            propsPanel.innerHTML = '<div class="no-selection"><p>Select a block to edit its properties</p></div>';
        }
    };
    
    window.updateBlockProperty = function(section, index, property, value) {
        if (templateDefinition[section]?.blocks?.[index]) {
            templateDefinition[section].blocks[index][property] = value;
            renderSection(section);
            initDragAndDrop();
            initBlockSelection();
            
            // Re-select the block to refresh properties
            const block = document.querySelector(`.canvas-block[data-section="${section}"][data-index="${index}"]`);
            if (block) selectBlock(block);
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
        const templateId = document.getElementById('template-id')?.value;
        if (!templateId) {
            console.error('Template ID not found');
            return;
        }
        
        fetch(`/QuoteTemplate/SaveDefinition/${templateId}`, {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json'
            },
            body: JSON.stringify(templateDefinition)
        })
        .then(response => {
            if (!response.ok) {
                showToast('Failed to save template', 'error');
                return;
            }
            // Server returns HX-Trigger with toast, process it
            const trigger = response.headers.get('HX-Trigger');
            if (trigger && typeof htmx !== 'undefined') {
                try {
                    const events = JSON.parse(trigger);
                    Object.keys(events).forEach(eventName => {
                        htmx.trigger(document.body, eventName, events[eventName]);
                    });
                } catch (e) {
                    // If not JSON, just trigger it as a simple event
                    htmx.trigger(document.body, trigger);
                }
            }
        })
        .catch(err => {
            console.error('Save failed:', err);
            showToast('Failed to save template', 'error');
        });
    };
    
    window.previewTemplate = function() {
        const templateId = document.getElementById('template-id')?.value;
        if (!templateId) return;
        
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
                    modal.style.display = 'flex';
                });
        });
    };
    
    window.closePreview = function() {
        const modal = document.getElementById('preview-modal');
        if (modal) modal.style.display = 'none';
    };
    
    function showToast(message, type) {
        // Try to use HTMX toast system
        if (typeof htmx !== 'undefined') {
            htmx.trigger(document.body, 'showToast', { message, type });
        } else {
            // Fallback to alert
            alert(message);
        }
    }
    
})();
