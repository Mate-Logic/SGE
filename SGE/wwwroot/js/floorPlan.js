// Editor del plano de la escuela (pantalla /SGE/Planos).
// Blazor dibuja el SVG en metros (un metro = una unidad). Este módulo maneja en el navegador lo que tiene
// que ser fluido: zoom, desplazamiento, pellizco táctil y, al editar, mover, redimensionar y dibujar salones
// y mover computadoras. Mientras se arrastra no se habla con el servidor: se avisa a .NET al soltar, que
// actualiza el plano en memoria al instante (la base de datos se actualiza sola cada tanto, con el
// guardado automático). Si .NET rechaza el cambio, todo vuelve a como estaba.
//
// Las plantas no tienen medidas: el plano crece con los salones. Al mover, dibujar o redimensionar, los bordes
// se pegan a los de los salones vecinos (para formar el edificio) y, si no hay ninguno cerca, a la grilla.

const GRID = 0.25;           // grilla de los salones: cuartos de metro
const DESKTOP_GRID = 0.05;   // las computadoras se acomodan cada 5 cm
const DESKTOP_SIZE = 0.6;    // igual que PlanDesktopViewModel.Size
const MIN_SIZE = 0.5;        // salón más chico posible (igual que FloorPlanService.MinAreaMeters)
const SNAP_PIXELS = 10;      // distancia en pantalla a la que un borde se pega al de un salón vecino
const CLICK_TOLERANCE = 4;   // píxeles que se puede mover el puntero y que siga siendo un clic
const FIT_MARGIN = 2;        // metros de aire alrededor de los salones al encuadrar
const EMPTY_VIEW = { x: -2, y: -2, w: 24, h: 14 };
const RECENT_MS = 3000;      // tiempo que un salón recién dibujado cuenta como vecino aunque no se vea todavía

/** Si este dispositivo sirve para editar: mouse (o similar) y pantalla grande. En celulares y tablets, solo se mira. */
export function isEditingDevice() {
    return window.matchMedia("(hover: hover) and (pointer: fine)").matches && window.innerWidth >= 1024;
}

export function create(svg, dotNet) {
    return new FloorPlanEditor(svg, dotNet);
}

class FloorPlanEditor {
    constructor(svg, dotNet) {
        this.svg = svg;
        this.dotNet = dotNet;
        this.editable = false;
        this.tool = "select";
        this.bounds = null;
        this.view = { ...EMPTY_VIEW };
        this.pointers = new Map();
        this.drag = null;
        this.pinch = null;
        this.listItem = null;
        // Salones recién dibujados que Blazor quizás todavía no mostró: cuentan como vecinos para pegarse
        this.recent = [];
        this.cleanups = [];

        this.listen(svg, "pointerdown", (e) => this.onPointerDown(e));
        this.listen(svg, "pointermove", (e) => this.onPointerMove(e));
        this.listen(svg, "pointerup", (e) => this.onPointerUp(e));
        this.listen(svg, "pointercancel", (e) => this.onPointerCancel(e));
        this.listen(svg, "wheel", (e) => this.onWheel(e), { passive: false });
        this.listen(svg, "contextmenu", (e) => { if (this.editable) e.preventDefault(); });
        this.listen(document, "keydown", (e) => this.onKeyDown(e));
        // Aviso del navegador si se cierra la pestaña con cambios que todavía no se guardaron
        this.unsaved = false;
        this.listen(window, "beforeunload", (e) => { if (this.unsaved) { e.preventDefault(); e.returnValue = ""; } });
        // Salones sin ubicar: se arrastran desde la lista del panel (elementos con data-plan-area)
        this.listen(document, "dragstart", (e) => this.onListDragStart(e));
        this.listen(document, "dragend", () => { this.listItem = null; });
        this.listen(svg, "dragover", (e) => this.onListDragOver(e));
        this.listen(svg, "drop", (e) => this.onListDrop(e));

        this.apply();
    }

