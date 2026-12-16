// DataGrid interop. Parts are adapted from Microsoft Fluent UI Blazor's FluentDataGrid.razor.ts
// (MIT License, Copyright (c) Microsoft Corporation). See THIRD-PARTY-NOTICES.md.
//
// One state object per grid root element:
//   keyboard navigation with a roving tab stop, column resizing by drag, column reordering by
//   drag and drop, frozen-column offsets, auto page size, auto-fit measuring and scrolling to a row.

const grids = new WeakMap();
const PAGE_STEP = 10;

export function init(root, dotnet, options) {
    if (!root) {
        return;
    }

    dispose(root);

    const state = {
        dotnet,
        options,
        controller: new AbortController(),
        featureController: null,
        resizeObserver: null,
        mutationObserver: null,
        styleElement: null,
        lastRowCount: 0,
        frame: 0,
    };

    grids.set(root, state);

    const { signal } = state.controller;
    root.addEventListener('keydown', event => onKeyDown(root, state, event), { signal, capture: true });
    root.addEventListener('focusin', event => onFocusIn(root, event), { signal });

    state.mutationObserver = new MutationObserver(() => schedule(root, state));
    state.mutationObserver.observe(root, { childList: true, subtree: true });

    state.resizeObserver = new ResizeObserver(() => schedule(root, state));
    state.resizeObserver.observe(root);

    applyFeatures(root, state);
}

export function update(root, options) {
    const state = grids.get(root);

    if (!state) {
        return;
    }

    state.options = options;
    applyFeatures(root, state);
}

export function dispose(root) {
    const state = root && grids.get(root);

    if (!state) {
        return;
    }

    state.controller.abort();
    state.featureController?.abort();
    state.popupController?.abort();
    state.resizeObserver?.disconnect();
    state.mutationObserver?.disconnect();
    state.styleElement?.remove();
    cancelAnimationFrame(state.frame);
    grids.delete(root);
}

export function getColumnWidth(root, columnId) {
    const header = headerCell(root, columnId);
    return header ? header.getBoundingClientRect().width : 0;
}

export function measureAutoFit(root) {
    const table = tableOf(root);

    if (!table) {
        return [];
    }

    const headers = headerCells(table);
    const isGrid = table.dataset.layout === 'grid';
    const previousTemplate = table.style.gridTemplateColumns;
    const previousLayout = table.style.tableLayout;
    const previousWidth = table.style.width;

    if (isGrid) {
        table.style.gridTemplateColumns = `repeat(${headers.length}, max-content)`;
    } else {
        table.style.tableLayout = 'auto';
        table.style.width = 'auto';
    }

    const widths = headers.map(header => Math.ceil(header.getBoundingClientRect().width) + 2);

    table.style.gridTemplateColumns = previousTemplate;
    table.style.tableLayout = previousLayout;
    table.style.width = previousWidth;

    return widths;
}

export function openPopup(root, targetId) {
    const state = grids.get(root);
    const popup = document.querySelector(`[data-dg-options="${CSS.escape(root.id)}"]`);
    const target = document.getElementById(targetId);

    if (!state || !popup || !target) {
        return;
    }

    state.popupController?.abort();
    state.popupController = new AbortController();
    const { signal } = state.popupController;

    const place = () => {
        if (!popup.isConnected) {
            state.popupController?.abort();
            return;
        }

        const anchor = target.getBoundingClientRect();
        const size = popup.getBoundingClientRect();
        let top = anchor.bottom + 4;
        let left = Math.min(anchor.left, window.innerWidth - size.width - 8);

        if (top + size.height > window.innerHeight - 8 && anchor.top - size.height - 4 > 8) {
            top = anchor.top - size.height - 4;
        }

        popup.style.top = `${Math.max(8, top)}px`;
        popup.style.left = `${Math.max(8, left)}px`;
    };

    const close = restoreFocus => {
        state.popupController?.abort();
        state.dotnet.invokeMethodAsync('CloseColumnOptions').catch(() => { });

        if (restoreFocus) {
            target.focus();
        }
    };

    place();
    window.addEventListener('resize', place, { signal });
    window.addEventListener('scroll', place, { signal, capture: true });
    document.addEventListener('pointerdown', event => {
        if (popup.isConnected && !popup.contains(event.target) && !target.contains(event.target)) {
            close(false);
        }
    }, { signal, capture: true });
    popup.addEventListener('keydown', event => {
        if (event.key === 'Escape') {
            event.preventDefault();
            close(true);
        }
    }, { signal });

    const focusable = popup.querySelector('input, select, textarea, button, [href], [tabindex]:not([tabindex="-1"])');
    (focusable || popup).focus();
}

