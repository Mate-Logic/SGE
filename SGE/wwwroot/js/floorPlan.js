// Plano del edificio (pantalla /SGE/Planos).
// Blazor dibuja el SVG en metros (un metro = una unidad). Este módulo maneja en el navegador lo que tiene
// que ser fluido: zoom, desplazamiento, pellizco en pantallas táctiles y arrastre de salones y computadoras.
// Mientras se arrastra no se habla con el servidor: solo se avisa a .NET al soltar, y si .NET rechaza el
// cambio, el elemento vuelve a donde estaba.

const AREA_SNAP = 0.25;      // los salones se ajustan a cuartos de metro
const DESKTOP_SNAP = 0.05;   // las computadoras, a 5 cm
const DESKTOP_SIZE = 0.6;    // igual que PlanDesktopViewModel.Size
const CLICK_TOLERANCE = 4;   // píxeles que se puede mover el puntero y que siga siendo un clic
const FLOOR_MARGIN = 1;      // metros de aire alrededor de la planta al encuadrarla

/** Si este dispositivo sirve para editar: mouse (o similar) y pantalla grande. En celulares y tablets, solo se mira. */
export function isEditingDevice() {
    return window.matchMedia("(hover: hover) and (pointer: fine)").matches && window.innerWidth >= 1024;
}

export function create(svg, dotNet) {
    return new FloorPlanView(svg, dotNet);
}

class FloorPlanView {
    constructor(svg, dotNet) {
        this.svg = svg;
        this.dotNet = dotNet;
        this.editable = false;
        this.floor = { w: 10, l: 10 };
        this.view = { x: 0, y: 0, w: 10, h: 10 };
        this.pointers = new Map();
        this.drag = null;
        this.pinch = null;
        this.listItem = null;
        this.cleanups = [];

        this.listen(svg, "pointerdown", (e) => this.onPointerDown(e));
        this.listen(svg, "pointermove", (e) => this.onPointerMove(e));
        this.listen(svg, "pointerup", (e) => this.onPointerUp(e));
        this.listen(svg, "pointercancel", (e) => this.onPointerCancel(e));
        this.listen(svg, "wheel", (e) => this.onWheel(e), { passive: false });
        // Salones sin ubicar: se arrastran desde la lista del panel (elementos con data-plan-area)
        this.listen(document, "dragstart", (e) => this.onListDragStart(e));
        this.listen(document, "dragend", () => { this.listItem = null; });
        this.listen(svg, "dragover", (e) => this.onListDragOver(e));
        this.listen(svg, "drop", (e) => this.onListDrop(e));

        this.apply();
    }

    // ===== API para .NET =====

    /** Planta que se muestra (en metros). Encuadra la vista si cambió. */
    setFloor(width, length) {
        const changed = width !== this.floor.w || length !== this.floor.l;
        this.floor = { w: width, l: length };
        if (changed) this.fit();
    }

    setEditable(editable) {
        this.editable = !!editable && isEditingDevice();
        if (!this.editable) this.cancelDrag();
        return this.editable;
    }