    // ===== API para .NET =====

    /** Rectángulo que ocupan los salones de la planta (null si no hay). Con refit, encuadra la vista. */
    setBounds(bounds, refit) {
        this.bounds = bounds;
        if (refit) this.fit();
    }

    setEditable(editable) {
        this.editable = !!editable && isEditingDevice();
        if (!this.editable) this.cancelDrag();
        return this.editable;
    }

    /** "select": mover salones y la vista. "draw": arrastrar dibuja un salón nuevo. */
    setTool(tool) {
        this.tool = tool === "draw" ? "draw" : "select";
        this.cancelDrag();
    }

    /** Si hay cambios sin guardar (para avisar al cerrar la pestaña). */
    setUnsaved(unsaved) {
        this.unsaved = !!unsaved;
    }

    /** Pone el cursor en un campo (y selecciona su texto), por ejemplo el nombre de un salón recién creado. */
    focusField(selector) {
        const target = document.querySelector(selector);
        // El selector puede apuntar al campo o a un contenedor que lo tiene adentro
        const field = target?.matches("input, textarea") ? target : target?.querySelector("input, textarea");
        field?.focus();
        field?.select?.();
    }

    /** Borra el rectángulo del salón dibujado (cuando .NET lo creó o se canceló). */
    clearDraft() {
        this.draftLayer()?.replaceChildren();
    }

    fit() {
        const b = this.bounds;
        this.view = b
            ? { x: b.minX - FIT_MARGIN, y: b.minY - FIT_MARGIN, w: b.maxX - b.minX + FIT_MARGIN * 2, h: b.maxY - b.minY + FIT_MARGIN * 2 }
            : { ...EMPTY_VIEW };
        this.apply();
    }

    zoomIn() { this.zoomAt(this.center(), 1.25); }
    zoomOut() { this.zoomAt(this.center(), 1 / 1.25); }

    dispose() {
        this.cleanups.forEach((cleanup) => cleanup());
        this.cleanups = [];
        this.dotNet = null;
    }

    // ===== Vista =====

    apply() {
        const { x, y, w, h } = this.view;
        this.svg.setAttribute("viewBox", `${x} ${y} ${w} ${h}`);
    }

    center() {
        return { x: this.view.x + this.view.w / 2, y: this.view.y + this.view.h / 2 };
    }

    /** Zoom manteniendo fijo el punto p (en metros). factor > 1 acerca. */
    zoomAt(p, factor) {
        const b = this.bounds;
        const extent = b ? Math.max(b.maxX - b.minX, b.maxY - b.minY) : 0;
        const maxSize = Math.max(extent * 4, 80);
        const newW = Math.min(Math.max(this.view.w / factor, 2), maxSize);
        const real = this.view.w / newW;
        this.view = {
            x: p.x - (p.x - this.view.x) / real,
            y: p.y - (p.y - this.view.y) / real,
            w: newW,
            h: this.view.h / real
        };
        this.apply();
    }

    /** Punto de la pantalla → metros del plano. */
    toPlan(clientX, clientY) {
        const ctm = this.svg.getScreenCTM();
        if (!ctm) return { x: 0, y: 0 };
        const p = new DOMPoint(clientX, clientY).matrixTransform(ctm.inverse());
        return { x: p.x, y: p.y };
    }

    /** Píxeles por metro en la vista actual. */
    scale() {
        return this.svg.getScreenCTM()?.a || 1;
    }

    draftLayer() {
        return this.svg.querySelector(".fp-draft-layer");
    }

    // ===== Pegado a la grilla y a los salones vecinos =====