export function scrollToRow(root, index, rowHeight, virtualized) {
    const table = tableOf(root);

    if (!table) {
        return;
    }

    const headerRows = table.tHead ? table.tHead.rows.length : 0;
    const ariaRow = index + 1 + headerRows;
    const findRow = () => table.querySelector(`:scope > tbody > tr[aria-rowindex="${ariaRow}"]`);
    const row = findRow();

    if (row) {
        row.scrollIntoView({ block: 'nearest', inline: 'nearest' });
        return;
    }

    if (!virtualized) {
        return;
    }

    // Virtualize sizes its spacers from the measured row height, which can differ from RowHeight
    // (borders, wrapping), so estimate from the table's real height and correct once the row renders.
    const headerHeight = headerHeightOf(table);
    const totalRows = Math.max(1, Number(table.getAttribute('aria-rowcount') || 1) - headerRows);
    const measured = (table.getBoundingClientRect().height - headerHeight) / totalRows;
    const averageHeight = measured > 0 ? measured : rowHeight;
    root.scrollTop = Math.max(0, index * averageHeight);

    let attempts = 10;
    const settle = () => {
        const target = findRow();

        if (target) {
            target.scrollIntoView({ block: 'center', inline: 'nearest' });
        } else if (attempts-- > 0) {
            setTimeout(settle, 60);
        }
    };

    requestAnimationFrame(settle);
}

// ------------------------------------------------------------------ Features that depend on options

function applyFeatures(root, state) {
    state.featureController?.abort();
    state.featureController = new AbortController();
    const signal = state.featureController.signal;
    const table = tableOf(root);

    if (!table) {
        return;
    }

    if (state.options.resizable) {
        enableResizing(root, table, state, signal);
    }

    if (state.options.reorderable) {
        enableReordering(root, table, state, signal);
    }

    updatePinnedOffsets(root, state);
    ensureTabStop(root);
    reportVisibleRows(root, state);
}

function schedule(root, state) {
    cancelAnimationFrame(state.frame);
    state.frame = requestAnimationFrame(() => {
        updatePinnedOffsets(root, state);
        ensureTabStop(root);
        reportVisibleRows(root, state);
    });
}

// ------------------------------------------------------------------ Keyboard navigation

function onFocusIn(root, event) {
    const target = event.target;

    if (!(target instanceof HTMLElement) || !isNavTarget(root, target)) {
        return;
    }

    root.querySelectorAll('[data-dg-tabstop]').forEach(element => {
        if (element !== target) {
            element.removeAttribute('data-dg-tabstop');
            element.setAttribute('tabindex', '-1');
        }
    });

    target.setAttribute('tabindex', '0');
    target.setAttribute('data-dg-tabstop', '');
}

function ensureTabStop(root) {
    const current = root.querySelector('[data-dg-tabstop]');

    if (current && current.isConnected) {
        if (current.getAttribute('tabindex') !== '0') {
            current.setAttribute('tabindex', '0');
        }
        return;
    }

    const table = tableOf(root);
    const first = table && (table.querySelector(':scope > thead > tr > th') || table.querySelector(':scope > tbody > tr > td[aria-colindex]'));

    if (first) {
        const target = focusTargetOf(first);
        target.setAttribute('tabindex', '0');
        target.setAttribute('data-dg-tabstop', '');
    }
}

function isNavTarget(root, element) {
    const cell = element.closest('td, th');

    if (!cell || cell.closest('table') !== tableOf(root)) {
        return false;
    }

    return focusTargetOf(cell) === element || cell === element;
}

function focusTargetOf(cell) {
    if (cell.tagName === 'TH') {
        return cell.querySelector('[data-focus-target]') || cell.querySelector('[data-menu-button]') || cell;
    }

    return cell;
}

