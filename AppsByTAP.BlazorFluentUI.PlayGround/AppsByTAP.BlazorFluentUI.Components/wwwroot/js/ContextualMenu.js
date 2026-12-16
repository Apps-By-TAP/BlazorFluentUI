// Positioning and keyboard support for ContextualMenu.
// Each open menu is registered under a key. Its levels (the root menu and any open submenus) use fixed
// positioning and follow their anchors when the window scrolls or resizes.

const gap = 4;
const margin = 8;
const menus = new Map();

function clamp(value, min, max) {
    return Math.max(min, Math.min(value, Math.max(min, max)));
}

function show(menu, left, top) {
    menu.style.left = `${Math.round(left)}px`;
    menu.style.top = `${Math.round(top)}px`;
    menu.style.visibility = "visible";
}

function placeRootLevel(menu, targetId, placement) {
    const target = targetId ? document.getElementById(targetId) : null;
    const size = menu.getBoundingClientRect();
    const viewportWidth = document.documentElement.clientWidth;
    const viewportHeight = window.innerHeight;

    if (!target) {
        show(menu, margin, margin);
        return;
    }

    const anchor = target.getBoundingClientRect();
    const spaceBelow = viewportHeight - anchor.bottom - gap;
    const spaceAbove = anchor.top - gap;
    let above = placement.startsWith("Top");

    if (above && size.height > spaceAbove && spaceBelow > spaceAbove) {
        above = false;
    } else if (!above && size.height > spaceBelow && spaceAbove > spaceBelow) {
        above = true;
    }

    const top = clamp(above ? anchor.top - gap - size.height : anchor.bottom + gap, margin, viewportHeight - size.height - margin);
    const left = clamp(placement.endsWith("End") ? anchor.right - size.width : anchor.left, margin, viewportWidth - size.width - margin);
    show(menu, left, top);
}

function placeSubLevel(menu, itemId) {
    const item = document.getElementById(itemId);

    if (!item) {
        return;
    }

    const anchor = item.getBoundingClientRect();
    const size = menu.getBoundingClientRect();
    const viewportWidth = document.documentElement.clientWidth;
    let left = anchor.right - 2;

    if (left + size.width > viewportWidth - margin && anchor.left - size.width + 2 >= margin) {
        left = anchor.left - size.width + 2;
    }

    left = clamp(left, margin, viewportWidth - size.width - margin);
    const top = clamp(anchor.top - 4, margin, window.innerHeight - size.height - margin);
    show(menu, left, top);
}

// Open at a pointer position, flipping left or up when the menu would leave the window.
function placeAtPoint(menu, x, y) {
    const size = menu.getBoundingClientRect();
    const viewportWidth = document.documentElement.clientWidth;
    const viewportHeight = window.innerHeight;
    const left = x + size.width > viewportWidth - margin ? x - size.width : x;
    const top = y + size.height > viewportHeight - margin ? y - size.height : y;
    show(menu,
        clamp(left, margin, viewportWidth - size.width - margin),
        clamp(top, margin, viewportHeight - size.height - margin));
}

// The browser's own menu is never wanted over an open menu. A right-click outside closes this menu
// and is passed to whatever is underneath, so another right-click area opens straight away.
function onContextMenu(event) {
    event.preventDefault();
    const backdrop = event.target;

    if (!backdrop.classList.contains("lightDismiss")) {
        return;
    }

    event.stopPropagation();
    backdrop.style.pointerEvents = "none";
    const below = document.elementFromPoint(event.clientX, event.clientY);
    backdrop.click();
    below?.dispatchEvent(new MouseEvent("contextmenu", {
        bubbles: true,
        cancelable: true,
        button: 2,
        clientX: event.clientX,
        clientY: event.clientY
    }));
}

function itemsOf(menu) {
    return [...menu.querySelectorAll(":scope > .cm-item")].filter(item => item.getAttribute("aria-disabled") !== "true");
}

function onKeyDown(event) {
    const menu = event.target.closest?.("[role='menu']");

    if (!menu) {
        return;
    }

    const items = itemsOf(menu);
    const index = items.indexOf(document.activeElement);
    let next = null;

    switch (event.key) {
        case "ArrowDown":
            next = items[(index + 1) % items.length];
            break;
        case "ArrowUp":
            next = items[index <= 0 ? items.length - 1 : index - 1];
            break;
        case "Home":
            next = items[0];
            break;
        case "End":
            next = items[items.length - 1];
            break;
        case "Tab":
            // The component closes the menu; keep focus where it is restored to.
            event.preventDefault();
            return;
        default:
            return;
    }

    event.preventDefault();
    next?.focus();
}

function update(key) {
    const entry = menus.get(key);

    if (!entry) {
        return;
    }

    for (const [menuId, place] of entry.levels) {
        const menu = document.getElementById(menuId);

        if (menu) {
            place(menu);
        } else {
            entry.levels.delete(menuId);
        }
    }
}

// Called when the menu opens: remember where focus was and follow scrolling and resizing.
export function open(key, root) {
    if (menus.has(key)) {
        return;
    }

    const entry = {
        previous: document.activeElement,
        root,
        levels: new Map(),
        update: () => update(key)
    };

    menus.set(key, entry);
    root?.addEventListener("keydown", onKeyDown);
    root?.addEventListener("contextmenu", onContextMenu);
    window.addEventListener("scroll", entry.update, { capture: true, passive: true });
    window.addEventListener("resize", entry.update, { passive: true });
}

// Called after the menu closed. Focus goes back to where it was when the menu opened,
// unless the user has already moved it somewhere else.
export function close(key) {
    const entry = menus.get(key);

    if (!entry) {
        return;
    }

    menus.delete(key);
    entry.root?.removeEventListener("keydown", onKeyDown);
    entry.root?.removeEventListener("contextmenu", onContextMenu);
    window.removeEventListener("scroll", entry.update, { capture: true });
    window.removeEventListener("resize", entry.update);

    const active = document.activeElement;
    const focusLost = !active || active === document.body || !active.isConnected;

    if (focusLost && entry.previous?.isConnected && typeof entry.previous.focus === "function") {
        entry.previous.focus({ preventScroll: true });
    }
}

export function placeRoot(key, menuId, targetId, placement) {
    const place = menu => placeRootLevel(menu, targetId, placement);
    menus.get(key)?.levels.set(menuId, place);
    const menu = document.getElementById(menuId);

    if (menu) {
        place(menu);
    }
}

export function placeAt(key, menuId, x, y) {
    // Some browsers report 0,0 when the menu is requested from the keyboard.
    if (x <= 0 && y <= 0) {
        const focused = menus.get(key)?.previous?.getBoundingClientRect();

        if (focused) {
            x = focused.left;
            y = focused.bottom;
        }
    }

    const place = menu => placeAtPoint(menu, x, y);
    menus.get(key)?.levels.set(menuId, place);
    const menu = document.getElementById(menuId);

    if (menu) {
        place(menu);
    }
}

export function placeSub(key, menuId, itemId) {
    const place = menu => placeSubLevel(menu, itemId);
    menus.get(key)?.levels.set(menuId, place);
    const menu = document.getElementById(menuId);

    if (menu) {
        place(menu);
    }
}

// Focus the first enabled item of a menu level, or the level itself when it has none.
export function focusFirst(menuId) {
    const menu = document.getElementById(menuId);

    if (menu) {
        (itemsOf(menu)[0] ?? menu).focus({ preventScroll: true });
    }
}

export function focusElement(id) {
    document.getElementById(id)?.focus({ preventScroll: true });
}
