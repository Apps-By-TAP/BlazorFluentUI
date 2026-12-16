// Applies an IMask input mask. The bundled IMask.min.js is loaded on first use, next to this module,
// so the host page does not have to add a script tag for it.

let loading = null;

function loadIMask() {
    if (typeof globalThis.IMask === "function") {
        return Promise.resolve(globalThis.IMask);
    }

    loading ??= new Promise((resolve, reject) => {
        const script = document.createElement("script");
        script.src = new URL("./IMask.min.js", import.meta.url).href;
        script.onload = () => resolve(globalThis.IMask);
        script.onerror = () => {
            loading = null;
            reject(new Error("Could not load IMask.min.js."));
        };
        document.head.appendChild(script);
    });

    return loading;
}

export async function GenerateMask(id, mask) {
    const IMask = await loadIMask();
    const element = document.getElementById(id);

    if (!element) {
        return;
    }

    IMask(element, { mask: mask });
}