    /** Bordes de los demás salones de la planta: verticales (xs) y horizontales (ys). */
    edges(excludeId) {
        const xs = [], ys = [];
        for (const el of this.svg.querySelectorAll("[data-area-id]")) {
            if (+el.dataset.areaId === excludeId) continue;
            const r = rectOf(el);
            xs.push(r.x, r.x + r.w);
            ys.push(r.y, r.y + r.l);
        }
        const now = performance.now();
        this.recent = this.recent.filter((r) => now - r.at < RECENT_MS);
        for (const r of this.recent) {
            xs.push(r.x, r.x + r.w);
            ys.push(r.y, r.y + r.l);
        }
        return { xs, ys };
    }

    /** Un borde suelto: al de un vecino si está cerca, si no a la grilla. */
    snapLine(value, lines) {
        const near = nearest(value, lines, SNAP_PIXELS / this.scale());
        return near ?? snap(value, GRID);
    }

    /** Un rectángulo que se mueve entero: se corre para que alguno de sus bordes toque el de un vecino. */
    snapRect(x, y, w, l, edges) {
        const tolerance = SNAP_PIXELS / this.scale();
        const dx = bestShift([x, x + w], edges.xs, tolerance);
        const dy = bestShift([y, y + l], edges.ys, tolerance);
        return {
            x: dx === null ? snap(x, GRID) : round(x + dx),
            y: dy === null ? snap(y, GRID) : round(y + dy)
        };
    }

    // ===== Puntero =====

    onPointerDown(e) {
        const isMouse = e.pointerType === "mouse";
        if (isMouse && e.button !== 0 && e.button !== 1) return;
        this.svg.setPointerCapture(e.pointerId);
        this.pointers.set(e.pointerId, { x: e.clientX, y: e.clientY });

        // Dos dedos: zoom con pellizco (cancela lo que se estuviera arrastrando)
        if (this.pointers.size === 2) {
            this.cancelDrag();
            const [a, b] = [...this.pointers.values()];
            this.pinch = { dist: Math.hypot(a.x - b.x, a.y - b.y), mid: { x: (a.x + b.x) / 2, y: (a.y + b.y) / 2 } };
            return;
        }
        if (this.pointers.size > 2) return;

        const handle = e.target.closest("[data-handle]");
        const desktop = e.target.closest("[data-pc-id]");
        const area = e.target.closest("[data-area-id]");
        const start = this.toPlan(e.clientX, e.clientY);
        const base = { startX: e.clientX, startY: e.clientY, start, moved: false };
        const middle = isMouse && e.button === 1;

        if (!this.editable || middle) {
            // Mirar (o botón del medio): desplazar la vista; si no se mueve, es un clic
            this.drag = { ...base, kind: "pan", view: { ...this.view }, desktop: middle ? null : desktop, area: middle ? null : area };
        } else if (this.tool === "draw") {
            const edges = this.edges(-1);
            const p = { x: this.snapLine(start.x, edges.xs), y: this.snapLine(start.y, edges.ys) };
            this.drag = { ...base, kind: "draw", edges, anchor: p, rect: { x: p.x, y: p.y, w: 0, l: 0 } };
        } else if (handle && area) {
            this.drag = {
                ...base, kind: "resize", el: area, id: +area.dataset.areaId, corner: handle.dataset.handle,
                origin: rectOf(area), edges: this.edges(+area.dataset.areaId)
            };
        } else if (desktop && area) {
            this.drag = {
                ...base, kind: "desktop", el: desktop, id: +desktop.dataset.pcId, origin: readTranslate(desktop),
                maxX: +area.dataset.w - DESKTOP_SIZE, maxY: +area.dataset.l - DESKTOP_SIZE
            };
        } else if (area) {
            this.drag = { ...base, kind: "area", el: area, id: +area.dataset.areaId, origin: rectOf(area), edges: this.edges(+area.dataset.areaId) };
        } else {
            this.drag = { ...base, kind: "pan", view: { ...this.view } };
        }
    }

