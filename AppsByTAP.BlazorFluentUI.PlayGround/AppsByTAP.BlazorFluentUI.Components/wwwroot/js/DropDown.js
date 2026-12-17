// Editable DropDown: the text box keeps focus while the list is open, so stop the browser acting on the keys the list uses.
export function attach(input) {
    input?.addEventListener("keydown", event => {
        const open = input.getAttribute("aria-expanded") === "true";

        if (event.key === "ArrowDown" || event.key === "ArrowUp") {
            event.preventDefault();
        } else if (event.key === "Enter" && (open || (input.dataset.tagEntry === "true" && input.value.trim() !== ""))) {
            // Picking an item, or finishing a tag, must not also submit a surrounding form.
            event.preventDefault();
        }
    });
}

// Open downwards, or upwards when there is no room below; align to the right edge when it would leave the window.
export function open(popup, anchor) {
    if (!popup || !anchor) {
        return;
    }

    const field = anchor.getBoundingClientRect();
    const size = popup.getBoundingClientRect();
    const spaceBelow = window.innerHeight - field.bottom;

    popup.classList.toggle("dropdown-editable-popup-above", size.height > spaceBelow && field.top > spaceBelow);
    popup.classList.toggle("dropdown-editable-popup-end",
        field.left + size.width > document.documentElement.clientWidth && field.right - size.width >= 0);
    popup.style.visibility = "visible";
}

export function scrollToOption(popup, optionId) {
    if (!popup || !optionId) {
        return;
    }

    popup.querySelector(`[id="${optionId}"]`)?.scrollIntoView({ block: "nearest" });
}
