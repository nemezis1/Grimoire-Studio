// Small browser helpers: localStorage access that never throws, and printing.

export function getItem(key) {
    try {
        return localStorage.getItem(key);
    } catch {
        return null;
    }
}

/** Returns false when the browser refuses to store (private mode, quota). */
export function setItem(key, value) {
    try {
        localStorage.setItem(key, value);
        return true;
    } catch {
        return false;
    }
}

/**
 * Fonts used only in print (e.g. the script title) are never needed on screen, so the browser does not download
 * them and the printout falls back to a default font. Loading them up front fixes that, also for Ctrl+P.
 */
export async function preloadFonts(families) {
    try {
        await Promise.all(families.map(family => document.fonts.load(`32px "${family}"`)));
    } catch {
        // Printing still works with the fallback font.
    }
}

/**
 * Shrinks the content of each print page until it fits: every .print-page__content has a fixed height and its
 * .print-page__inner is zoomed (and widened by the same factor, so lines keep the full page width).
 */
export function fitPages(root) {
    if (!root) {
        return;
    }

    for (const content of root.querySelectorAll('.print-page__content')) {
        const inner = content.querySelector('.print-page__inner');
        if (!inner) {
            continue;
        }

        // A "fill" inner is as tall as the page; it overflows instead of growing, so measure its scroll height.
        const fill = inner.classList.contains('print-page__inner--fill');
        if (fill) {
            inner.style.zoom = 1;
            inner.style.width = `${content.clientWidth}px`;
            inner.style.height = `${content.clientHeight}px`;
            fitNightColumns(inner);
        }

        // Whole-page shrinking: for fill pages only when shrinking the descriptions was not enough.
        let zoom = 1;
        for (let attempt = 0; attempt < 5; attempt++) {
            // Sizes in pixels: percentages inside a zoomed element are not scaled by the zoom.
            inner.style.zoom = zoom;
            inner.style.width = `${content.clientWidth / zoom}px`;
            if (fill) {
                inner.style.height = `${content.clientHeight / zoom}px`;
            }
            const [space, needed] = fill
                ? [inner.clientHeight, inner.scrollHeight]
                : [content.getBoundingClientRect().height, inner.getBoundingClientRect().height];
            // A couple of pixels is rounding, not overflow.
            if (needed <= space + 2) {
                break;
            }
            const ratio = space / Math.max(1, needed);
            zoom = Math.max(0.4, zoom * ratio * 0.99);
        }
        content.classList.toggle('print-page__content--shrunk', zoom < 0.999);
    }
}

/**
 * Night order: each column that is taller than the page gets smaller descriptions (--desc-scale); headings, icons
 * and role names keep their size, and a column that fits is left alone.
 */
function fitNightColumns(inner) {
    for (const grid of inner.querySelectorAll('.print-nights')) {
        const space = grid.clientHeight;
        for (const column of grid.querySelectorAll('.print-night')) {
            let scale = 1;
            column.style.setProperty('--desc-scale', scale);
            while (column.offsetHeight > space + 1 && scale > 0.5) {
                scale = Math.max(0.5, scale - 0.04);
                column.style.setProperty('--desc-scale', scale);
            }
        }
    }
}

/**
 * Scales an image (data URL) down to fit maxSize × maxSize and returns it as a data URL: PNG by default, or e.g.
 * image/jpeg with a quality (0–1) for large pictures without transparency (put on white).
 */
export async function resizeImage(dataUrl, maxSize, type = 'image/png', quality = undefined) {
    // onload rather than decode(): decode() can stay pending while the page is in the background.
    const img = await new Promise((resolve, reject) => {
        const image = new Image();
        image.onload = () => resolve(image);
        image.onerror = () => reject(new Error('Nie można odczytać obrazka.'));
        image.src = dataUrl;
    });
    const scale = Math.min(1, maxSize / Math.max(img.width, img.height));
    const canvas = document.createElement('canvas');
    canvas.width = Math.round(img.width * scale);
    canvas.height = Math.round(img.height * scale);
    const context = canvas.getContext('2d');
    if (type !== 'image/png') {
        context.fillStyle = '#ffffff';
        context.fillRect(0, 0, canvas.width, canvas.height);
    }
    context.drawImage(img, 0, 0, canvas.width, canvas.height);
    return canvas.toDataURL(type, quality);
}

/**
 * Downloads a picture from the web as a data URL; null when the server does not allow it (no CORS headers), it is not
 * an image or the network fails. A data URL is returned as it is.
 */
