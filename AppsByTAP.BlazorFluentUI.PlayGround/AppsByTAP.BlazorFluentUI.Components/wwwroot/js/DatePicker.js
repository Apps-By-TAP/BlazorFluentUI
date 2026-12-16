// F4 and Alt+Down open the calendar, so keep the browser from acting on them too.
export function attach(root) {
    root?.addEventListener("keydown", event => {
        if (event.key === "F4" || (event.altKey && event.key === "ArrowDown")) {
            event.preventDefault();
        }
    });
}

// Flip the popup up or align it to the right edge when it would leave the window, then move focus in.
export function open(popup, anchor) {
    if (!popup || !anchor) {
        return;
    }

    const field = anchor.getBoundingClientRect();
    const size = popup.getBoundingClientRect();
    const spaceBelow = window.innerHeight - field.bottom;

    popup.classList.toggle("date-picker-popup-above", size.height > spaceBelow && field.top > spaceBelow);
    popup.classList.toggle("date-picker-popup-end",
        field.left + size.width > document.documentElement.clientWidth && field.right - size.width >= 0);
    popup.style.visibility = "visible";

    popup.addEventListener("keydown", keepFocusInside);
    popup.querySelector("[role='grid'] button[tabindex='0']")?.focus();
}

function keepFocusInside(event) {
    if (event.key !== "Tab") {
        return;
    }

    const stops = [...event.currentTarget.querySelectorAll("button:not([disabled])")].filter(button => button.tabIndex >= 0);

    if (stops.length === 0) {
        return;
    }

    const first = stops[0];
    const last = stops[stops.length - 1];

    if (event.shiftKey && document.activeElement === first) {
        event.preventDefault();
        last.focus();
    } else if (!event.shiftKey && document.activeElement === last) {
        event.preventDefault();
        first.focus();
    }
}
