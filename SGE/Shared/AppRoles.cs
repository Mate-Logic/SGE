using SGE.Data.Enums;

namespace SGE.Shared
{
    /// <summary>
    /// Roles del sistema. Los roles funcionales son los de la escuela; Administrador
    /// gestiona los usuarios y puede combinarse con un rol funcional.
    /// </summary>
    public static class AppRoles
    {
        public const string Administrador = "Administrador";
        public const string Directivo = "Directivo";
        public const string Ematp = "Ematp";
        public const string Profesor = "Profesor";
        public const string Preceptor = "Preceptor";
        public const string Panol = "Panol";
        public const string Secretario = "Secretario";

        /// <summary>Todos los roles, separados por comas, para [Authorize(Roles = ...)].</summary>
        public const string Todos = Administrador + "," + Directivo + "," + Ematp + "," + Profesor + "," + Preceptor + "," + Panol + "," + Secretario;

        /// <summary>Roles funcionales de la escuela (cada usuario tiene como máximo uno).</summary>
        public static readonly IReadOnlyList<string> Funcionales = [Directivo, Ematp, Profesor, Preceptor, Panol, Secretario];

        public static readonly IReadOnlyList<string> All = [Administrador, .. Funcionales];

        public static string DisplayName(string? role) => role switch
        {
            Administrador => "Administrador",
            Directivo => "Equipo Directivo",
            Ematp => "EMATP",
            Profesor => "Profesor",
            Preceptor => "Preceptor",
            Panol => "Pañol",
            Secretario => "Secretaría",
            _ => "Sin rol"
        };

        /// <summary>Tipo de persona (discriminador de Person) que corresponde a cada rol funcional.</summary>
        public static TypePerson? ToTypePerson(string? role) => role switch
        {
            Directivo => TypePerson.SchoolDirector,
            Ematp => TypePerson.EMATP,
            Profesor => TypePerson.Teacher,
            Preceptor => TypePerson.Preceptor,
            Panol => TypePerson.Warehouse,
            Secretario => TypePerson.Secretary,
            _ => null
        };
    }

    public static class AppClaimTypes
    {
        /// <summary>Presente cuando el usuario tiene que cambiar la contraseña antes de seguir.</summary>
        public const string MustChangePassword = "sge:must_change_password";
    }
}