    onPointerMove(e) {
        if (!this.pointers.has(e.pointerId)) return;
        this.pointers.set(e.pointerId, { x: e.clientX, y: e.clientY });

        if (this.pinch && this.pointers.size === 2) {
            const [a, b] = [...this.pointers.values()];
            const dist = Math.hypot(a.x - b.x, a.y - b.y);
            const mid = { x: (a.x + b.x) / 2, y: (a.y + b.y) / 2 };
            const k = this.scale();
            this.view.x -= (mid.x - this.pinch.mid.x) / k;
            this.view.y -= (mid.y - this.pinch.mid.y) / k;
            if (this.pinch.dist > 0) this.zoomAt(this.toPlan(mid.x, mid.y), dist / this.pinch.dist);
            else this.apply();
            this.pinch = { dist, mid };
            return;
        }

        const d = this.drag;
        if (!d) return;
        if (!d.moved) {
            if (Math.hypot(e.clientX - d.startX, e.clientY - d.startY) < CLICK_TOLERANCE) return;
            d.moved = true;
            d.el?.classList.add(d.kind === "resize" ? "is-resizing" : "is-dragging");
        }

        const p = this.toPlan(e.clientX, e.clientY);
        switch (d.kind) {
            case "pan": {
                const k = this.scale();
                this.view.x = d.view.x - (e.clientX - d.startX) / k;
                this.view.y = d.view.y - (e.clientY - d.startY) / k;
                this.apply();
                break;
            }
            case "area": {
                const o = d.origin;
                const s = this.snapRect(o.x + p.x - d.start.x, o.y + p.y - d.start.y, o.w, o.l, d.edges);
                d.rect = { ...o, x: s.x, y: s.y };
                writeTranslate(d.el, s.x, s.y);
                break;
            }
            case "resize": {
                d.rect = this.resized(d, p);
                writeRect(d.el, d.rect);
                break;
            }
            case "desktop": {
                d.x = Math.min(Math.max(snap(d.origin.x + p.x - d.start.x, DESKTOP_GRID), 0), Math.max(d.maxX, 0));
                d.y = Math.min(Math.max(snap(d.origin.y + p.y - d.start.y, DESKTOP_GRID), 0), Math.max(d.maxY, 0));
                writeTranslate(d.el, d.x, d.y);
                break;
            }
            case "draw": {
                const x2 = this.snapLine(p.x, d.edges.xs);
                const y2 = this.snapLine(p.y, d.edges.ys);
                d.rect = {
                    x: Math.min(d.anchor.x, x2), y: Math.min(d.anchor.y, y2),
                    w: Math.abs(x2 - d.anchor.x), l: Math.abs(y2 - d.anchor.y)
                };
                this.drawDraft(d.rect);
                break;
            }
        }
    }

    /** Nuevo rectángulo al arrastrar una esquina: la opuesta queda fija. */
    resized(d, p) {
        const o = d.origin;
        let left = o.x, top = o.y, right = o.x + o.w, bottom = o.y + o.l;
        const c = d.corner;
        if (c.includes("w")) left = Math.min(this.snapLine(o.x + p.x - d.start.x, d.edges.xs), right - MIN_SIZE);
        if (c.includes("e")) right = Math.max(this.snapLine(o.x + o.w + p.x - d.start.x, d.edges.xs), left + MIN_SIZE);
        if (c.includes("n")) top = Math.min(this.snapLine(o.y + p.y - d.start.y, d.edges.ys), bottom - MIN_SIZE);
        if (c.includes("s")) bottom = Math.max(this.snapLine(o.y + o.l + p.y - d.start.y, d.edges.ys), top + MIN_SIZE);
        return { x: round(left), y: round(top), w: round(right - left), l: round(bottom - top) };
    }

    onKeyDown(e) {
        if (e.key === "Escape") {
            this.cancelDrag();
            return;
        }
        // Supr (o Retroceso) borra el salón seleccionado, salvo que se esté escribiendo en un campo
        const typing = e.target.closest?.("input, textarea, select, [contenteditable]");
        if (this.editable && !typing && (e.key === "Delete" || e.key === "Backspace") && this.dotNet) {
            e.preventDefault();
            this.dotNet.invokeMethodAsync("OnDeleteKey");
        }
    }

