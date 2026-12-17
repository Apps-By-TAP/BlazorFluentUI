// Places a Popover surface next to its trigger with fixed positioning, so ancestors with
// overflow hidden cannot clip it. The requested side flips when there is no room, and the
// surface follows the trigger while the page scrolls or resizes. A pointerdown outside the
// popover asks .NET to close it (light dismiss), and Escape closes the newest open popover.

const margin = 4;
const opposite = { top: "bottom", bottom: "top", left: "right", right: "left" };
const focusableSelector = "a[href], button:not([disabled]), input:not([disabled]):not([type='hidden']), select:not([disabled]), textarea:not([disabled]), [tabindex]:not([tabindex='-1'])";

function fits(side, anchor, size, gap) {
    switch (side) {
        case "top": return anchor.top - gap - size.height >= margin;
        case "bottom": return anchor.bottom + gap + size.height <= window.innerHeight - margin;
        case "left": return anchor.left - gap - size.width >= margin;
        default: return anchor.right + gap + size.width <= document.documentElement.clientWidth - margin;
    }
}

function clamp(value, min, max) {
    return Math.max(min, Math.min(value, Math.max(min, max)));
}

function setBeak(surface, edge, offset) {
    const beak = surface.querySelector(".fluent-popover-beak");

    if (beak) {
        beak.style.left = edge === "left" ? `${Math.round(offset - 6)}px` : "";
        beak.style.top = edge === "top" ? `${Math.round(offset - 6)}px` : "";
    }
}

function place(trigger, surface, requested, gap) {
    if (!trigger.isConnected || !surface.isConnected) {
        return;
    }

    const anchor = trigger.getBoundingClientRect();
    const size = surface.getBoundingClientRect();
    const side = fits(requested, anchor, size, gap) || !fits(opposite[requested], anchor, size, gap) ? requested : opposite[requested];
    const viewportWidth = document.documentElement.clientWidth;
    let left;
    let top;

    if (side === "top" || side === "bottom") {
        left = clamp(anchor.left + anchor.width / 2 - size.width / 2, margin, viewportWidth - size.width - margin);
        top = side === "top" ? anchor.top - gap - size.height : anchor.bottom + gap;
        setBeak(surface, "left", anchor.left + anchor.width / 2 - left);
    } else {
        top = clamp(anchor.top + anchor.height / 2 - size.height / 2, margin, window.innerHeight - size.height - margin);
        left = side === "left" ? anchor.left - gap - size.width : anchor.right + gap;
        setBeak(surface, "top", anchor.top + anchor.height / 2 - top);
    }

    surface.dataset.side = side;
    surface.style.left = `${Math.round(left)}px`;
    surface.style.top = `${Math.round(top)}px`;
    surface.style.visibility = "visible";
}

// Open popovers, newest last. Escape closes only the newest, so nested popovers close one at a time.
const open = [];

function onDocumentKeyDown(event) {
    if (event.key !== "Escape" || open.length === 0) {
        return;
    }

    const top = open[open.length - 1];
    const active = document.activeElement;

    // Act when focus is in the popover or its trigger, or nowhere in particular (a click on a
    // non-focusable trigger leaves focus on the body). Escape in other content is left alone.
    if (!active || active === document.body || top.host.contains(active)) {
        event.preventDefault();
        top.dotNet.invokeMethodAsync("OnEscape");
    }
}

// The element that opens the popover: the first focusable element in the trigger, or the trigger wrapper itself.
function opener(trigger) {
    return trigger?.querySelector(focusableSelector) ?? trigger;
}

// Mark the opener as controlling a dialog, so screen readers announce it as collapsed or expanded.
export function init(trigger, surfaceId) {
    const element = opener(trigger);

    if (element) {
        element.setAttribute("aria-haspopup", "dialog");
        element.setAttribute("aria-expanded", "false");
        element.setAttribute("aria-controls", surfaceId);
    }
}

export function show(host, trigger, surface, requested, showBeak, lightDismiss, dotNet) {
    if (!host || !trigger || !surface) {
        return;
    }

    hide(surface, trigger);
    const gap = showBeak ? 10 : 4;
    const update = () => place(trigger, surface, requested, gap);
    const onPointerDown = event => {
        if (!host.contains(event.target)) {
            dotNet.invokeMethodAsync("OnLightDismiss");
        }
    };

    const entry = { host, dotNet };
    surface.__popover = { update, onPointerDown, lightDismiss, entry };
    open.push(entry);

    if (open.length === 1) {
        document.addEventListener("keydown", onDocumentKeyDown);
    }

    window.addEventListener("scroll", update, { capture: true, passive: true });
    window.addEventListener("resize", update, { passive: true });

    if (lightDismiss) {
        document.addEventListener("pointerdown", onPointerDown, true);
    }

    opener(trigger)?.setAttribute("aria-expanded", "true");
    update();
}

export function hide(surface, trigger) {
    opener(trigger)?.setAttribute("aria-expanded", "false");
    const state = surface?.__popover;

    if (!state) {
        return;
    }

    window.removeEventListener("scroll", state.update, { capture: true });
    window.removeEventListener("resize", state.update);
    document.removeEventListener("pointerdown", state.onPointerDown, true);
    const index = open.indexOf(state.entry);

    if (index >= 0) {
        open.splice(index, 1);
    }

    if (open.length === 0) {
        document.removeEventListener("keydown", onDocumentKeyDown);
    }

    delete surface.__popover;
}

export function focusTrigger(trigger) {
    opener(trigger)?.focus({ preventScroll: true });
}