function isEditable(element) {
    return element.isContentEditable || ['INPUT', 'TEXTAREA', 'SELECT'].includes(element.tagName);
}

function onKeyDown(root, state, event) {
    const target = event.target;

    if (!(target instanceof HTMLElement) || isEditable(target)) {
        return;
    }

    const table = tableOf(root);
    const cell = target.closest('td, th');

    if (!table || !cell || cell.closest('table') !== table || target.closest('[role="menu"]')) {
        return;
    }

    if (cell.tagName === 'TD' && target === cell && (event.key === ' ' || ((event.ctrlKey || event.metaKey) && event.key.toLowerCase() === 'a'))) {
        event.preventDefault();
        return;
    }

    if (cell.tagName === 'TH' && ((event.altKey && event.key === 'ArrowDown') || (event.shiftKey && event.key === 'F10') || event.key === 'ContextMenu')) {
        const menuButton = cell.querySelector('[data-menu-button]');

        if (menuButton) {
            event.preventDefault();
            event.stopPropagation();
            menuButton.click();
        }
        return;
    }

    const isRtl = getComputedStyle(root).direction === 'rtl';
    let rowDelta = 0;
    let colDelta = 0;
    let toRowEdge = 0;
    let toColumnEdge = 0;

    switch (event.key) {
        case 'ArrowUp': rowDelta = -1; break;
        case 'ArrowDown': rowDelta = 1; break;
        case 'ArrowLeft': colDelta = isRtl ? 1 : -1; break;
        case 'ArrowRight': colDelta = isRtl ? -1 : 1; break;
        case 'PageUp': rowDelta = -PAGE_STEP; break;
        case 'PageDown': rowDelta = PAGE_STEP; break;
        case 'Home': toColumnEdge = -1; if (event.ctrlKey) { toRowEdge = -1; } break;
        case 'End': toColumnEdge = 1; if (event.ctrlKey) { toRowEdge = 1; } break;
        default: return;
    }

    event.preventDefault();
    event.stopPropagation();

    const rows = navigableRows(table);
    const row = cell.parentElement;
    let rowIndex = rows.indexOf(row);
    const colIndex = Number(cell.getAttribute('aria-colindex') || (cell.cellIndex + 1));
    const lastColumn = Number(table.getAttribute('aria-colcount') || row.cells.length);

    if (rowIndex < 0) {
        return;
    }

    let targetColumn = colIndex + colDelta;
    if (toColumnEdge !== 0) {
        targetColumn = toColumnEdge < 0 ? 1 : lastColumn;
    }
    targetColumn = Math.min(Math.max(targetColumn, 1), lastColumn);

    let targetRowIndex = rowIndex + rowDelta;
    if (toRowEdge !== 0) {
        targetRowIndex = toRowEdge < 0 ? 0 : rows.length - 1;
    }

    if (targetRowIndex >= rows.length && state.options.virtualized !== false && !state.options.gridMode) {
        // The next rows of a virtualized grid are not rendered yet: scroll them in, then try again.
        root.scrollTop += state.options.rowHeight * Math.max(1, Math.abs(rowDelta));
        const wantedAriaRow = Number(row.getAttribute('aria-rowindex')) + rowDelta;
        retryFocus(root, table, wantedAriaRow, targetColumn, 4);
        return;
    }

    targetRowIndex = Math.min(Math.max(targetRowIndex, 0), rows.length - 1);
    const targetCell = cellAt(rows[targetRowIndex], targetColumn);

    if (targetCell) {
        focusCell(root, targetCell);
    }
}

function retryFocus(root, table, ariaRow, column, attempts) {
    requestAnimationFrame(() => {
        const row = table.querySelector(`tr[aria-rowindex="${ariaRow}"]`);
        const target = row && cellAt(row, column);

        if (target) {
            focusCell(root, target);
        } else if (attempts > 0) {
            setTimeout(() => retryFocus(root, table, ariaRow, column, attempts - 1), 50);
        }
    });
}