    async onPointerUp(e) {
        this.pointers.delete(e.pointerId);
        if (this.pinch) {
            if (this.pointers.size < 2) this.pinch = null;
            this.drag = null;
            return;
        }

        const d = this.drag;
        this.drag = null;
        if (!d || !this.dotNet) return;
        d.el?.classList.remove("is-dragging", "is-resizing");

        if (!d.moved) {
            if (d.kind === "draw") return this.dotNet.invokeMethodAsync("OnBackgroundClicked");
            const desktop = d.kind === "desktop" ? d.el : d.desktop;
            const area = ["area", "resize", "desktop"].includes(d.kind) ? d.el.closest("[data-area-id]") : d.area;
            if (desktop) return this.dotNet.invokeMethodAsync("OnDesktopClicked", +desktop.dataset.pcId);
            if (area) return this.dotNet.invokeMethodAsync("OnAreaClicked", +area.dataset.areaId);
            return this.dotNet.invokeMethodAsync("OnBackgroundClicked");
        }

        switch (d.kind) {
            case "draw":
                try {
                    if (d.rect.w >= MIN_SIZE && d.rect.l >= MIN_SIZE) {
                        this.recent.push({ ...d.rect, at: performance.now() });
                        await this.dotNet.invokeMethodAsync("OnAreaDrawn", d.rect.x, d.rect.y, d.rect.w, d.rect.l);
                    }
                } finally {
                    // .NET ya agregó el salón al plano: el borrador sobra
                    this.clearDraft();
                }
                return;
            case "area":
                await this.commit(d, () => this.dotNet.invokeMethodAsync("OnAreaMoved", d.id, d.rect.x, d.rect.y),
                    () => writeTranslate(d.el, d.origin.x, d.origin.y));
                return;
            case "resize":
                await this.commit(d, () => this.dotNet.invokeMethodAsync("OnAreaResized", d.id, d.rect.x, d.rect.y, d.rect.w, d.rect.l),
                    () => writeRect(d.el, d.origin));
                return;
            case "desktop":
                await this.commit(d, () => this.dotNet.invokeMethodAsync("OnDesktopMoved", d.id, d.x, d.y),
                    () => writeTranslate(d.el, d.origin.x, d.origin.y));
                return;
        }
    }

    /** Avisa a .NET; si lo rechaza (o falla), deshace el cambio en pantalla. */
    async commit(d, send, undo) {
        let accepted = false;
        try {
            accepted = await send();
        } finally {
            if (!accepted) undo();
        }
    }

    onPointerCancel(e) {
        this.pointers.delete(e.pointerId);
        this.pinch = null;
        this.cancelDrag();
    }

    onWheel(e) {
        e.preventDefault();
        this.zoomAt(this.toPlan(e.clientX, e.clientY), e.deltaY < 0 ? 1.15 : 1 / 1.15);
    }

    cancelDrag() {
        const d = this.drag;
        this.drag = null;
        if (!d?.moved) return;
        d.el?.classList.remove("is-dragging", "is-resizing");
        if (d.kind === "area" || d.kind === "desktop") writeTranslate(d.el, d.origin.x, d.origin.y);
        if (d.kind === "resize") writeRect(d.el, d.origin);
        if (d.kind === "draw") this.clearDraft();
    }

