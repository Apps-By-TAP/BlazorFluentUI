// Works out how many items of a row fit, for CommandBar and Breadcrumb.
// Each component renders a hidden, inert copy of all its items (.ovf-measure) with:
//   [data-ovf-item]     the items that can move into the overflow menu, in order
//   [data-ovf-button]   the overflow button
//   [data-ovf-reserve]  space that is always taken, such as CommandBar's far items
// The component is told the number of items to show through OnOverflowChanged(count).
// mode "end" drops items from the end (CommandBar); mode "middle" keeps the first keepStart
// items and drops from just after them (Breadcrumb).

const entries = new Map();

function widthOf(element) {
    const style = getComputedStyle(element);
    return element.getBoundingClientRect().width + parseFloat(style.marginLeft) + parseFloat(style.marginRight);
}

function fitCount(entry) {
    const { root, options } = entry;
    const measure = root.querySelector(":scope > .ovf-measure");

    if (!measure) {
        return null;
    }

    const items = [...measure.querySelectorAll("[data-ovf-item]")].map(widthOf);
    const reserved = [...measure.querySelectorAll("[data-ovf-reserve]")].map(widthOf).reduce((a, b) => a + b, 0);
    const button = measure.querySelector("[data-ovf-button]");
    const buttonWidth = button ? widthOf(button) : 0;
    const total = items.reduce((a, b) => a + b, 0);
    const rootStyle = getComputedStyle(root);
    let available = root.clientWidth - parseFloat(rootStyle.paddingLeft) - parseFloat(rootStyle.paddingRight) - reserved;

    if (!options.alwaysOverflow && total <= available) {
        return items.length;
    }

    available -= buttonWidth;

    if (options.mode === "middle") {
        const keepStart = Math.min(options.keepStart ?? 0, Math.max(0, items.length - 1));
        let used = items.slice(0, keepStart).reduce((a, b) => a + b, 0);
        let kept = 0;

        for (let i = items.length - 1; i >= keepStart; i--) {
            if (kept > 0 && used + items[i] > available) {
                break;
            }

            used += items[i];
            kept++;
        }

        return keepStart + kept;
    }

    let used = 0;
    let count = 0;

    for (const width of items) {
        if (used + width > available) {
            break;
        }

        used += width;
        count++;
    }

    return count;
}

function update(entry) {
    const count = fitCount(entry);

    if (count !== null && count !== entry.last) {
        entry.last = count;
        entry.dotnet.invokeMethodAsync("OnOverflowChanged", count).catch(() => { });
    }

    if (entry.options.roving) {
        syncTabStops(entry.root);
    }
}

// Toolbar keyboard support: one tab stop, moved with the arrow keys, Home and End.
function toolbarItems(root) {
    return [...root.querySelectorAll(":scope > .cb-section [data-cb-focusable]")]
        .filter(item => item.getAttribute("aria-disabled") !== "true");
}

function syncTabStops(root) {
    const items = toolbarItems(root);
    const current = items.find(item => item.tabIndex === 0) ?? items[0];

    for (const item of items) {
        item.tabIndex = item === current ? 0 : -1;
    }
}

function onToolbarKeyDown(event) {
    const root = event.currentTarget;
    const items = toolbarItems(root);
    const index = items.indexOf(document.activeElement);

    if (index < 0) {
        return;
    }

    let next = null;

    switch (event.key) {
        case "ArrowRight": next = items[(index + 1) % items.length]; break;
        case "ArrowLeft": next = items[(index - 1 + items.length) % items.length]; break;
        case "Home": next = items[0]; break;
        case "End": next = items[items.length - 1]; break;
        default: return;
    }

    event.preventDefault();

    for (const item of items) {
        item.tabIndex = item === next ? 0 : -1;
    }

    next.focus();
}

function onToolbarFocusIn(event) {
    const items = toolbarItems(event.currentTarget);

    if (items.includes(event.target)) {
        for (const item of items) {
            item.tabIndex = item === event.target ? 0 : -1;
        }
    }
}

export function observe(root, dotnet, options) {
    if (!root || entries.has(root)) {
        return;
    }

    const entry = { root, dotnet, options: options ?? {}, last: null };
    entry.observer = new ResizeObserver(() => update(entry));
    entry.observer.observe(root);
    entries.set(root, entry);

    if (entry.options.roving) {
        root.addEventListener("keydown", onToolbarKeyDown);
        root.addEventListener("focusin", onToolbarFocusIn);
    }

    update(entry);
}

// Call after the items or options change.
export function refresh(root, options) {
    const entry = entries.get(root);

    if (entry) {
        if (options) {
            entry.options = options;
        }

        update(entry);
    }
}

export function dispose(root) {
    const entry = entries.get(root);

    if (!entry) {
        return;
    }

    entry.observer.disconnect();
    root.removeEventListener("keydown", onToolbarKeyDown);
    root.removeEventListener("focusin", onToolbarFocusIn);
    entries.delete(root);
}
