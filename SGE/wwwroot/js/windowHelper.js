window.getWindowWidth = () => {
    return window.innerWidth;
};

// Si el dispositivo es una computadora (mouse y hover). Es la inversa de la media query de .sge-pc-only en app.css.
window.sgeDevice = {
    isPc: () => !window.matchMedia("(hover: none), (pointer: coarse)").matches
};

// Tema de la interfaz (ver SGE/Shared/AppTheme.cs). Se guarda en una cookie que lee App.razor en el servidor,
// por eso al cambiarlo se recarga la página: así se carga la hoja de Ant Design que corresponde.
window.sgeTheme = {
    get: () => document.documentElement.dataset.theme || "light",
    set: (theme) => {
        document.cookie = `SGE.Theme=${theme}; path=/; max-age=31536000; samesite=lax`;
        location.reload();
    }
};

// Respaldo para los submenús del menú lateral colapsado en Ant Design Blazor:
// evita que un popup quede trabado abierto cuando el cursor ya salió tanto del ícono
// como del menú desplegado (p. ej. al volver del popup al ícono o pasar rápido por encima).
window.sgeSiderMenu = (() => {
    let dotNetRef = null;
    let keys = [];
    let siderEl = null;
    const timers = new Map();

    const popupSelector = (key) => `.sge-submenu-popup-${key}:not(.ant-menu-submenu-hidden):not(.ant-zoom-big-leave)`;
    const triggerSelector = (key) => `.sge-shell .sge-submenu-${key}`;

    const isPopupVisible = (key) => document.querySelector(popupSelector(key)) !== null;

    const isKeyHovered = (key) =>
        document.querySelector(`${triggerSelector(key)}:hover, ${popupSelector(key)}:hover`) !== null;

    const clearTimer = (key) => {
        const id = timers.get(key);
        if (id !== undefined) {
            clearTimeout(id);
            timers.delete(key);
        }
    };

    const closeIfUnfocused = (key) => {
        timers.delete(key);
        if (!dotNetRef || !isPopupVisible(key) || isKeyHovered(key)) return;
        dotNetRef.invokeMethodAsync("CloseCollapsedSubMenu", key).catch(() => {});
    };

    const scheduleCheck = (key, delayMs) => {
        if (timers.has(key)) return;
        timers.set(key, setTimeout(() => closeIfUnfocused(key), delayMs));
    };

    const checkAll = (delayMs, forceSchedule = false) => {
        if (!dotNetRef) return;
        for (const key of keys) {
            if (isKeyHovered(key)) {
                clearTimer(key);
            } else if (forceSchedule || isPopupVisible(key)) {
                scheduleCheck(key, delayMs);
            } else {
                clearTimer(key);
            }
        }
    };

    const onPointerMove = () => checkAll(220);

    const onSiderLeave = () => checkAll(350, true);

    const onDocumentLeave = () => checkAll(220);

    const onPointerDown = (event) => {
        if (!dotNetRef) return;
        const target = event.target;
        if (target instanceof Element && target.closest(".sge-shell .ant-layout-sider, .ant-menu-submenu-popup")) {
            return;
        }
        for (const key of keys) {
            clearTimer(key);
            if (isPopupVisible(key)) {
                dotNetRef.invokeMethodAsync("CloseCollapsedSubMenu", key).catch(() => {});
            }
        }
    };

    return {
        init(ref, subMenuKeys) {
            this.dispose();
            dotNetRef = ref;
            keys = Array.isArray(subMenuKeys) ? subMenuKeys : [];
            siderEl = document.querySelector(".sge-shell .ant-layout-sider");
            document.addEventListener("pointermove", onPointerMove, { passive: true });
            document.addEventListener("mouseleave", onDocumentLeave, { passive: true });
            document.addEventListener("pointerdown", onPointerDown, { passive: true });
            if (siderEl) {
                siderEl.addEventListener("pointerleave", onSiderLeave, { passive: true });
            }
        },
        dispose() {
            for (const id of timers.values()) {
                clearTimeout(id);
            }
            timers.clear();
            document.removeEventListener("pointermove", onPointerMove);
            document.removeEventListener("mouseleave", onDocumentLeave);
            document.removeEventListener("pointerdown", onPointerDown);
            if (siderEl) {
                siderEl.removeEventListener("pointerleave", onSiderLeave);
                siderEl = null;
            }
            dotNetRef = null;
            keys = [];
        }
    };
})();