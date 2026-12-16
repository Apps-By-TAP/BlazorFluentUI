// Shared focus and scroll handling for Dialog and Panel.
// Each open surface is registered under a key. Tab stays inside the newest surface,
// and closing a surface gives focus back to the element that had it before.

const entries = new Map();
let scrollLocks = 0;
let savedOverflow = "";
let savedPaddingRight = "";

const focusableSelector = [
    "a[href]",
    "area[href]",
    "button:not([disabled])",
    "input:not([disabled]):not([type='hidden'])",
    "select:not([disabled])",
    "textarea:not([disabled])",
    "iframe",
    "[contenteditable='true']",
    "[tabindex]:not([tabindex='-1'])"
].join(",");

function focusableIn(surface) {
    return [...surface.querySelectorAll(focusableSelector)]
        .filter(element => element.offsetParent !== null || element === document.activeElement);
}

function lockScroll() {
    if (scrollLocks++ > 0) {
        return;
    }

    const root = document.documentElement;
    const scrollbar = window.innerWidth - root.clientWidth;
    savedOverflow = root.style.overflow;
    savedPaddingRight = root.style.paddingRight;
    root.style.overflow = "hidden";

    if (scrollbar > 0) {
        root.style.paddingRight = `${scrollbar}px`;
    }
}

function unlockScroll() {
    if (scrollLocks === 0 || --scrollLocks > 0) {
        return;
    }

    const root = document.documentElement;
    root.style.overflow = savedOverflow;
    root.style.paddingRight = savedPaddingRight;
}

function newestKey() {
    let key = null;
    for (const k of entries.keys()) {
        key = k;
    }
    return key;
}

function trapTab(event) {
    if (event.key !== "Tab") {
        return;
    }

    const entry = entries.get(newestKey());

    if (!entry || entry.surface !== event.currentTarget || !entry.trapFocus) {
        return;
    }

    const stops = focusableIn(entry.surface);

    if (stops.length === 0) {
        event.preventDefault();
        entry.surface.focus();
        return;
    }

    const first = stops[0];
    const last = stops[stops.length - 1];

    if (event.shiftKey && (document.activeElement === first || document.activeElement === entry.surface)) {
        event.preventDefault();
        last.focus();
    } else if (!event.shiftKey && document.activeElement === last) {
        event.preventDefault();
        first.focus();
    }
}

// Register an open surface: remember the focused element, optionally lock page scroll,
// keep Tab inside it, and move focus to the first [autofocus] or focusable element.
export function activate(key, surface, options) {
    if (!surface || entries.has(key)) {
        return;
    }

    const settings = Object.assign({ lockScroll: true, trapFocus: true }, options);
    const entry = {
        surface,
        previous: document.activeElement,
        lockScroll: settings.lockScroll,
        trapFocus: settings.trapFocus
    };

    entries.set(key, entry);
    surface.addEventListener("keydown", trapTab);

    if (entry.lockScroll) {
        lockScroll();
    }

    const target = surface.querySelector("[autofocus]") ?? focusableIn(surface)[0] ?? surface;
    target.focus({ preventScroll: true });
}

// Undo activate. Focus returns to the element that had it, when it is still on the page.
export function deactivate(key) {
    const entry = entries.get(key);

    if (!entry) {
        return;
    }

    entries.delete(key);
    entry.surface.removeEventListener("keydown", trapTab);

    if (entry.lockScroll) {
        unlockScroll();
    }

    if (entry.previous && entry.previous.isConnected && typeof entry.previous.focus === "function") {
        entry.previous.focus({ preventScroll: true });
    }
}
