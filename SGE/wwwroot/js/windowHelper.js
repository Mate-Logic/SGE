window.getWindowWidth = () => {
    return window.innerWidth;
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