export async function fetchImage(url) {
    if (url.startsWith('data:image/')) {
        return url;
    }

    try {
        const response = await fetch(url, { mode: 'cors', credentials: 'omit' });
        const blob = response.ok ? await response.blob() : null;
        if (!blob || !blob.type.startsWith('image/')) {
            return null;
        }

        return await new Promise((resolve, reject) => {
            const reader = new FileReader();
            reader.onload = () => resolve(reader.result);
            reader.onerror = () => reject(reader.error);
            reader.readAsDataURL(blob);
        });
    } catch {
        return null;
    }
}

let escapeHandler = null;

/**
 * Calls the .NET object's CloseFromEscape when Esc is pressed anywhere on the page (not only with the focus inside a
 * dialog), until stopEscape. An open list or colour picker takes the first Esc itself, and so does a sticker picked
 * on the print preview (it is let go instead).
 */
export function listenEscape(dotNet) {
    stopEscape();
    escapeHandler = event => {
        if (event.key === 'Escape' && !event.defaultPrevented && !deselectStickers()) {
            dotNet.invokeMethodAsync('CloseFromEscape');
        }
    };
    document.addEventListener('keydown', escapeHandler);
}

export function stopEscape() {
    if (escapeHandler) {
        document.removeEventListener('keydown', escapeHandler);
        escapeHandler = null;
    }
}

export async function print(families = []) {
    await preloadFonts(families);
    window.print();
}

// --- Local changes (roles, scripts, teams, jinxes) in IndexedDB: uploaded icons do not fit in localStorage ---------

const LOCAL_DB = 'grimoire-studio-local';
const LOCAL_STORE = 'kv';

function openLocalDb() {
    return new Promise((resolve, reject) => {
        const request = indexedDB.open(LOCAL_DB, 1);
        request.onupgradeneeded = () => request.result.createObjectStore(LOCAL_STORE);
        request.onsuccess = () => resolve(request.result);
        request.onerror = () => reject(request.error);
    });
}

async function localRequest(mode, action) {
    const db = await openLocalDb();
    try {
        return await new Promise((resolve, reject) => {
            const request = action(db.transaction(LOCAL_STORE, mode).objectStore(LOCAL_STORE));
            request.onsuccess = () => resolve(request.result);
            request.onerror = () => reject(request.error);
        });
    } finally {
        db.close();
    }
}

/** Returns the stored text, or null when there is none or IndexedDB is unavailable. */
export async function dbGet(key) {
    try {
        return (await localRequest('readonly', store => store.get(key))) ?? null;
    } catch {
        return null;
    }
}

/** Returns false when the browser refuses to store (private mode, quota). */
export async function dbSet(key, value) {
    try {
        await localRequest('readwrite', store => store.put(value, key));
        return true;
    } catch {
        return false;
    }
}

export function removeItem(key) {
    try {
        localStorage.removeItem(key);
    } catch {
        // Nothing to clean up.
    }
}

/** Copies text to the clipboard; false when the browser does not allow it. */
export async function copyText(text) {
    try {
        await navigator.clipboard.writeText(text);
        return true;
    } catch {
        return false;
    }
}

/** Saves text as a file through the browser's download. */
export function downloadText(fileName, text, type = 'application/json') {
    const url = URL.createObjectURL(new Blob([text], { type }));
    const link = document.createElement('a');
    link.href = url;
    link.download = fileName;
    document.body.appendChild(link);
    link.click();
    link.remove();
    setTimeout(() => URL.revokeObjectURL(url), 1000);
}

/** Saves bytes (a Uint8Array from .NET) as a file through the browser's download. */
export function downloadBytes(fileName, bytes, type) {
    downloadText(fileName, bytes, type);
}

// --- Per-tab session values (sessionStorage): kept while browsing, gone when the tab is closed ---------------------

export function sessionGet(key) {
    try {
        return sessionStorage.getItem(key);
    } catch {
        return null;
    }
}

export function sessionSet(key, value) {
    try {
        if (value === null) {
            sessionStorage.removeItem(key);
        } else {
            sessionStorage.setItem(key, value);
        }
    } catch {
        // Without sessionStorage the value lasts until the page is reloaded.
    }
}

/** The current value of an input element (also one filled in by the browser's autofill). */
export function valueOf(element) {
    return element?.value ?? '';
}

/** What a bug report may carry about this browser: its name and version, the window size and the theme. */
export function technicalInfo() {
    const theme = document.documentElement.dataset.theme
        ?? (matchMedia('(prefers-color-scheme: dark)').matches ? 'dark (system)' : 'light (system)');
    return [
        `Browser: ${navigator.userAgent}`,
        `Window: ${innerWidth}×${innerHeight} (${devicePixelRatio}x)`,
        `Theme: ${theme}`,
    ].join('\n');
}


