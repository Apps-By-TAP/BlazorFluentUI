// Places a tooltip bubble next to its host with fixed positioning, so ancestors with
// overflow hidden cannot clip it. The requested side flips when there is no room,
// and the bubble follows the host while the page scrolls or resizes.

const gap = 8;
const margin = 4;
const opposite = { top: "bottom", bottom: "top", left: "right", right: "left" };

function fits(side, host, size) {
    switch (side) {
        case "top": return host.top - gap - size.height >= margin;
        case "bottom": return host.bottom + gap + size.height <= window.innerHeight - margin;
        case "left": return host.left - gap - size.width >= margin;
        default: return host.right + gap + size.width <= document.documentElement.clientWidth - margin;
    }
}

function clamp(value, min, max) {
    return Math.max(min, Math.min(value, Math.max(min, max)));
}

function setBeak(bubble, edge, offset) {
    const beak = bubble.querySelector(".tooltip-beak");

    if (beak) {
        beak.style.left = edge === "left" ? `${Math.round(offset - 5)}px` : "";
        beak.style.top = edge === "top" ? `${Math.round(offset - 5)}px` : "";
    }
}

function place(hostElement, bubble, requested) {
    if (!hostElement.isConnected || !bubble.isConnected) {
        return;
    }

    const host = hostElement.getBoundingClientRect();
    const size = bubble.getBoundingClientRect();
    const side = fits(requested, host, size) || !fits(opposite[requested], host, size) ? requested : opposite[requested];
    const viewportWidth = document.documentElement.clientWidth;
    let left;
    let top;

    if (side === "top" || side === "bottom") {
        left = clamp(host.left + host.width / 2 - size.width / 2, margin, viewportWidth - size.width - margin);
        top = side === "top" ? host.top - gap - size.height : host.bottom + gap;
        setBeak(bubble, "left", host.left + host.width / 2 - left);
    } else {
        top = clamp(host.top + host.height / 2 - size.height / 2, margin, window.innerHeight - size.height - margin);
        left = side === "left" ? host.left - gap - size.width : host.right + gap;
        setBeak(bubble, "top", host.top + host.height / 2 - top);
    }

    bubble.dataset.side = side;
    bubble.style.left = `${Math.round(left)}px`;
    bubble.style.top = `${Math.round(top)}px`;
    bubble.style.visibility = "visible";
}

export function show(hostElement, bubble, requested) {
    if (!hostElement || !bubble) {
        return;
    }

    hide(bubble);
    const update = () => place(hostElement, bubble, requested);
    bubble.__tooltipUpdate = update;
    window.addEventListener("scroll", update, { capture: true, passive: true });
    window.addEventListener("resize", update, { passive: true });
    update();
}

export function hide(bubble) {
    const update = bubble?.__tooltipUpdate;

    if (!update) {
        return;
    }

    window.removeEventListener("scroll", update, { capture: true });
    window.removeEventListener("resize", update);
    delete bubble.__tooltipUpdate;
}
