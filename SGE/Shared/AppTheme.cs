namespace SGE.Shared
{
    /// <summary>
    /// Tema de la interfaz de gestión. El modo claro es el predeterminado; cada usuario puede
    /// elegir el oscuro desde el menú y la elección se guarda en una cookie del navegador.
    /// </summary>
    public static class AppTheme
    {
        /// <summary>Nombre de la cookie (también lo usa <c>wwwroot/js/windowHelper.js</c>).</summary>
        public const string CookieName = "SGE.Theme";

        public const string Light = "light";
        public const string Dark = "dark";

        /// <summary>
        /// El modo oscuro solo se aplica a las pantallas de gestión: las de cuenta (login, configuración inicial)
        /// y las públicas tienen su propio diseño claro.
        /// </summary>
        public static bool AppliesTo(string path) =>
            path == "/"
            || path.StartsWith("/SGE", StringComparison.OrdinalIgnoreCase)
            || path.StartsWith("/Solicitud", StringComparison.OrdinalIgnoreCase);
    }
}