let stickerRoot = null;
let stickerHandler = null;
let stickerDotNet = null;

/**
 * Lets the stickers on the print preview be moved, resized (corner handle) and turned (top handle; Shift snaps to
 * 15°) with the mouse or a finger. The sticker follows the pointer through CSS translate / width / rotate, and on
 * release the change in millimetres and degrees goes to the .NET object's StickerEdited, which stores it.
 */
export function startStickerEditing(root, dotNet) {
    stopStickerEditing();
    stickerRoot = root;
    stickerDotNet = dotNet;
    stickerHandler = event => dragSticker(event, dotNet);
    root.addEventListener('pointerdown', stickerHandler);
}

/** Hides the handles of the picked sticker; true when one was picked. */
function deselectStickers() {
    const picked = document.querySelectorAll('.print-sticker--selected');
    for (const sticker of picked) {
        sticker.classList.remove('print-sticker--selected');
    }
    if (picked.length > 0) {
        stickerDotNet?.invokeMethodAsync('StickerSelected', null);
    }
    return picked.length > 0;
}

export function stopStickerEditing() {
    if (stickerRoot && stickerHandler) {
        stickerRoot.removeEventListener('pointerdown', stickerHandler);
    }
    stickerRoot = null;
    stickerHandler = null;
    stickerDotNet = null;
}

function dragSticker(event, dotNet) {
    const sticker = event.target.closest('.print-sticker[data-sticker]');
    const page = sticker?.closest('.print-page');
    if (!sticker || !page || event.button !== 0) {
        // A click beside the stickers (on the text or around the pages) lets go of the picked one.
        if (!sticker) {
            deselectStickers();
        }
        return;
    }

    event.preventDefault();
    const mode = event.target.closest('[data-mode]')?.dataset.mode ?? 'move';
    if (mode === 'remove') {
        dotNet.invokeMethodAsync('StickerRemoved', sticker.dataset.sticker);
        return;
    }
    const pxPerMm = page.getBoundingClientRect().width / 210;
    const box = sticker.getBoundingClientRect();
    const cx = box.left + box.width / 2;
    const cy = box.top + box.height / 2;
    const width = parseFloat(sticker.dataset.size);
    const startDistance = Math.max(1, Math.hypot(event.clientX - cx, event.clientY - cy));
    const startAngle = Math.atan2(event.clientY - cy, event.clientX - cx);
    const change = { dx: 0, dy: 0, size: width, turn: 0 };

    for (const other of stickerRoot.querySelectorAll('.print-sticker--selected')) {
        other.classList.remove('print-sticker--selected');
    }
    sticker.classList.add('print-sticker--selected');
    sticker.setPointerCapture(event.pointerId);

    const move = e => {
        if (mode === 'size') {
            const ratio = Math.hypot(e.clientX - cx, e.clientY - cy) / startDistance;
            change.size = Math.min(150, Math.max(5, width * ratio));
            sticker.style.width = change.size + 'mm';
        } else if (mode === 'turn') {
            let turn = (Math.atan2(e.clientY - cy, e.clientX - cx) - startAngle) * 180 / Math.PI;
            if (e.shiftKey) {
                turn = Math.round(turn / 15) * 15;
            }
            change.turn = turn;
            sticker.style.rotate = turn + 'deg';
        } else {
            change.dx = (e.clientX - event.clientX) / pxPerMm;
            change.dy = (e.clientY - event.clientY) / pxPerMm;
            sticker.style.translate = change.dx + 'mm ' + change.dy + 'mm';
        }
    };

    const end = async () => {
        sticker.removeEventListener('pointermove', move);
        sticker.removeEventListener('pointerup', end);
        sticker.removeEventListener('pointercancel', end);
        const changed = Math.abs(change.dx) + Math.abs(change.dy) > 0.2 || Math.abs(change.size - width) > 0.2 || Math.abs(change.turn) > 0.5;
        if (changed) {
            await dotNet.invokeMethodAsync('StickerEdited', sticker.dataset.sticker, change.dx, change.dy, change.size, change.turn);
        } else {
            await dotNet.invokeMethodAsync('StickerSelected', sticker.dataset.sticker);
        }
        sticker.style.removeProperty('translate');
        sticker.style.removeProperty('rotate');
    };

    sticker.addEventListener('pointermove', move);
    sticker.addEventListener('pointerup', end);
    sticker.addEventListener('pointercancel', end);
}