function navigableRows(table) {
    return Array.from(table.querySelectorAll(':scope > thead > tr, :scope > tbody > tr'))
        .filter(row => row.querySelector(':scope > [aria-colindex]') && !row.classList.contains('dg-placeholder-row'));
}

function cellAt(row, column) {
    return row.querySelector(`:scope > [aria-colindex="${column}"]`);
}

function focusCell(root, cell) {
    const target = focusTargetOf(cell);
    target.setAttribute('tabindex', '0');
    target.focus({ preventScroll: true });
    cell.scrollIntoView({ block: 'nearest', inline: 'nearest' });
    onFocusIn(root, { target });
}

// ------------------------------------------------------------------ Column resizing

function enableResizing(root, table, state, signal) {
    table.querySelectorAll(':scope > thead > tr > th[data-resizable] > [data-resize-handle]').forEach(handle => {
        handle.addEventListener('pointerdown', event => startResize(root, table, state, handle, event), { signal });
        handle.addEventListener('click', event => event.stopPropagation(), { signal });
    });
}

function startResize(root, table, state, handle, event) {
    event.preventDefault();
    event.stopPropagation();

    const header = handle.parentElement;
    const columnId = header.dataset.col;
    const startX = event.clientX;
    const startWidth = header.getBoundingClientRect().width;
    const minWidth = parseFloat(getComputedStyle(header).minWidth) || 40;
    const isRtl = getComputedStyle(root).direction === 'rtl';
    const isGrid = table.dataset.layout === 'grid';
    const headers = headerCells(table);
    const columnIndex = headers.indexOf(header);
    const tracks = isGrid ? splitTracks(table.style.gridTemplateColumns) : [];
    const draggable = header.getAttribute('draggable');
    let width = startWidth;

    header.setAttribute('draggable', 'false');
    header.classList.add('dg-resizing');
    try {
        handle.setPointerCapture(event.pointerId);
    } catch {
        // The pointer is no longer active (for example, released already); the drag still works without capture.
    }

    const move = moveEvent => {
        const delta = (moveEvent.clientX - startX) * (isRtl ? -1 : 1);
        width = Math.max(minWidth, startWidth + delta);

        if (isGrid && tracks.length === headers.length) {
            tracks[columnIndex] = `${width}px`;
            table.style.gridTemplateColumns = tracks.join(' ');
        } else {
            header.style.width = `${width}px`;
        }

        updatePinnedOffsets(root, state);
    };

    const end = () => {
        handle.removeEventListener('pointermove', move);
        handle.removeEventListener('pointerup', end);
        handle.removeEventListener('pointercancel', end);
        header.classList.remove('dg-resizing');

        if (draggable === null) {
            header.removeAttribute('draggable');
        } else {
            header.setAttribute('draggable', draggable);
        }

        if (Math.abs(width - startWidth) >= 1) {
            state.dotnet.invokeMethodAsync('OnColumnResized', columnId, width).catch(() => { });
        }
    };

    handle.addEventListener('pointermove', move);
    handle.addEventListener('pointerup', end);
    handle.addEventListener('pointercancel', end);
}

function splitTracks(template) {
    const tracks = [];
    let depth = 0;
    let current = '';

    for (const character of template || '') {
        if (character === '(') { depth++; }
        if (character === ')') { depth--; }

        if (character === ' ' && depth === 0) {
            if (current) { tracks.push(current); }
            current = '';
        } else {
            current += character;
        }
    }

    if (current) {
        tracks.push(current);
    }

    return tracks;
}

// ------------------------------------------------------------------ Column reordering

