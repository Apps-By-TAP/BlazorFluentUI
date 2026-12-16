const navigationKeys = ["ArrowLeft", "ArrowRight", "ArrowUp", "ArrowDown", "Home", "End", "PageUp", "PageDown"];

// Blazor cannot cancel a key press selectively, so stop the page from scrolling here.
export function attach(root) {
    root?.addEventListener("keydown", event => {
        if (navigationKeys.includes(event.key) && event.target.closest("[role='grid']")) {
            event.preventDefault();
        }
    });
}

export function focusActive(root) {
    root?.querySelector("[role='grid'] button[tabindex='0']")?.focus();
}