    drawDraft(r) {
        const layer = this.draftLayer();
        if (!layer) return;
        let rect = layer.querySelector("rect");
        let label = layer.querySelector("text");
        if (!rect) {
            rect = document.createElementNS("http://www.w3.org/2000/svg", "rect");
            rect.setAttribute("class", "fp-draft");
            label = document.createElementNS("http://www.w3.org/2000/svg", "text");
            label.setAttribute("class", "fp-draft__label");
            layer.append(rect, label);
        }
        rect.setAttribute("x", r.x);
        rect.setAttribute("y", r.y);
        rect.setAttribute("width", r.w);
        rect.setAttribute("height", r.l);
        const fontSize = Math.min(Math.max(Math.min(r.w, r.l) * 0.15, 0.3), 0.8);
        label.setAttribute("x", r.x + r.w / 2);
        label.setAttribute("y", r.y + r.l / 2);
        label.setAttribute("font-size", fontSize);
        label.textContent = `${formatMeters(r.w)} × ${formatMeters(r.l)} m`;
    }

    // ===== Arrastrar un salón sin ubicar desde la lista =====

    onListDragStart(e) {
        const item = e.target.closest?.("[data-plan-area]");
        if (!item || !this.editable) return;
        this.listItem = { id: +item.dataset.planArea, w: +item.dataset.w, l: +item.dataset.l };
        e.dataTransfer.setData("text/plain", item.dataset.planArea);
        e.dataTransfer.effectAllowed = "move";
    }

    onListDragOver(e) {
        if (!this.listItem || !this.editable) return;
        e.preventDefault();
        e.dataTransfer.dropEffect = "move";
    }

    async onListDrop(e) {
        const item = this.listItem;
        this.listItem = null;
        if (!item || !this.editable || !this.dotNet) return;
        e.preventDefault();

        // Queda centrado donde se soltó, pegado a un vecino si cae cerca
        const p = this.toPlan(e.clientX, e.clientY);
        const s = this.snapRect(p.x - item.w / 2, p.y - item.l / 2, item.w, item.l, this.edges(item.id));
        await this.dotNet.invokeMethodAsync("OnAreaDropped", item.id, s.x, s.y);
    }

    listen(target, type, handler, options) {
        target.addEventListener(type, handler, options);
        this.cleanups.push(() => target.removeEventListener(type, handler, options));
    }
}

// ===== Utilidades =====

function round(value) {
    return Math.round(value * 100) / 100;
}

function snap(value, step) {
    return round(Math.round(value / step) * step);
}

/** La línea más cercana a value dentro de la tolerancia, o null. */
function nearest(value, lines, tolerance) {
    let best = null, bestDistance = tolerance;
    for (const line of lines) {
        const distance = Math.abs(line - value);
        if (distance <= bestDistance) { best = line; bestDistance = distance; }
    }
    return best;
}

/** El menor corrimiento que lleva alguno de los bordes a una línea dentro de la tolerancia, o null. */
function bestShift(sides, lines, tolerance) {
    let best = null;
    for (const side of sides) {
        for (const line of lines) {
            const shift = line - side;
            if (Math.abs(shift) <= tolerance && (best === null || Math.abs(shift) < Math.abs(best))) best = shift;
        }
    }
    return best;
}

function formatMeters(value) {
    return (Math.round(value * 100) / 100).toLocaleString("es-AR");
}

function readTranslate(el) {
    const match = /translate\(\s*([-\d.]+)[\s,]+([-\d.]+)\s*\)/.exec(el.getAttribute("transform") || "");
    return match ? { x: +match[1], y: +match[2] } : { x: 0, y: 0 };
}

function writeTranslate(el, x, y) {
    el.setAttribute("transform", `translate(${x} ${y})`);
}

/** Rectángulo de un salón: posición del grupo y medidas de data-w / data-l. */
function rectOf(el) {
    const t = readTranslate(el);
    return { x: t.x, y: t.y, w: +el.dataset.w, l: +el.dataset.l };
}

/** Mueve y redimensiona un salón en pantalla mientras se arrastra una esquina. */
function writeRect(el, r) {
    writeTranslate(el, r.x, r.y);
    const shape = el.querySelector(".fp-area__rect");
    shape?.setAttribute("width", r.w);
    shape?.setAttribute("height", r.l);
}