function enableReordering(root, table, state, signal) {
    let sourceId = null;

    const clearMarks = () => table.querySelectorAll('th[data-drop]').forEach(header => header.removeAttribute('data-drop'));

    headerCells(table).forEach(header => {
        header.addEventListener('dragstart', event => {
            if (header.getAttribute('draggable') !== 'true') {
                event.preventDefault();
                return;
            }

            sourceId = header.dataset.col;
            event.dataTransfer.effectAllowed = 'move';
            event.dataTransfer.setData('text/plain', sourceId);
            header.classList.add('dg-dragging');
        }, { signal });

        header.addEventListener('dragover', event => {
            if (!sourceId || header.dataset.col === sourceId || header.getAttribute('draggable') !== 'true') {
                return;
            }

            event.preventDefault();
            event.dataTransfer.dropEffect = 'move';
            clearMarks();
            header.setAttribute('data-drop', insertAfter(root, header, event) ? 'after' : 'before');
        }, { signal });

        header.addEventListener('dragleave', () => header.removeAttribute('data-drop'), { signal });

        header.addEventListener('drop', event => {
            if (!sourceId) {
                return;
            }

            event.preventDefault();
            const after = insertAfter(root, header, event);
            const source = sourceId;
            clearMarks();
            sourceId = null;
            state.dotnet.invokeMethodAsync('OnColumnDropped', source, header.dataset.col, after).catch(() => { });
        }, { signal });

        header.addEventListener('dragend', () => {
            sourceId = null;
            clearMarks();
            header.classList.remove('dg-dragging');
        }, { signal });
    });
}

function insertAfter(root, header, event) {
    const rect = header.getBoundingClientRect();
    const isRtl = getComputedStyle(root).direction === 'rtl';
    const pastMiddle = event.clientX > rect.left + (rect.width / 2);
    return isRtl ? !pastMiddle : pastMiddle;
}

// ------------------------------------------------------------------ Frozen columns

function updatePinnedOffsets(root, state) {
    if (!state.options.pinned) {
        state.styleElement?.remove();
        state.styleElement = null;
        return;
    }

    const table = tableOf(root);
    if (!table || !root.id) {
        return;
    }

    const headers = headerCells(table);
    const firstRow = table.querySelector(':scope > tbody > tr > td[aria-colindex]')?.parentElement;
    const measureCells = headers.length > 0 ? headers : Array.from(firstRow?.children ?? []);
    const rules = [];
    let offset = 0;

    measureCells.filter(cell => cell.dataset.pin === 'start').forEach(cell => {
        rules.push(`#${CSS.escape(root.id)} [data-col="${cell.dataset.col}"] { inset-inline-start: ${offset}px; }`);
        offset += cell.getBoundingClientRect().width;
    });

    offset = 0;
    measureCells.filter(cell => cell.dataset.pin === 'end').reverse().forEach(cell => {
        rules.push(`#${CSS.escape(root.id)} [data-col="${cell.dataset.col}"] { inset-inline-end: ${offset}px; }`);
        offset += cell.getBoundingClientRect().width;
    });

    if (!state.styleElement) {
        state.styleElement = document.createElement('style');
        state.styleElement.setAttribute('data-dg-pins', root.id);
        document.head.appendChild(state.styleElement);
    }

    const css = rules.join('\n');
    if (state.styleElement.textContent !== css) {
        state.styleElement.textContent = css;
    }
}

// ------------------------------------------------------------------ Auto page size

function reportVisibleRows(root, state) {
    if (!state.options.autoPageSize || !(state.options.rowHeight > 0)) {
        return;
    }

    const table = tableOf(root);
    const available = root.clientHeight - headerHeightOf(table);

    if (available <= 0) {
        return;
    }

    const bodyCell = table?.querySelector(':scope > tbody > tr.dg-row > td');
    const rowHeight = Math.max(state.options.rowHeight, bodyCell ? bodyCell.getBoundingClientRect().height : 0);
    const rows = Math.max(1, Math.floor(available / rowHeight));

    if (rows !== state.lastRowCount) {
        state.lastRowCount = rows;
        state.dotnet.invokeMethodAsync('OnVisibleRowCountChanged', rows).catch(() => { });
    }
}

// ------------------------------------------------------------------ Helpers

function tableOf(root) {
    return root ? root.querySelector(':scope > table') : null;
}

function headerHeightOf(table) {
    // In grid layout <thead> and <tr> have no box of their own, so measure a header cell.
    const header = table?.querySelector(':scope > thead > tr > th');
    return header ? header.getBoundingClientRect().height : 0;
}

function headerCells(table) {
    return Array.from(table.querySelectorAll(':scope > thead > tr > th'));
}

function headerCell(root, columnId) {
    const table = tableOf(root);
    return table ? table.querySelector(`:scope > thead > tr > th[data-col="${columnId}"]`) : null;
}