    fit() {
        this.view = {
            x: -FLOOR_MARGIN,
            y: -FLOOR_MARGIN,
            w: this.floor.w + FLOOR_MARGIN * 2,
            h: this.floor.l + FLOOR_MARGIN * 2
        };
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
        const maxSize = Math.max(this.floor.w, this.floor.l) * 4 + FLOOR_MARGIN * 2;
        const minSize = 2;
        const newW = Math.min(Math.max(this.view.w / factor, minSize), maxSize);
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

    // ===== Puntero: clic, desplazamiento, arrastre y pellizco =====

    onPointerDown(e) {
        if (e.pointerType === "mouse" && e.button !== 0) return;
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

        const desktop = e.target.closest("[data-pc-id]");
        const area = e.target.closest("[data-area-id]");
        const base = { startX: e.clientX, startY: e.clientY, start: this.toPlan(e.clientX, e.clientY), moved: false };

        if (this.editable && desktop && area) {
            this.drag = {
                ...base, kind: "desktop", el: desktop, id: +desktop.dataset.pcId, origin: readTranslate(desktop),
                maxX: +area.dataset.w - DESKTOP_SIZE, maxY: +area.dataset.l - DESKTOP_SIZE, snap: DESKTOP_SNAP
            };
        } else if (this.editable && area) {
            this.drag = {
                ...base, kind: "area", el: area, id: +area.dataset.areaId, origin: readTranslate(area),
                maxX: this.floor.w - +area.dataset.w, maxY: this.floor.l - +area.dataset.l, snap: AREA_SNAP
            };
        } else {
            // Sin edición (o sobre el fondo) se desplaza la vista; si no se mueve, es un clic
            this.drag = { ...base, kind: "pan", view: { ...this.view }, desktop, area };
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
            // Mover con los dos dedos y después acercar o alejar alrededor del punto medio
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
            if (d.el) d.el.classList.add("is-dragging");
        }

        if (d.kind === "pan") {
            const k = this.scale();
            this.view.x = d.view.x - (e.clientX - d.startX) / k;
            this.view.y = d.view.y - (e.clientY - d.startY) / k;
            this.apply();
            return;
        }

        // Salón o computadora: misma traslación que el puntero, ajustada a la grilla y sin salirse
        const p = this.toPlan(e.clientX, e.clientY);
        d.x = clamp(snap(d.origin.x + p.x - d.start.x, d.snap), d.maxX);
        d.y = clamp(snap(d.origin.y + p.y - d.start.y, d.snap), d.maxY);
        writeTranslate(d.el, d.x, d.y);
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
        if (d.el) d.el.classList.remove("is-dragging");

        if (!d.moved) {
            const desktop = d.kind === "desktop" ? d.el : d.desktop;
            const area = d.kind === "area" ? d.el : d.area;
            if (desktop) await this.dotNet.invokeMethodAsync("OnDesktopClicked", +desktop.dataset.pcId);
            else if (area) await this.dotNet.invokeMethodAsync("OnAreaClicked", +area.dataset.areaId);
            else await this.dotNet.invokeMethodAsync("OnBackgroundClicked");
            return;
        }
        if (d.kind === "pan") return;

        const method = d.kind === "area" ? "OnAreaMoved" : "OnDesktopMoved";
        let accepted = false;
        try {
            accepted = await this.dotNet.invokeMethodAsync(method, d.id, d.x, d.y);
        } finally {
            if (!accepted) writeTranslate(d.el, d.origin.x, d.origin.y);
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
        if (d?.el && d.moved) {
            d.el.classList.remove("is-dragging");
            writeTranslate(d.el, d.origin.x, d.origin.y);
        }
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

        // El salón queda centrado donde se soltó
        const p = this.toPlan(e.clientX, e.clientY);
        const x = clamp(snap(p.x - item.w / 2, AREA_SNAP), this.floor.w - item.w);
        const y = clamp(snap(p.y - item.l / 2, AREA_SNAP), this.floor.l - item.l);
        await this.dotNet.invokeMethodAsync("OnAreaDropped", item.id, x, y);
    }

    listen(target, type, handler, options) {
        target.addEventListener(type, handler, options);
        this.cleanups.push(() => target.removeEventListener(type, handler, options));
    }
}

function snap(value, step) {
    return Math.round(Math.round(value / step) * step * 100) / 100;
}

function clamp(value, max) {
    return Math.min(Math.max(value, 0), Math.max(max, 0));
}

function readTranslate(el) {
    const match = /translate\(\s*([-\d.]+)[\s,]+([-\d.]+)\s*\)/.exec(el.getAttribute("transform") || "");
    return match ? { x: +match[1], y: +match[2] } : { x: 0, y: 0 };
}

function writeTranslate(el, x, y) {
    el.setAttribute("transform", `translate(${x} ${y})`);
}
