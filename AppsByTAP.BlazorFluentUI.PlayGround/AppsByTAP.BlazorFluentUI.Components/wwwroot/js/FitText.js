let cache = {};

// Measures the element and calls back whenever its width changes, so the text refits when a parent resizes,
// not only when the window does. Height is not watched: a font-size change alters height and would loop.
function measure(guid) {
    const entry = cache[guid];
    const box = document.getElementById(guid);

    if (!entry || !box) {
        return;
    }

    const width = box.offsetWidth;

    if (width === entry.width) {
        return;
    }

    entry.width = width;
    entry.ref.invokeMethodAsync("SetElementBounds", width, box.offsetHeight);
}

export function Register(guid, dotNetRef) {
    const observer = new ResizeObserver(() => measure(guid));
    cache[guid] = { ref: dotNetRef, width: -1, observer: observer };

    const box = document.getElementById(guid);

    if (box) {
        observer.observe(box);
    }
}

export function GetBounds(guid) {
    measure(guid);
}

export function Unregister(guid) {
    const entry = cache[guid];

    if (entry) {
        entry.observer.disconnect();
        delete cache[guid];
    }
}
